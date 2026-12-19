---
sidebar_position: 3
title: Query Parameters
---

Query values are collected on the builder and appended to the route when the request is built. Keys and values are escaped with `Uri.EscapeDataString`.

```csharp
await client
    .UsingRoute("posts")
    .WithQueryParameter("title_like", "fluent http")
    .WithQueryParameter("_page", 2)
    .GetAsync();
// posts?title_like=fluent%20http&_page=2
```

## Adding Values

| Method | Notes |
|---|---|
| `WithQueryParameter(key, string? value)` | A null value renders the key with no `=`, as in `?flag`. |
| `WithQueryParameter(key, object? value)` | Uses `ToString()`. Null is treated as null. |
| `WithQueryParameter(key, IEnumerable<string?> values)` | Adds one entry per value. |
| `WithQueryParameter(key, IEnumerable<object?> values)` | Same, with `ToString()`. |
| `WithQueryParameters(...)` | Adds many entries from key/value pairs, where the value is `string?`, `object?`, `IEnumerable<string?>`, or `IEnumerable<object?>`. |
| `WithQueryParameterIfNotNull(key, value)` | Adds the entry only when the value is not null. Takes `string?` or `object?`. |

Calling a method twice with the same key keeps both values.

```csharp
await client.UsingRoute("posts")
    .WithQueryParameter("userId", new[] { "1", "2" })
    .WithQueryParameter("userId", "3")
    .GetAsync();
// posts?userId=1&userId=2&userId=3

await client.UsingRoute("posts")
    .WithQueryParameterIfNotNull("_page", page)   // skipped when page is null
    .GetAsync();
```

Objects are not formatted by the library. `DateTime`, `decimal`, and similar types use their current-culture `ToString()`, so convert them to strings before adding when the server expects a specific format:

```csharp
.WithQueryParameter("since", since.ToString("O", CultureInfo.InvariantCulture))
```

To format a type that is added often in one place, add an extension method. See [Extension Methods](../advanced/extension-methods.md#formatting-values).

## The Collection

`builder.QueryParameters` is an `HttpQueryParameterCollection` and can be used directly. Keys are case-sensitive and cannot be empty or white space.

| Member | Behavior |
|---|---|
| `Add(key, value)`, `AddRange(key, values)` | Append values to the key. |
| `Set(key, value)`, `SetRange(key, values)` | Replace all values for the key. |
| `Remove(key)`, `Clear()` | Remove one key, or all. |
| `ContainsKey(key)`, `TryGetValues(key, out values)`, indexer | Read values. The indexer throws `KeyNotFoundException` for a missing key. |
| `Count`, `IsEmpty` | Number of keys. |
| `ToQueryString()` | Returns the string with a leading `?`, or an empty string. |

A key set to an empty list through `SetRange(key, [])` renders as a bare flag.
