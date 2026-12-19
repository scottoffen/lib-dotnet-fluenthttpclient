---
sidebar_position: 10
title: Timeouts
---

`WithTimeout` sets a timeout for one request. It does not change `HttpClient.Timeout` or affect other requests from the same client.

```csharp
await client.UsingRoute("posts").WithTimeout(5).GetAsync();
await client.UsingRoute("posts").WithTimeout(TimeSpan.FromMilliseconds(1500)).GetAsync();
```

| Method | Notes |
|---|---|
| `WithTimeout(int seconds)` | Must be greater than zero. |
| `WithTimeout(TimeSpan timeout)` | Must be greater than zero. |
| `ClearTimeout()` | Removes the per-request timeout. |

A zero or negative value throws `ArgumentOutOfRangeException`.

## Expiry Behavior

The send runs with a cancellation token linked to the caller-supplied one, and that token is canceled after the interval. The request is canceled when either the timeout elapses or the caller token is canceled, and the exception is an `OperationCanceledException` (usually its subclass `TaskCanceledException`) in both cases. To tell them apart, check the caller token:

```csharp
try
{
    await client.UsingRoute("posts").WithTimeout(5).GetAsync(cts.Token);
}
catch (OperationCanceledException) when (!cts.IsCancellationRequested)
{
    // timed out
}
```

The linked token is disposed when the send call returns. With the default `ResponseContentRead` the body is already read by then. With `ResponseHeadersRead`, the timeout ends once the response headers are read and does not limit reading the stream afterward.

`HttpClient.Timeout` still applies, so the shorter of the two limits wins.
