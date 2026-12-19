---
sidebar_position: 2
title: Reading Content
---

These readers extend `HttpResponseMessage` and `Task<HttpResponseMessage>`. Each has an overload with a `CancellationToken`.

| Method | Returns | When there is no content |
|---|---|---|
| `ReadContentAsStringAsync()` | `Task<string>` | `string.Empty` |
| `ReadContentAsStreamAsync()` | `Task<Stream>` | `Stream.Null` |
| `ReadContentAsByteArrayAsync()` | `Task<byte[]>` | empty array |

```csharp
string text = await client.UsingRoute("posts/1").GetAsync().ReadContentAsStringAsync();
byte[] photo = await client.UsingRoute("photos/1").GetAsync().ReadContentAsByteArrayAsync();
```

## Consuming Content

Reading consumes the content stream. With the default `ResponseContentRead` completion option the handler buffers the body, and reading it again usually works. With `ResponseHeadersRead` the body can be read once. To use the body twice, read it into a string or byte array and work from that.

The following example logs the body and then deserializes it. With `ResponseHeadersRead`, the first read consumes the stream, so the second read can throw an `InvalidOperationException` or return no data, depending on the handler.

```csharp
using var response = await client
    .UsingRoute("posts/1")
    .GetAsync(HttpCompletionOption.ResponseHeadersRead);

var body = await response.ReadContentAsStringAsync();
logger.LogDebug("Response body: {Body}", body);

var post = await response.ReadJsonAsync<Post>();   // the content was already read
```

To use the body twice, read it once and work from the string:

```csharp
using var response = await client
    .UsingRoute("posts/1")
    .GetAsync(HttpCompletionOption.ResponseHeadersRead);

var body = await response.ReadContentAsStringAsync();
logger.LogDebug("Response body: {Body}", body);

var post = JsonSerializer.Deserialize<Post>(body);
```

## Cancellation

The token only applies to reading the content. It does not cancel the request, which is canceled by passing a token to the send method. On targets before net6.0, the token is checked before the read starts and cannot interrupt it.

## Multipart Responses

A response can have a `multipart/*` content type, such as `multipart/mixed` or `multipart/byteranges`. The library has no multipart reader. `ReadContentAsStringAsync`, `ReadContentAsStreamAsync`, and `ReadContentAsByteArrayAsync` return the body as a single value, with the part boundaries included.

To read the parts, get the response stream and split it with a multipart parser. The boundary that separates the parts is the `boundary` parameter of the `Content-Type` header:

```csharp
using var response = await client
    .UsingRoute("posts")
    .GetAsync(HttpCompletionOption.ResponseHeadersRead);

var boundary = response.Content.Headers.ContentType!
    .Parameters.First(p => p.Name == "boundary").Value!.Trim('"');

await using var stream = await response.ReadContentAsStreamAsync();
// Pass the stream and the boundary to a multipart parser.
```

## Status Codes

None of these methods look at the status code. Error bodies are returned like any other body.
