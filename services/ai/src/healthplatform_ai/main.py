"""FastAPI entrypoint with structured logging and OpenTelemetry."""

from __future__ import annotations

import logging
import os
import sys

import structlog
import uvicorn
from fastapi import FastAPI, Request
from fastapi.exceptions import RequestValidationError
from fastapi.responses import JSONResponse
from opentelemetry import trace
from opentelemetry.exporter.otlp.proto.http.trace_exporter import OTLPSpanExporter
from opentelemetry.instrumentation.fastapi import FastAPIInstrumentor
from opentelemetry.sdk.resources import Resource
from opentelemetry.sdk.trace import TracerProvider
from opentelemetry.sdk.trace.export import BatchSpanProcessor

from healthplatform_ai.assistant import router as assistant_router
from healthplatform_ai.analytics import router as analytics_router
from healthplatform_ai.credit_scoring import router as credit_scoring_router
from healthplatform_ai.nlp import router as nlp_router
from healthplatform_ai.symptom_checker import router as symptom_checker_router


def _configure_logging() -> None:
    logging.basicConfig(format="%(message)s", stream=sys.stdout, level=logging.INFO)
    structlog.configure(
        processors=[
            structlog.processors.TimeStamper(fmt="iso", key="ts"),
            structlog.processors.add_log_level,
            structlog.processors.StackInfoRenderer(),
            structlog.processors.format_exc_info,
            structlog.processors.JSONRenderer(),
        ],
        wrapper_class=structlog.make_filtering_bound_logger(logging.INFO),
        logger_factory=structlog.PrintLoggerFactory(file=sys.stdout),
    )


def _configure_otel(service_name: str) -> None:
    if not os.environ.get("OTEL_EXPORTER_OTLP_ENDPOINT"):
        return
    resource = Resource.create({"service.name": service_name})
    provider = TracerProvider(resource=resource)
    exporter = OTLPSpanExporter()
    provider.add_span_processor(BatchSpanProcessor(exporter))
    trace.set_tracer_provider(provider)


_configure_logging()
_configure_otel(os.environ.get("OTEL_SERVICE_NAME", "healthplatform-ai"))

app = FastAPI(title="HealthPlatform.AI", version="0.1.0")
app.include_router(symptom_checker_router)
app.include_router(nlp_router)
app.include_router(assistant_router)
app.include_router(credit_scoring_router)
app.include_router(analytics_router)


@app.exception_handler(RequestValidationError)
async def validation_exception_handler(
    _request: Request,
    exc: RequestValidationError,
) -> JSONResponse:
    # Map Pydantic/model validation failures (including empty symptoms) to 422 envelope.
    message = "Request validation failed."
    for error in exc.errors():
        err_msg = str(error.get("msg", ""))
        if "At least one symptom is required" in err_msg:
            return JSONResponse(
                status_code=422,
                content={"detail": {"code": "EMPTY_SYMPTOMS", "message": "At least one symptom is required."}},
            )
        message = err_msg or message
    return JSONResponse(
        status_code=422,
        content={"detail": {"code": "VALIDATION_ERROR", "message": message}},
    )


@app.get("/health")
def health() -> dict[str, str]:
    return {"status": "healthy"}


FastAPIInstrumentor.instrument_app(app)


def run() -> None:
    """CLI entrypoint for `healthplatform-ai` script."""
    uvicorn.run(
        "healthplatform_ai.main:app",
        host="0.0.0.0",
        port=int(os.environ.get("PORT", "8081")),
        factory=False,
        reload=False,
    )


if __name__ == "__main__":
    run()
