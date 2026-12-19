---
sidebar_position: 1
title: FluentHttpClient
slug: /
---

FluentHttpClient is a chainable, readable API layered on top of `HttpClient`. It replaces long blocks of request setup with a single expression: create a builder, configure the route, query parameters, headers, cookies, authentication, and content, send it, and read the result, with very little ceremony. JSON and XML are handled in both directions, and success and failure handlers, conditional configuration, per-request timeouts, and content buffering are built in. It targets .NET Standard 2.0 through .NET 10, so it runs on older runtimes and current ones, ships with strong-named assemblies, and is AOT compatible, with source-generated JSON overloads for trimmed and Native AOT apps.

`UsingBase` and `UsingRoute` create a request builder from an `HttpClient`. Extension methods on the builder configure and send the request, and extension methods on the response read its content. The library does not replace `HttpClient` and does not create or manage one, so existing clients, handlers, and `IHttpClientFactory` setups keep working.

Install the package from [nuget.org](https://www.nuget.org/packages/FluentHttpClient). A few members exist only on newer targets. Those exceptions are documented on the page for each feature.

## Example

Most examples in this documentation use [JSONPlaceholder](https://jsonplaceholder.typicode.com), a free public REST API for testing. Requests that create or change data return a simulated response, and the change is not persisted.

```csharp
using FluentHttpClient;

var client = new HttpClient { BaseAddress = new Uri("https://jsonplaceholder.typicode.com/") };

// GET https://jsonplaceholder.typicode.com/posts?userId=1
var posts = await client
    .UsingRoute("posts")
    .WithQueryParameter("userId", 1)
    .WithTimeout(10)
    .GetAsync()
    .ReadJsonAsync<List<Post>>();

// POST https://jsonplaceholder.typicode.com/posts with a JSON body
using var response = await client
    .UsingRoute("posts")
    .WithJsonContent(new Post { UserId = 1, Title = "Hello", Body = "First post" })
    .PostAsync();

if (!response.IsSuccessStatusCode)
{
    Console.WriteLine($"Failed: {(int)response.StatusCode}");
}

public class Post
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
}
```

:::warning

A base address that has a path must end with `/`, for example `https://example.com/api/v1/` (the route, such as `posts`, supplies the rest). Without it, the last path segment is replaced instead of extended. A route must not start with `/`. A leading slash makes the route absolute to the host, so it replaces the whole path of the base address and the request goes to the wrong URL. See [Routes and Clients](requests/routes-and-clients.md#trailing-slashes) for examples.

:::

## Feature Overview

| Area | Methods |
|---|---|
| Starting a request | `UsingBase`, `UsingRoute` |
| Request parts | query parameters, headers, cookies, authentication, content (string, form, JSON, XML, any `HttpContent`) |
| Per-request settings | timeout, HTTP version and policy, `HttpRequestOptions`, buffering |
| Sending | `GetAsync`, `PostAsync`, `PutAsync`, `PatchAsync`, `DeleteAsync`, `HeadAsync`, `OptionsAsync`, `QueryAsync`, `SendAsync` |
| Responses | `OnSuccess`, `OnFailure`, `When`, and readers for string, stream, bytes, JSON, and XML |

## Supported Targets

| Target | Notes |
|---|---|
| .NET Standard 2.0 | Also used by .NET Framework 4.6.1 and later. Requires a `System.Text.Json` reference of version 4.6.0 or later. |
| .NET Standard 2.1 | Requires a `System.Text.Json` reference of version 6.0.10 or later. |
| .NET 6 through .NET 10 | `System.Text.Json` is part of the framework. |

The package does not reference `System.Text.Json` transitively for the .NET Standard builds. A project that does not target .NET 6 or later, including a .NET Framework project that uses the .NET Standard 2.0 build, must add its own package reference to `System.Text.Json`. A higher version than the minimum is recommended.

## Limits

- Query strings belong in `WithQueryParameter`. A route or base address that already contains `?` or `#` is rejected.
- Response readers consume the content stream. Unless the handler buffers it, content can be read once.
- Methods that return an `HttpResponseMessage` do not dispose it. The caller is responsible for disposal.
- Reflection-based JSON and XML helpers are not trim or Native AOT safe. See [Native AOT](advanced/native-aot.md).
