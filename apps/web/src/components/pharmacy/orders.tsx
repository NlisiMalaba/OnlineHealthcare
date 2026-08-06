"use client";

import { useCallback, useEffect, useRef, useState } from "react";
import { useAuth } from "@/lib/auth/auth-context";
import { AppConfig } from "@/lib/config";
import {
  completePharmacyOrderFulfillment,
  confirmPharmacyOrder,
  getPharmacyDashboard,
  markPharmacyOrderDispatched,
  rejectPharmacyOrder,
} from "@/lib/api/pharmacy-dashboard";
import type { PharmacyIncomingOrder } from "@/lib/types/pharmacy-dashboard";
import { formatDateTime } from "@/lib/format";
import {
  Badge,
  ErrorBanner,
  LoadingBlock,
  Panel,
} from "@/components/shared/ui";

function statusTone(
  status: string,
): "neutral" | "success" | "warning" | "info" | "danger" {
  switch (status.toLowerCase()) {
    case "delivered":
    case "confirmed":
      return "success";
    case "pending":
    case "clarificationrequested":
      return "warning";
    case "dispatched":
    case "preparing":
      return "info";
    case "rejected":
      return "danger";
    default:
      return "neutral";
  }
}

export function PharmacyOrdersView() {
  const { accessToken } = useAuth();
  const [orders, setOrders] = useState<PharmacyIncomingOrder[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [busyId, setBusyId] = useState<string | null>(null);
  const [liveNotice, setLiveNotice] = useState<string | null>(null);
  const knownIdsRef = useRef<Set<string>>(new Set());

  const load = useCallback(
    async (simulateRealtime = false) => {
      if (!simulateRealtime) setLoading(true);
      setError(null);
      try {
        const dashboard = await getPharmacyDashboard(accessToken, {
          simulateRealtime,
        });
        if (simulateRealtime) {
          const newest = dashboard.incomingOrders.find(
            (o) => !knownIdsRef.current.has(o.orderId),
          );
          if (newest) {
            setLiveNotice(`New order received: ${newest.medicationName}`);
          }
        }
        knownIdsRef.current = new Set(
          dashboard.incomingOrders.map((o) => o.orderId),
        );
        setOrders(dashboard.incomingOrders);
      } catch (err) {
        setError(err instanceof Error ? err.message : "Failed to load orders.");
      } finally {
        setLoading(false);
      }
    },
    [accessToken],
  );

  useEffect(() => {
    void load(false);
  }, [load]);

  useEffect(() => {
    const id = window.setInterval(
      () => void load(true),
      AppConfig.pharmacyPollIntervalMs,
    );
    return () => window.clearInterval(id);
  }, [load]);

  async function runAction(
    orderId: string,
    action: () => Promise<unknown>,
  ): Promise<void> {
    setBusyId(orderId);
    setError(null);
    try {
      await action();
      await load(false);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Action failed.");
    } finally {
      setBusyId(null);
    }
  }

  if (loading && orders.length === 0) {
    return <LoadingBlock label="Loading orders…" />;
  }

  return (
    <div className="stack-lg">
      {liveNotice ? (
        <div className="live-banner" role="status">
          <span className="live-banner__dot" aria-hidden />
          {liveNotice}
          <button
            type="button"
            className="btn btn--ghost"
            onClick={() => setLiveNotice(null)}
          >
            Dismiss
          </button>
        </div>
      ) : null}

      {error ? <ErrorBanner message={error} onRetry={() => void load(false)} /> : null}

      <Panel
        title="Order workflow"
        subtitle="Received → preparing (confirm) → ready for pickup/dispatch → delivered"
      >
        {orders.length === 0 ? (
          <p className="empty-state">No orders in the queue.</p>
        ) : (
          <ul className="order-cards">
            {orders.map((order) => {
              const busy = busyId === order.orderId;
              const canRespond =
                order.status === "Pending" ||
                order.status === "ClarificationRequested";
              const canDispatch =
                order.status === "Confirmed" && order.deliveryType === "Delivery";
              const canCompletePickup =
                order.status === "Confirmed" && order.deliveryType === "Pickup";
              const canCompleteDelivery = order.status === "Dispatched";

              return (
                <li key={order.orderId} className="order-card">
                  <div className="order-card__header">
                    <div>
                      <h3 className="order-card__title">{order.medicationName}</h3>
                      <p className="muted-line">
                        {order.dosage} · {order.frequency} · {order.durationDays}{" "}
                        days
                      </p>
                    </div>
                    <Badge tone={statusTone(order.status)}>{order.status}</Badge>
                  </div>

                  <dl className="order-card__meta">
                    <div>
                      <dt>Prescription</dt>
                      <dd>{order.prescriptionId}</dd>
                    </div>
                    <div>
                      <dt>Delivery</dt>
                      <dd>{order.deliveryType}</dd>
                    </div>
                    <div>
                      <dt>Address</dt>
                      <dd>{order.deliveryAddress ?? "Pickup at pharmacy"}</dd>
                    </div>
                    <div>
                      <dt>Payment</dt>
                      <dd>{order.paymentStatus}</dd>
                    </div>
                    <div>
                      <dt>Placed</dt>
                      <dd>{formatDateTime(order.placedAtUtc)}</dd>
                    </div>
                    {order.specialInstructions ? (
                      <div>
                        <dt>Instructions</dt>
                        <dd>{order.specialInstructions}</dd>
                      </div>
                    ) : null}
                  </dl>

                  <div className="order-card__actions">
                    {canRespond ? (
                      <>
                        <button
                          type="button"
                          className="btn btn--primary"
                          disabled={busy}
                          onClick={() =>
                            void runAction(order.orderId, () =>
                              confirmPharmacyOrder(accessToken, order.orderId),
                            )
                          }
                        >
                          Confirm (preparing)
                        </button>
                        <button
                          type="button"
                          className="btn btn--ghost"
                          disabled={busy}
                          onClick={() => {
                            const reason = window.prompt("Rejection reason");
                            if (!reason?.trim()) return;
                            void runAction(order.orderId, () =>
                              rejectPharmacyOrder(
                                accessToken,
                                order.orderId,
                                reason.trim(),
                              ),
                            );
                          }}
                        >
                          Reject
                        </button>
                      </>
                    ) : null}
                    {canDispatch ? (
                      <button
                        type="button"
                        className="btn btn--primary"
                        disabled={busy}
                        onClick={() =>
                          void runAction(order.orderId, () =>
                            markPharmacyOrderDispatched(accessToken, order.orderId),
                          )
                        }
                      >
                        Mark ready / dispatched
                      </button>
                    ) : null}
                    {canCompletePickup || canCompleteDelivery ? (
                      <button
                        type="button"
                        className="btn btn--primary"
                        disabled={busy}
                        onClick={() =>
                          void runAction(order.orderId, () =>
                            completePharmacyOrderFulfillment(
                              accessToken,
                              order.orderId,
                            ),
                          )
                        }
                      >
                        Mark delivered
                      </button>
                    ) : null}
                  </div>
                </li>
              );
            })}
          </ul>
        )}
      </Panel>
    </div>
  );
}
