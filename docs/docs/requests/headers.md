---
sidebar_position: 4
title: Headers
---

## Simple Headers

`WithHeader` and `WithHeaders` add string headers.

```csharp
await client.UsingRoute("posts")
    .WithHeader("X-Request-Id", requestId)
    .WithHeader("Accept", new[] { "application/json", "text/plain" })
    .WithHeaders(new Dictionary<string, string> { ["X-Tenant"] = "acme" })
    .GetAsync();
```

| Method | Input |
|---|---|
| `WithHeader(key, string value)` | One value. |
| `WithHeader(key, IEnumerable<string> values)` | Several values for one header. |
| `WithHeaders(IEnumerable<KeyValuePair<string, string>>)` | Many headers. |
| `WithHeaders(IEnumerable<KeyValuePair<string, IEnumerable<string>>>)` | Many headers with multiple values. |

Rules:

- Names are case-insensitive.
- Adding the same name again appends. It does not replace.
- Values are added without validation, so the request is sent as written.
- `Host`, `Content-Length`, and `Transfer-Encoding` throw `ArgumentException`. Set the route or content instead.
- A null key or value throws `ArgumentNullException`. When a bulk call hits a bad entry, earlier entries have already been added.

## Strongly Typed Headers

`ConfigureHeaders` exposes the request's `HttpRequestHeaders` when the request is built. For headers with typed values, call this method.

```csharp
await client.UsingRoute("posts")
    .ConfigureHeaders(h =>
    {
        h.CacheControl = new CacheControlHeaderValue { NoCache = true };
        h.IfModifiedSince = DateTimeOffset.UtcNow.AddHours(-1);
        h.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json", 0.9));
    })
    .GetAsync();
```

Calls accumulate and run in order, after the simple headers are applied. Content headers such as `Content-Type` are not on `HttpRequestHeaders`; they come from the [content](content.md).

`ConfigureHeaders` does not apply the reserved header check that `WithHeader` and `WithHeaders` apply, so it can set `Host` (`h.Host`) and `Transfer-Encoding` (`h.TransferEncodingChunked`). Because the runtime otherwise derives these values from the request URI and the content, set them only when the request requires it. `Content-Length` is a content header, so it is not available there. To influence it, see [Buffering](content.md#buffering).
