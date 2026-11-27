using ScrapeBot.Core;

namespace ScrapeBot.Tests
{
    public class RetryEngineTests
    {
        [Fact]
        public async Task Succeeds_OnFirstAttempt_ReturnsResult()
        {
            var engine = new RetryEngine();
            var res = await engine.RetryAsync(() => Task.FromResult("success"), attempts: 1);
            Assert.Equal("success", res);
        }

        [Fact]
        public async Task FailsThenSucceeds_WithinAttempts_ReturnsResult()
        {
            var engine = new RetryEngine();
            int attempts = 3;
            var res = await engine.RetryAsync(() =>
            {
                if (attempts == 3)
                {
                    attempts--;
                    throw new Exception();
                }
                return Task.FromResult("ok");
            }, attempts, delayMs: 0);
            Assert.Equal("ok", res);
        }

        [Fact]
        public async Task AlwaysFails_ThrowsRetryExhaustedException()
        {
            var invocationCount = 0;

            await Assert.ThrowsAsync<Exception>(() =>
                new RetryEngine().RetryAsync(() =>
                {
                    invocationCount++;
                    throw new Exception("Failed");
                }, attempts: 3, delayMs: 0));

            Assert.Equal(3, invocationCount);
        }

        [Fact]
        public async Task OnFailure_IsInvokedAfterExhaustion()
        {
            var invocationCount = 0;
            var failureInvocations = 0;

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                new RetryEngine().RetryAsync(() =>
                {
                    invocationCount++;
                    throw new InvalidOperationException("Failed");
                },
                attempts: 3,
                onFailure: _ =>
                {
                    failureInvocations++;
                    return Task.CompletedTask;
                },
                delayMs: 0));

            Assert.Equal(3, invocationCount);
            Assert.Equal(1, failureInvocations);
        }

        [Fact]
        public async Task Cancellation_StopsBeforeExhaustion()
        {
            using var cts = new CancellationTokenSource();
            cts.CancelAfter(50);
            var attempts = 0;

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                new RetryEngine().RetryAsync(
                    async () => { attempts++; await Task.Delay(100, cts.Token); },
                    attempts: 10,
                    delayMs: 10,
                    cancellationToken: cts.Token));

            Assert.True(attempts < 10);
        }

        [Fact]
        public async Task OnFailure_ReceivesLastException()
        {
            Exception? captured = null;
            var boom = new InvalidOperationException("boom");

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                new RetryEngine().RetryAsync(
                    () => throw boom,
                    attempts: 2,
                    onFailure: ex => { captured = ex; return Task.CompletedTask; },
                    delayMs: 0));

            Assert.Same(boom, captured);
        }
    }
}