---
sidebar_position: 1
title: Extension Methods
---

Every fluent method in the library is an extension method, so an application can add its own with the same pattern. A custom builder is not required. Extension methods on `HttpRequestBuilder` work with every builder, and extension methods on `Task<HttpResponseMessage>` or `HttpResponseMessage` add to the response side of the chain.

## Request Methods

An extension method for the request side takes the builder as its first parameter and returns the same builder, so the chain continues. Declare the builder as a generic type parameter that is constrained to `HttpRequestBuilder`, as the library's own methods do. The method then returns the type that it was called on, which keeps the chain typed when the builder is a [custom builder](custom-builders.md).

```csharp
public static class ApiRequestExtensions
{
    public static TBuilder WithApiKey<TBuilder>(this TBuilder builder, string key)
        where TBuilder : HttpRequestBuilder
    {
        return builder.WithHeader("X-Api-Key", key);
    }
}

await client
    .UsingRoute("posts")
    .WithApiKey(apiKey)
    .GetAsync();
```

An extension method declared on `HttpRequestBuilder` instead of `TBuilder` compiles, but it returns `HttpRequestBuilder`. Calls on a custom builder that follow it can no longer use members that are specific to the custom builder.

## Formatting Values

A `WithQueryParameter` overload for a type that the application adds often keeps the formatting in one place. The library converts values with `ToString()`, which uses the current culture for types such as `DateTime`. The following overload formats a `DateTime` with the `"O"` pattern and the invariant culture.

```csharp
public static class QueryParameterExtensions
{
    public static TBuilder WithQueryParameter<TBuilder>(
        this TBuilder builder, string key, DateTime value)
        where TBuilder : HttpRequestBuilder
    {
        return builder.WithQueryParameter(
            key, value.ToString("O", CultureInfo.InvariantCulture));
    }
}

await client.UsingRoute("posts").WithQueryParameter("since", since).GetAsync();
```

When the argument is a `DateTime`, this overload is a better match than the library's `object?` overload, so the compiler selects it.

## Response Methods

Because the reader methods extend `Task<HttpResponseMessage>`, they chain from a send method. An extension method on `Task<HttpResponseMessage>` does the same. The following method throws when the response is not a success, and otherwise reads the JSON body.

```csharp
public static class ResponseExtensions
{
    public static async Task<T?> ReadJsonOrThrowAsync<T>(
        this Task<HttpResponseMessage> responseTask,
        CancellationToken cancellationToken = default)
    {
        using var response = await responseTask.ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        return await response
            .ReadJsonAsync<T>(cancellationToken)
            .ConfigureAwait(false);
    }
}

var post = await client
    .UsingRoute("posts/1")
    .GetAsync()
    .ReadJsonOrThrowAsync<Post>();
```

Because it is the last step of the chain, this method disposes the response. A method that returns the response for further chaining must not dispose it.

## Limits of Extension Methods

An extension method cannot change how a request is sent or how every response is handled. For that, see [Custom Builders](custom-builders.md).
