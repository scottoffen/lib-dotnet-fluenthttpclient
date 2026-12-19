---
sidebar_position: 1
title: Response Handlers
---

Handlers run code against a response and pass the same response along, so they can sit in the middle of a chain. They extend `Task<HttpResponseMessage>`.

Most code checks the `IsSuccessStatusCode` property on the response instead, as shown in [Getting Started](../getting-started.md#read-the-response). Handlers suit a side effect, such as logging, that must happen partway through a chain that continues to a reader.

| Method | Runs the handler when |
|---|---|
| `OnSuccess(handler)` | `IsSuccessStatusCode` is true (2xx). |
| `OnFailure(handler)` | `IsSuccessStatusCode` is false. |
| `When(predicate, handler)` | `predicate(response)` returns true. |

Each takes either an `Action<HttpResponseMessage>` or a `Func<HttpResponseMessage, Task>`. Null arguments throw `ArgumentNullException`.

```csharp
var post = await client
    .UsingRoute("posts/9")
    .GetAsync()
    .OnFailure(r => logger.LogWarning("Post lookup returned {Status}", r.StatusCode))
    .When(r => r.StatusCode == HttpStatusCode.TooManyRequests, async r =>
        await Task.Delay(r.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(1)))
    .ReadJsonAsync<Post>();
```

## Behavior

- Handlers run in the order they are chained, one after another.
- The task result is the original `HttpResponseMessage`. It is not disposed.
- Handlers do not stop the chain. A reader after `OnFailure` still runs on a failure response. To stop, throw from the handler or check the status before chaining further.
- If a handler reads the content, later readers may find it already consumed. See [Reading Content](reading-content.md).
- An exception in a handler propagates to the caller.

To throw on failure, call `EnsureSuccessStatusCode` inside a handler:

```csharp
.OnFailure(r => r.EnsureSuccessStatusCode())
```
