---
sidebar_position: 7
title: Content
---

Request content is stored in `builder.Content`. Each `With...Content` call replaces whatever was set before. For JSON and XML bodies, see [JSON Content](json-content.md) and [XML Content](xml-content.md).

## Strings

`WithContent(string content, ...)` creates a `StringContent`. The overloads accept an optional `Encoding` and an optional media type. When the encoding is not provided, the content is encoded as UTF-8. When the media type is not provided, the `Content-Type` is `text/plain`. The following table shows what each overload uses.

| Overload | Encoding | Media type |
|---|---|---|
| `WithContent(content)` | UTF-8 | `text/plain` |
| `WithContent(content, Encoding)` | The provided encoding | `text/plain` |
| `WithContent(content, string mediaType)` | UTF-8 | The provided media type |
| `WithContent(content, Encoding, string mediaType)` | The provided encoding | The provided media type |
| `WithContent(content, MediaTypeHeaderValue)` | UTF-8 | The provided media type |
| `WithContent(content, Encoding, MediaTypeHeaderValue)` | The provided encoding | The provided media type |

A `MediaTypeHeaderValue` replaces the `Content-Type` header as it is, so the header contains only the parameters that the value contains.

```csharp
await client.UsingRoute("posts")
    .WithContent("plain text body", Encoding.UTF8, "text/plain")
    .PostAsync();
```

Null arguments throw `ArgumentNullException`.

## Form Data

`WithFormContent` creates `FormUrlEncodedContent` (`application/x-www-form-urlencoded`).

```csharp
await client.UsingRoute("posts")
    .WithFormContent(new Dictionary<string, string>
    {
        ["title"] = "Hello",
        ["body"] = "First post"
    })
    .PostAsync();
```

The overload that takes `IEnumerable<KeyValuePair<string, string>>` allows the same key more than once.

## Any HttpContent

`WithContent(HttpContent content)` accepts anything derived from `HttpContent`, such as `MultipartFormDataContent`, `StreamContent`, or `ByteArrayContent`.

```csharp
var form = new MultipartFormDataContent
{
    { new StringContent("Quarterly"), "title" },
    { new StreamContent(File.OpenRead("report.pdf")), "file", "report.pdf" }
};

await client.UsingRoute("photos").WithContent(form).PostAsync();
```

When the content is a `MultipartContent`, the builder sets `Expect: 100-continue` to false on the request.

## Buffering

`WithBufferedContent()` loads the request content into memory before the request is sent.

### Reasons to Buffer

When `HttpClient` cannot determine the length of the content before sending, it sends the body with `Transfer-Encoding: chunked` and no `Content-Length` header. Many servers handle this correctly. Some older servers, proxies, and gateways do not. Depending on the server, a chunked request body produces a `411 Length Required` response, a `400 Bad Request` response, a dropped connection, or a body that is read incorrectly.

Buffering reads the whole content first, so the length is known and the request is sent with a `Content-Length` header. Enable it when a server responds with one of those failures, or when the server is known to require `Content-Length`.

Buffering also allows the same content to be sent more than once. Content over a stream that cannot be rewound can be sent only once, so when a `DelegatingHandler` sends the request a second time, such as to retry it, the second send throws an `InvalidOperationException` with the message "The stream was already consumed." Buffered content can be sent again.

```csharp
await client.UsingRoute("uploads")
    .WithContent(new StreamContent(stream))
    .WithBufferedContent()
    .PostAsync();
```

### Effect on Content Types

Content that can report its length, such as `StringContent`, `ByteArrayContent`, and `FormUrlEncodedContent`, is sent with a `Content-Length` header without buffering. That includes the content created by `WithJsonContent`, `WithXmlContent`, `WithFormContent`, and the string overloads of `WithContent`. Buffering matters for content with an unknown length, such as a `StreamContent` over a stream that cannot report its length, or a custom `HttpContent` that streams its output.

### Cost

The whole payload is stored in memory until the request completes. For large uploads, that memory use can be significant, so leave buffering off unless a server requires it. Buffering has no effect when no content is set.
