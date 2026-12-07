using Microsoft.Extensions.Logging;
using SAPSec.Core.Caching;
using SAPSec.Core.UseCases;

namespace SAPSec.Core.Tests.Caching;

public class CachedUseCaseTests
{
    [Fact]
    public async Task Execute_CachesResponseFromUseCase()
    {
        var useCase = new TestUseCase();
        var cache = new TestCache();
        var logger = new TestLogger();
        var sut = new CachedUseCase<TestRequest, TestResponse>(useCase, cache, logger);

        TestRequest request = new(123);

        var response = await sut.Execute(request);

        response.Should().Be(new TestResponse(123));
        useCase.Calls.Should().BeEquivalentTo([request]);
        cache.Store.Should().SatisfyRespectively(kvp =>
            kvp.Value.Should().BeAssignableTo<TestResponse>().Which.Number.Should().Be(123));
        logger.Messages.Should().BeEmpty();
    }

    [Fact]
    public async Task Execute_WhenCalledMultipleTimesWithSameRequest_ShouldRetrieveResponseFromCache()
    {
        var useCase = new TestUseCase();
        var cache = new TestCache();
        var logger = new TestLogger();
        var sut = new CachedUseCase<TestRequest, TestResponse>(useCase, cache, logger);

        var request = new TestRequest(123);

        var response1 = await sut.Execute(request);
        var response2 = await sut.Execute(request);
        var response3 = await sut.Execute(request);

        useCase.Calls.Should().BeEquivalentTo([request]);
        response1.Should().Be(new TestResponse(123));
        response2.Should().Be(new TestResponse(123));
        response3.Should().Be(new TestResponse(123));
        cache.Store.Should().SatisfyRespectively(kvp =>
            kvp.Value.Should().BeAssignableTo<TestResponse>().Which.Number.Should().Be(123));
        logger.Messages.Should().BeEmpty();
    }

    [Fact]
    public async Task Execute_WhenCalledMultipleTimesWithDifferentRequests_ShouldReturnDifferentResponses()
    {
        var useCase = new TestUseCase();
        var cache = new TestCache();
        var logger = new TestLogger();
        var sut = new CachedUseCase<TestRequest, TestResponse>(useCase, cache, logger);

        var response1 = await sut.Execute(new(123));
        var response2 = await sut.Execute(new(456));
        var response3 = await sut.Execute(new(789));

        useCase.Calls.Should().BeEquivalentTo([new TestRequest(123), new TestRequest(456), new TestRequest(789)]);

        response1.Should().Be(new TestResponse(123));
        response2.Should().Be(new TestResponse(456));
        response3.Should().Be(new TestResponse(789));
        cache.Store.Should().SatisfyRespectively(
            kvp => kvp.Value.Should().BeAssignableTo<TestResponse>().Which.Number.Should().Be(123),
            kvp => kvp.Value.Should().BeAssignableTo<TestResponse>().Which.Number.Should().Be(456),
            kvp => kvp.Value.Should().BeAssignableTo<TestResponse>().Which.Number.Should().Be(789));
        logger.Messages.Should().BeEmpty();
    }

    [Fact]
    public async Task Execute_CacheKeyShouldBeGeneratedFromRequest()
    {
        var useCase = new TestUseCase();
        var cache = new TestCache();
        var logger = new TestLogger();
        var sut = new CachedUseCase<TestRequest, TestResponse>(useCase, cache, logger);

        await sut.Execute(new(123));
        await sut.Execute(new(456));
        await sut.Execute(new(789));

        cache.Store.Keys.Should().HaveCount(3);
        cache.Store.Keys.Should().AllSatisfy(k => k.StartsWith("UseCase::TestUseCase::"));
        cache.Store.Keys.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public async Task Execute_WhenErrorOnCacheGet_LogsErrorAndContinuesToUseCase()
    {
        var useCase = new TestUseCase();
        var cache = new TestCache(errorOnGet: true);
        var logger = new TestLogger();
        var sut = new CachedUseCase<TestRequest, TestResponse>(useCase, cache, logger);

        TestRequest request = new(123);

        var response = await sut.Execute(request);

        response.Should().Be(new TestResponse(123));
        useCase.Calls.Should().BeEquivalentTo([request]);
        logger.Messages.Should().Satisfy(m => m.Contains("GET ERROR"));
    }

    [Fact]
    public async Task Execute_WhenErrorOnCacheSet_LogsErrorAndContinuesToUseCase()
    {
        var useCase = new TestUseCase();
        var cache = new TestCache(errorOnSet: true);
        var logger = new TestLogger();
        var sut = new CachedUseCase<TestRequest, TestResponse>(useCase, cache, logger);

        TestRequest request = new(123);

        var response = await sut.Execute(request);

        response.Should().Be(new TestResponse(123));
        useCase.Calls.Should().BeEquivalentTo([request]);
        logger.Messages.Should().Satisfy(m => m.Contains("SET ERROR"));
    }

    [Fact]
    public async Task Execute_WhenCacheContainsInvalidValue_IgnoresErrorAndContinuesToUseCase()
    {
        var useCase = new TestUseCase();
        var cache = new TestCache();
        var logger = new TestLogger();

        var sut = new CachedUseCase<TestRequest, TestResponse>(useCase, cache, logger);
        TestRequest request = new(123);

        var key = new CachedUseCaseRequestKeyGenerator<TestRequest, TestResponse>(useCase)
            .GenerateRequestKey(request);
        await cache.SetAsync(key, new InvalidResponse("XYZ"));

        var response = await sut.Execute(request);

        response.Should().Be(new TestResponse(123));
        useCase.Calls.Should().BeEquivalentTo([request]);
    }

    private class TestUseCase : IUseCase<TestRequest, TestResponse>
    {
        public List<TestRequest> Calls = new();

        public Task<TestResponse> Execute(TestRequest request)
        {
            Calls.Add(request);

            return Task.FromResult(new TestResponse(request.Number));
        }
    }

    private record TestRequest(int Number);
    private record TestResponse(int Number);
    private record InvalidResponse(string SomeOtherField);

    private class TestCache(bool errorOnGet = false, bool errorOnSet = false) : ICache
    {
        public Dictionary<string, object> Store = new();

        public Task ClearAsync() => Task.CompletedTask;

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;

        public Task<TValue?> GetAsync<TValue>(string key)
            where TValue : class
        {
            if (errorOnGet)
            {
                throw new Exception("GET ERROR");
            }

            return Task.FromResult(Store.TryGetValue(key, out object? value) && value is TValue v ? v : default);
        }

        public Task SetAsync<TValue>(string key, TValue value)
            where TValue : class
        {
            if (errorOnSet)
            {
                throw new Exception("SET ERROR");
            }

            Store[key] = value;

            return Task.CompletedTask;
        }
    }

    private class TestLogger : ILogger<CachedUseCase<TestRequest, TestResponse>>
    {
        public List<string> Messages = new();

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            Messages.Add(formatter(state, exception));
        }
    }
}
