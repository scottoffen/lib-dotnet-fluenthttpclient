---
sidebar_position: 1
title: Routes and Clients
---

Every request starts from an `HttpClient` and one of the methods below.

| Method | Result |
|---|---|
| `client.UsingBase()` | Builder with no route. The request goes to `HttpClient.BaseAddress`. |
| `client.UsingRoute(string route)` | Builder with a relative or absolute route. |
| `client.UsingRoute(Uri uri)` | Same, from a `Uri`. |

Each has a generic form (`UsingBase<TBuilder>()`, `UsingRoute<TBuilder>(...)`) that creates a custom builder type. See [Custom Builders](../advanced/custom-builders.md).

```csharp
var client = new HttpClient { BaseAddress = new Uri("https://jsonplaceholder.typicode.com/posts/") };

await client.UsingBase().GetAsync();            // https://jsonplaceholder.typicode.com/posts/
await client.UsingRoute("1").GetAsync();        // https://jsonplaceholder.typicode.com/posts/1
await client.UsingRoute("https://jsonplaceholder.typicode.com/users/1").GetAsync();
```

A request requires a base address, a route, or both. If neither exists, sending throws an `ArgumentException`.

## Trailing Slashes

:::warning

This is the most common cause of requests that go to the wrong URL. When the base address has a path, it must end with `/`, and a route must not start with `/`. A missing trailing slash drops the last segment of the base path, and a leading slash discards the base path. Neither case throws an exception. The request is sent to the resolved URL.

:::

A relative route is resolved against the base address using standard `Uri` rules, which this library does not change. These are the relative reference resolution rules in [RFC 3986, section 5](https://datatracker.ietf.org/doc/html/rfc3986#section-5). The following table shows how the base address and route combine.

| Base address | Route | Request URI |
|---|---|---|
| `https://jsonplaceholder.typicode.com/posts/` | `1` | `https://jsonplaceholder.typicode.com/posts/1` |
| `https://jsonplaceholder.typicode.com/posts` | `1` | `https://jsonplaceholder.typicode.com/1` |
| `https://jsonplaceholder.typicode.com/posts/` | `/1` | `https://jsonplaceholder.typicode.com/1` |
| `https://jsonplaceholder.typicode.com/users/1/posts` | `/5` | `https://jsonplaceholder.typicode.com/5` |

The last row shows a common attempt to compensate for a missing trailing slash by adding a leading slash to the route. The leading slash does not append to the base path. It replaces all of it, including `users/1/posts`, so the request goes to the host root. The correct fix is the base address `https://jsonplaceholder.typicode.com/users/1/posts/` with the route `5`.

End the base address with `/` and write routes without a leading slash. An absolute route ignores the base address.

## Validation

- The route is trimmed. An empty or whitespace route throws `ArgumentException`; a null route throws `ArgumentNullException`.
- A route containing `?` or `#` throws `ArgumentException`. Use [query parameters](query-parameters.md) instead.
- A client whose `BaseAddress` has a query string or fragment throws `ArgumentException` when the builder is created.
- A null client throws `ArgumentNullException`.
