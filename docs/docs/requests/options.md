---
sidebar_position: 12
title: Request Options
---

Available on net6.0 and later. These methods set values on [`HttpRequestMessage.Options`](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httprequestmessage.options), which handlers in the pipeline can read. The [`HttpRequestOptions`](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httprequestoptions) and [`HttpRequestOptionsKey<T>`](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httprequestoptionskey-1) pages in the Microsoft documentation describe the types.

Options are not sent over the network. Only code in the same process that can access the `HttpRequestMessage`, such as a `DelegatingHandler`, can read them. Typical uses are per-request flags for custom handlers, and values such as a correlation ID or tenant identifier that must not be sent as headers.

```csharp
var TenantKey = new HttpRequestOptionsKey<string>("tenant");

await client
    .UsingRoute("posts")
    .WithOption(TenantKey, "acme")
    .ConfigureOptions(o => o.Set(new HttpRequestOptionsKey<bool>("skip-cache"), true))
    .GetAsync();
```

| Method | Use |
|---|---|
| `WithOption<T>(HttpRequestOptionsKey<T> key, T value)` | Set one typed value. |
| `ConfigureOptions(Action<HttpRequestOptions> action)` | Run any code against the options. |

Both store an action on the builder. The actions run, in order, when the request is built.
