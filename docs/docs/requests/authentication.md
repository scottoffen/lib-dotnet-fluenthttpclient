---
sidebar_position: 5
title: Authentication
---

These methods set the `Authorization` header. A later call replaces an earlier one.

| Method | Header value |
|---|---|
| `WithAuthentication(scheme, token)` | `scheme token` |
| `WithOAuthBearerToken(token)` | `Bearer token` |
| `WithBasicAuthentication(token)` | `Basic token`, where the token is already Base64 encoded |
| `WithBasicAuthentication(username, password)` | `Basic` plus the Base64 (UTF-8) encoding of `username:password` |

```csharp
await client.UsingRoute("users/1").WithOAuthBearerToken(accessToken).GetAsync();
await client.UsingRoute("users/1").WithBasicAuthentication("ada", "secret").GetAsync();
await client.UsingRoute("users/1").WithAuthentication("ApiKey", key).GetAsync();
```
Arguments cannot be null; passing null throws `ArgumentNullException`.

:::warning

Because Basic authentication Base64 encodes the credentials and does not encrypt them, send it only over HTTPS, and do not log the `Authorization` header or the password.

:::

## Fetching and Refreshing Tokens

The library does not fetch, cache, or refresh tokens. To supply a token to every request from a client, add a `DelegatingHandler` to that client. The handler runs for each request before it is sent, so it can look up a current token and set the `Authorization` header.

```csharp
public class TokenHandler(ITokenProvider tokens) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await tokens.GetTokenAsync(cancellationToken);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return await base.SendAsync(request, cancellationToken);
    }
}

services.AddTransient<TokenHandler>();
services.AddHttpClient("api", c => c.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/"))
    .AddHttpMessageHandler<TokenHandler>();
```

`ITokenProvider` stands for the application's own type that returns a valid access token. Replace it with the type that handles token storage and refresh. A request that also calls `WithOAuthBearerToken` has its header assigned by the builder first, and the handler then overwrites it.

For more on registering handlers, see [Make HTTP requests using IHttpClientFactory](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory#outgoing-request-middleware) in the Microsoft documentation.
