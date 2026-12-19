---
sidebar_position: 3
title: Reading JSON
---

JSON readers extend `HttpResponseMessage` and `Task<HttpResponseMessage>`. Every method has overloads for a `CancellationToken`, and the typed reader also takes `JsonSerializerOptions`.

All of the JSON readers treat only a zero-length body as empty. A body that contains only white space is passed to the parser, which throws a `JsonException`. The XML readers differ: they treat a body that is empty or only white space as empty.

## Typed Objects

```csharp
var user = await client.UsingRoute("users/1").GetAsync().ReadJsonAsync<User>();
```

`ReadJsonAsync<T>` reads the body as a string and deserializes it with `System.Text.Json`.

- An empty body returns `default(T)`: `null` for reference and nullable types, the zero value for other value types.
- A body that is not valid JSON, or does not fit `T`, throws `JsonException`.
- Passing `null` options uses the library defaults (case-insensitive names, numbers allowed as strings). See [JSON Content](../requests/json-content.md#default-options).
- Passing options replaces the defaults.

```csharp
var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
var posts = await client.UsingRoute("posts").GetAsync().ReadJsonAsync<List<Post>>(options);
```

On net7.0 and later, overloads accept a `JsonTypeInfo<T>` or `JsonSerializerContext` for source-generated serialization. These overloads are safe for trimming and Native AOT, and they can be used in any app on net7.0 or later. They do not apply the library's default options, so configure the context instead. See [Native AOT](../advanced/native-aot.md).

## JsonDocument

```csharp
using var doc = await client.UsingRoute("posts/1").GetAsync().ReadJsonDocumentAsync();
var id = doc?.RootElement.GetProperty("id").GetInt32();
```

`ReadJsonDocumentAsync` returns `null` for an empty body. The `JsonDocument` is `IDisposable` and uses pooled memory, so dispose it. A document that is not disposed is still garbage collected, but its pooled arrays are not returned to the pool, which increases allocations. To keep data after the document is disposed, copy the values that are needed into other objects first. Overloads accept `JsonDocumentOptions`.

## JsonObject

Available on net6.0 and later.

```csharp
JsonObject? obj = await client.UsingRoute("posts/1").GetAsync().ReadJsonObjectAsync();
if (obj is not null) obj["status"] = "seen";
```

`ReadJsonObjectAsync` returns `null` for an empty body. Overloads accept `JsonNodeOptions`, `JsonDocumentOptions`, or both, plus a token.
