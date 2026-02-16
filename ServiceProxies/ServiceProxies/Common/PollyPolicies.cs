using Microsoft.Extensions.Logging;
using Polly;
using Polly.Extensions.Http;
using System.Net;

namespace ServiceProxies.Common
{
    public class PollyPolicies
    {
        public static IAsyncPolicy<HttpResponseMessage> StandardPolicy()
     => Policy.WrapAsync(
         FallbackPolicy(),
         RetryPolicy(),
         CircuitBreakerPolicy(),
         BulkheadPolicy(),
         TimeoutPolicy());
        // 1️⃣ Retry
        public static IAsyncPolicy<HttpResponseMessage> RetryPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .WaitAndRetryAsync(
                    retryCount: 3,
                    retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                    onRetry: (outcome, breakDelay) =>
                    {
                        Console.WriteLine("retry ");
                        Console.WriteLine("outcome  request message  " + outcome.Result.StatusCode);
                        Console.WriteLine("breakDelay " + breakDelay);
                    }
                );
        }

        // 2️⃣ Circuit Breaker
        public static IAsyncPolicy<HttpResponseMessage> CircuitBreakerPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .CircuitBreakerAsync(
                    handledEventsAllowedBeforeBreaking: 3,
                    durationOfBreak: TimeSpan.FromSeconds(30),
                    onBreak: (outcome, breakDelay) =>
                    Console.WriteLine("Circuit OPEN"),
                    onReset: () =>
                    Console.WriteLine("Circuit CLOSED"),
                    onHalfOpen: () =>
                    Console.WriteLine("Circuit HALF-OPEN")

                );
        }

        // 3️⃣ Timeout
        public static IAsyncPolicy<HttpResponseMessage> TimeoutPolicy()
        {
            return Policy.TimeoutAsync<HttpResponseMessage>(
            TimeSpan.FromSeconds(5),
            Polly.Timeout.TimeoutStrategy.Pessimistic,
            onTimeoutAsync: async (context, timespan, task, exception) =>
            {
                Console.WriteLine("timeout triggerd "+ exception.Message);
            }
            );
        }

        // 4️⃣ Bulkhead Isolation
        public static IAsyncPolicy<HttpResponseMessage> BulkheadPolicy()
        {
            return Policy.BulkheadAsync<HttpResponseMessage>(
                maxParallelization: 2,
                maxQueuingActions: 2,
                onBulkheadRejectedAsync: context =>
                {
                    // This triggers if the request is rejected (no slot and queue full)
                    Console.WriteLine("Bulk head policy triggered");

                    return Task.CompletedTask;
                }
            );
        }

        // 5️⃣ Fallback
        public static IAsyncPolicy<HttpResponseMessage> FallbackPolicy()
        {
            return Policy<HttpResponseMessage>
                .Handle<Exception>()
                .OrResult(r => r.StatusCode == HttpStatusCode.InternalServerError)
                .FallbackAsync(
                fallbackAction: (outcome, context, ct) =>
                {
                    var response = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(
                            "{\"Error\":\"something went wrong\"}",
                            System.Text.Encoding.UTF8,
                            "application/json")
                    };

                    return Task.FromResult(response);
                },
                onFallbackAsync: (outcome, context) =>
                {
                    Console.WriteLine("Fallback triggered");
                    return Task.CompletedTask;
                }
            );
        }
    }
}
