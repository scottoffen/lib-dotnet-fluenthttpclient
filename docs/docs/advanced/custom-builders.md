---
sidebar_position: 2
title: Custom Builders
---

A custom builder is a subclass of `HttpRequestBuilder` that changes how requests are sent or how responses are handled for a specific API. The primary mechanism is overriding the `virtual` `SendAsync` method, which every send method (`GetAsync`, `PostAsync`, and the rest) calls. The builder is created with the generic forms of `UsingBase` and `UsingRoute`, or with an extension method on `HttpClient` that returns the custom builder, as described in [Extension Methods on HttpClient](#extension-methods-on-httpclient).

A custom builder is not required to add a method to the fluent chain. Extension methods on `HttpRequestBuilder` work on every builder. See [Extension Methods](extension-methods.md).

## Example

The following builder throws an exception that contains the status code and body when the server responds with a non-success status code. Every request made with the builder gets that handling, and callers do not repeat the status check.

```csharp
public class ApiException(HttpStatusCode statusCode, string body)
    : Exception($"The API responded with {(int)statusCode}.")
{
    public HttpStatusCode StatusCode { get; } = statusCode;
    public string Body { get; } = body;
}

public class ApiRequestBuilder : HttpRequestBuilder
{
    public ApiRequestBuilder(HttpClient client) : base(client) { }
    public ApiRequestBuilder(HttpClient client, string route) : base(client, route) { }
    public ApiRequestBuilder(HttpClient client, Uri route) : base(client, route) { }

    public override async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        HttpCompletionOption completionOption,
        CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(method, completionOption, cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            return response;
        }

        var statusCode = response.StatusCode;
        var body = await response.ReadContentAsStringAsync(cancellationToken);
        response.Dispose();

        throw new ApiException(statusCode, body);
    }
}

var post = await client
    .UsingRoute<ApiRequestBuilder>("posts/1")
    .WithTimeout(10)     // still returns ApiRequestBuilder
    .GetAsync()
    .ReadJsonAsync<Post>();
```

Other uses follow the same pattern, such as retrying a request or logging each request and response for the API.

A custom builder stores the state for one request, the same as the base builder. Create a new builder for each request.

## Requirements

The generic forms find constructors by reflection. The builder type must declare public constructors with exactly these signatures, as shown above:

- `(HttpClient)` for `UsingBase<TBuilder>()`
- `(HttpClient, string)` for `UsingRoute<TBuilder>(string)`
- `(HttpClient, Uri)` for `UsingRoute<TBuilder>(Uri)`

The factory looks up all three constructors the first time it is used for a type. If one is missing, the lookup throws an `InvalidOperationException` that names it, wrapped in a `TypeInitializationException`, even when only one of the forms is called. Declare all three.

The base constructors are `protected internal`, so derived classes in other assemblies can call them.

## Extension Methods on HttpClient

An application can add its own extension methods on `HttpClient` that return the custom builder. The methods call the constructors directly, so the generic forms are not needed.

```csharp
public static class ApiClientExtensions
{
    public static ApiRequestBuilder UsingApi(this HttpClient client) =>
        new ApiRequestBuilder(client);

    public static ApiRequestBuilder UsingApi(this HttpClient client, string route) =>
        new ApiRequestBuilder(client, route);

    public static ApiRequestBuilder UsingApi(this HttpClient client, Uri route) =>
        new ApiRequestBuilder(client, route);
}

var post = await client
    .UsingApi("posts/1")
    .WithTimeout(10)     // still returns ApiRequestBuilder
    .GetAsync()
    .ReadJsonAsync<Post>();
```

:::info
**Trimmed and Native AOT apps that use a custom builder must create it with its own extension methods.** The extension methods call the constructors directly and are safe in those apps. The generic forms use reflection and are marked `RequiresDynamicCode` and `RequiresUnreferencedCode`.
:::

## Members Available to Derived Types

| Member | Use |
|---|---|
| `SetRoute(string)`, `SetRoute(Uri)` | Because a factory can create a builder before the route is known, a derived type can set or replace the route after construction. The route is validated the same way as a route passed to a constructor. |
| `SendAsync(HttpMethod, HttpCompletionOption, CancellationToken)` | `virtual`. Because every verb method and every other `SendAsync` overload calls this one, overriding it applies behavior to all requests in one place, such as throwing an exception on a failure status code, retrying, or logging. |
| Public properties | `Content`, `Cookies`, `QueryParameters`, `Timeout`, `Version`, `VersionPolicy`, and the configurator lists. Because the request is not built until it is sent, a derived type can read or change these in a `SendAsync` override or a constructor before calling the base implementation. |
| `InternalHeaders` | The dictionary that `WithHeader` stores values in, and that the request headers are built from. Because it is accessible to derived types, a constructor can add a header that every request to the API must send. |
