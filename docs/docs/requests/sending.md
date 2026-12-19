---
sidebar_position: 2
title: Sending Requests
---

Send methods build the request from the builder's state, send it with the underlying `HttpClient`, and return `Task<HttpResponseMessage>`.

## Verb Methods

| Method | HTTP method |
|---|---|
| `GetAsync` | GET |
| `PostAsync` | POST |
| `PutAsync` | PUT |
| `PatchAsync` | PATCH |
| `DeleteAsync` | DELETE |
| `HeadAsync` | HEAD |
| `OptionsAsync` | OPTIONS |
| `QueryAsync` | QUERY |

Each has four overloads:

```csharp
Task<HttpResponseMessage> GetAsync();
Task<HttpResponseMessage> GetAsync(CancellationToken cancellationToken);
Task<HttpResponseMessage> GetAsync(HttpCompletionOption completionOption);
Task<HttpResponseMessage> GetAsync(HttpCompletionOption completionOption, CancellationToken cancellationToken);
```

Without an argument, the completion option is `ResponseContentRead` and the token is `CancellationToken.None`. To return as soon as the response headers are read, for example before streaming a large body, pass `ResponseHeadersRead`.

```csharp
using var response = await client
    .UsingRoute("photos")
    .GetAsync(HttpCompletionOption.ResponseHeadersRead, cancellationToken);

await using var stream = await response.ReadContentAsStreamAsync(cancellationToken);
```

## SendAsync

`SendAsync` takes any method, either as an `HttpMethod` or a string. A string is upper-cased and must not be null or empty.

```csharp
await client.UsingRoute("posts/9").SendAsync("PURGE");
await client.UsingRoute("posts/9").SendAsync(HttpMethod.Delete, cancellationToken);
```

Overloads combine the method with an optional `HttpCompletionOption` and `CancellationToken`.

## Behavior to Know

- The `HttpRequestMessage` is built and disposed inside the send call. Configuration is read at send time, so changes made after the call do not affect a request already sent.
- A [per-request timeout](timeouts.md) cancels the request through a token that is linked to the token passed to the send method.
- Send methods do not throw on non-success status codes. Check the response's `IsSuccessStatusCode` property. The [`OnSuccess` and `OnFailure` handlers](../responses/handlers.md) cover a narrower case.
