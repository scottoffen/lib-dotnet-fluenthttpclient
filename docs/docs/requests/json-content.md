---
sidebar_position: 8
title: JSON Content
---

`WithJsonContent` serializes an object with `System.Text.Json` and sets it as a `StringContent` with UTF-8 encoding. The media type is `application/json` unless another is passed.

```csharp
await client
    .UsingRoute("posts")
    .WithJsonContent(new Post { Title = "Hello", Tags = ["a", "b"] })
    .PostAsync();
```

## Overloads

For a typed value, `WithJsonContent<TBuilder, T>(value, ...)` accepts these optional arguments, in this order:

| Argument | Effect |
|---|---|
| `JsonSerializerOptions options` | Replaces the default options. |
| `string contentType` | Media type string, for example `application/merge-patch+json`. |
| `MediaTypeHeaderValue` | Media type as an object. |

The overloads cover each of these alone and with options. On net7.0 and later, there are also overloads that take a `JsonTypeInfo<T>` or a `JsonSerializerContext` for source-generated serialization. These overloads are safe for trimming and Native AOT, and they can be used in any app on net7.0 or later. They do not apply the library's default options, so configure the context instead. See [Native AOT](../advanced/native-aot.md).

To send JSON that already exists as text, pass a string: `WithJsonContent(json)`, with optional `Encoding` and content type arguments.

```csharp
await client.UsingRoute("posts").WithJsonContent("""{ "id": 1 }""").PostAsync();
await client.UsingRoute("posts/1").WithJsonContent(patchJson, "application/merge-patch+json").PatchAsync();
```

## Default Options

When no options are passed, the library uses these:

| Setting | Value |
|---|---|
| `PropertyNameCaseInsensitive` | `true` |
| `NumberHandling` | `AllowReadingFromString` (not set on netstandard2.0) |
| `DefaultIgnoreCondition` | `WhenWritingNull`, so null properties are omitted (not set on netstandard2.0) |

Property names are otherwise unchanged, so `Title` is written as `Title`. For camelCase or other naming policies, pass a custom `JsonSerializerOptions`:

```csharp
var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
await client.UsingRoute("posts").WithJsonContent(post, options).PostAsync();
```

The same defaults apply when reading with [`ReadJsonAsync`](../responses/json.md), so the two stay symmetric when neither uses custom options.

## Notes

- A null value throws `ArgumentNullException`.
- The reflection-based overloads are not trim or AOT safe.
