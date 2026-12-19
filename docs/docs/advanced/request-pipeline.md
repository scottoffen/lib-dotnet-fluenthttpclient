---
sidebar_position: 3
title: Request Pipeline
---

The `With...` methods only record settings on the builder. The request is assembled when it is sent. This page lists what is stored and the order it is applied.

## Builder State

| Property | Set by | Default |
|---|---|---|
| `Route` | `UsingRoute`, `SetRoute` | none |
| `QueryParameters` | `WithQueryParameter(s)` | empty |
| `Content` | `With...Content` | null |
| `BufferRequestContent` | `WithBufferedContent` | false |
| `Cookies` | `WithCookie(s)` | empty |
| `HeaderConfigurators` | `ConfigureHeaders`, authentication methods | empty |
| `OptionConfigurators` (net6.0+) | `ConfigureOptions`, `WithOption` | empty |
| `DeferredConfigurators` | `When(Func<bool>, ...)` | empty |
| `Timeout` | `WithTimeout` | null |
| `Version` | `UsingVersion` | 1.1 |
| `VersionPolicy` (net6.0+) | `UsingVersionPolicy` | `RequestVersionOrLower` |

Most of these are public and can be set directly instead of through the fluent methods.

## Build Order

On each send:

1. Deferred configurators run, in the order added.
2. If `BufferRequestContent` is true and there is content, the content is loaded into memory.
3. The URI is built from the route and `QueryParameters`.
4. The `HttpRequestMessage` is created with the method, URI, content, version, and policy.
5. For `MultipartContent`, `ExpectContinue` is set to false.
6. Headers added with `WithHeader(s)` are applied without validation.
7. Header configurators run, in order.
8. Cookies are written to a single `Cookie` header.
9. Option configurators run, in order.

Because headers from `WithHeader` go first, a header configurator that assigns the same property overwrites it.

## Building a Request Without Sending

On net8.0 and later, `BuildRequestAsync(HttpMethod, CancellationToken)` returns the `HttpRequestMessage` without sending it. It is marked `[Experimental("FHCBUILDREQUEST")]` and may change, so using it requires suppressing that diagnostic.

```csharp
#pragma warning disable FHCBUILDREQUEST
using var request = await client.UsingRoute("posts/1").WithHeader("A", "1").BuildRequestAsync(HttpMethod.Get);
#pragma warning restore FHCBUILDREQUEST
```

The caller must handle the disposal of the returned message.
