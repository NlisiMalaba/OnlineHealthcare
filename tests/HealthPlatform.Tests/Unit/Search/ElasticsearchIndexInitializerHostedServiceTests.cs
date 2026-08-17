using HealthPlatform.Infrastructure.Search;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace HealthPlatform.Tests.Unit.Search;

public sealed class ElasticsearchIndexCreateResultTests
{
    [Theory]
    [InlineData(200, "{}", true)]
    [InlineData(201, "{}", true)]
    [InlineData(400, """{"error":{"type":"resource_already_exists_exception"}}""", true)]
    [InlineData(400, """{"error":{"type":"mapper_parsing_exception"}}""", false)]
    [InlineData(503, "{}", false)]
    [InlineData(null, "{}", false)]
    public void IsSuccessful_InterpretsCreateIndexHttpResults(int? statusCode, string body, bool expected)
    {
        Assert.Equal(expected, ElasticsearchIndexCreateResult.IsSuccessful(statusCode, body));
    }
}

public sealed class ElasticsearchIndexInitializerHostedServiceTests
{
    [Fact]
    public async Task StartAsync_DoesNotThrow_WhenIndexManagerFails()
    {
        var indexManager = new Mock<IElasticsearchIndexManager>();
        indexManager
            .Setup(m => m.EnsureIndicesCreatedAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Failed to create Elasticsearch index 'hp-doctors'."));

        var services = new ServiceCollection();
        services.AddSingleton(indexManager.Object);
        await using var provider = services.BuildServiceProvider();

        var sut = new ElasticsearchIndexInitializerHostedService(
            provider,
            Options.Create(new ElasticsearchOptions
            {
                Uri = "http://localhost:9200",
                EnsureIndicesOnStartup = true
            }),
            NullLogger<ElasticsearchIndexInitializerHostedService>.Instance);

        await sut.StartAsync(CancellationToken.None);
    }
}
