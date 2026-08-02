using FluentValidation.TestHelper;
using HealthPlatform.Application.AiAssistant.ListAiInteractionLogs;
using Xunit;

namespace HealthPlatform.Tests.Unit.AiAssistant;

public sealed class ListAiInteractionLogsQueryValidatorTests
{
    [Fact]
    public void Valid_query_passes_validation()
    {
        var validator = new ListAiInteractionLogsQueryValidator();
        var result = validator.TestValidate(
            new ListAiInteractionLogsQuery(DateTime.UtcNow.AddDays(-7), DateTime.UtcNow));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Non_utc_from_fails_validation()
    {
        var validator = new ListAiInteractionLogsQueryValidator();
        var local = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local);
        var result = validator.TestValidate(new ListAiInteractionLogsQuery(local, null));
        result.ShouldHaveValidationErrorFor(query => query.FromUtc);
    }
}
