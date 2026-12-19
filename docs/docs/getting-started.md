---
sidebar_position: 2
title: Getting Started
---

A request has three stages: create a builder from an `HttpClient`, configure it, and send it. The readers and handlers that follow the send call work on the `Task<HttpResponseMessage>` it returns.

## Create a Builder

All extension methods are in the `FluentHttpClient` namespace.

```csharp
using FluentHttpClient;

var client = new HttpClient { BaseAddress = new Uri("https://jsonplaceholder.typicode.com/") };

var builder = client.UsingRoute("users/1");
```

`UsingRoute` takes a string or a `Uri`. `UsingBase` takes no route and targets the client's base address as is. See [Routes and Clients](requests/routes-and-clients.md).

A builder stores the state for one request, so create a new builder for each request. Sending the same builder again repeats its [deferred configuration](requests/conditional.md#deferred), which adds those values a second time.

## Configure and Send

Each `With...` method returns the builder, so calls chain. Configuration is stored on the builder and applied when the request is sent.

A send method sends the request. Send methods are named for the HTTP method they use: `GetAsync`, `PostAsync`, `PutAsync`, `PatchAsync`, `DeleteAsync`, `HeadAsync`, `OptionsAsync`, and `QueryAsync`. `SendAsync` accepts any HTTP method. Each returns `Task<HttpResponseMessage>`. See [Sending Requests](requests/sending.md).

In the following example, `GetAsync()` sends a GET request to `users?username=Bret`.

```csharp
var response = await client
    .UsingRoute("users")
    .WithQueryParameter("username", "Bret")
    .WithHeader("X-Request-Id", requestId)
    .GetAsync();
```

## Read the Response

Reader methods extend both `HttpResponseMessage` and `Task<HttpResponseMessage>`, so they chain directly from the send call.

```csharp
var user = await client
    .UsingRoute("users/1")
    .GetAsync()
    .ReadJsonAsync<User>();
```

Chained readers do not check the status code. A 404 with an empty body returns `null` from `ReadJsonAsync<T>`, and a 500 with an HTML body throws a `JsonException`. To branch on the status code first, hold the response and check its `IsSuccessStatusCode` property:

```csharp
using var response = await client
    .UsingRoute("users/1")
    .GetAsync();

if (!response.IsSuccessStatusCode)
{
    logger.LogWarning("Lookup failed: {Status}", response.StatusCode);
    return null;
}

var user = await response.ReadJsonAsync<User>();
```

`OnSuccess` and `OnFailure` run a handler in the middle of a chain. They cover a narrower case than this check. See [Response Handlers](responses/handlers.md).

## Dispose Responses

`HttpResponseMessage` is `IDisposable`. The reader methods read the content but leave the response alone, so a response held in a variable should be disposed:

```csharp
using var response = await client.UsingRoute("users/1").GetAsync();
var text = await response.ReadContentAsStringAsync();
```

## With IHttpClientFactory

The library requires only an `HttpClient`, so any resolvable client works, including named and typed clients:

```csharp
public class UserService(HttpClient client)
{
    public Task<User?> GetAsync(int id) =>
        client.UsingRoute($"users/{id}").GetAsync().ReadJsonAsync<User>();
}
```
