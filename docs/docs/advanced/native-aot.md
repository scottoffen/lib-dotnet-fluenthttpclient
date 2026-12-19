---
sidebar_position: 4
title: Trimming and Native AOT
---

The assembly is marked AOT compatible, but a few members use reflection and carry `RequiresDynamicCode` or `RequiresUnreferencedCode` attributes. Calling them from a trimmed or Native AOT app produces warnings at build time.

## Safe in AOT

Members that do not serialize, deserialize, or construct builders by type are safe. That includes routes, query parameters, headers, cookies, authentication, string, form, and `HttpContent` content, timeouts, versions, options, handlers, and the string, stream, byte array, `JsonDocument`, `JsonObject`, and `XElement` readers.

## JSON With Source Generation

On net7.0 and later, JSON methods have overloads that take type metadata:

```csharp
[JsonSerializable(typeof(Post))]
[JsonSerializable(typeof(List<Post>))]
internal partial class AppJsonContext : JsonSerializerContext { }

var posts = await client
    .UsingRoute("posts")
    .WithJsonContent(newPost, AppJsonContext.Default.Post)
    .PostAsync()
    .ReadJsonAsync(AppJsonContext.Default.Post);
```

| Direction | Overload |
|---|---|
| Write | `WithJsonContent(value, JsonTypeInfo<T>)` and `WithJsonContent(value, JsonSerializerContext)`, each also with a content type string |
| Read | `ReadJsonAsync(JsonTypeInfo<T>, token)` and `ReadJsonAsync<T>(JsonSerializerContext, token)`, on both `HttpResponseMessage` and `Task<HttpResponseMessage>` |

A `JsonSerializerContext` passed to these methods must contain metadata for `T`, or an `InvalidOperationException` is thrown. The library's default options are not applied; configure the context instead.

These overloads do not exist on netstandard targets or net6.0.

## Not AOT Safe

| Member | Reason |
|---|---|
| `WithJsonContent` with options, `ReadJsonAsync<T>` with options | Reflection-based `System.Text.Json` |
| `WithXmlContent<T>`, `ReadXmlAsync<T>` | `XmlSerializer` |
| `UsingBase<TBuilder>`, `UsingRoute<TBuilder>` | Constructs the builder by reflection |

:::info
**Trimmed and Native AOT apps that use a custom builder must create it with its own extension methods on `HttpClient`.** The extension methods call the constructors directly and are safe in those apps. The generic forms use reflection. See [Custom Builders](custom-builders.md#extension-methods-on-httpclient) for an example.
:::
