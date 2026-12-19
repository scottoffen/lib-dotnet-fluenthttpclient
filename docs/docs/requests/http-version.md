---
sidebar_position: 11
title: HTTP Version
---

New builders use HTTP/1.1 and, on net6.0 and later, `HttpVersionPolicy.RequestVersionOrLower`.

| Method | Availability |
|---|---|
| `UsingVersion(string version)` | All targets. Parsed with `Version.TryParse`; an invalid string throws `ArgumentException`. |
| `UsingVersion(int major, int minor)` | All targets. |
| `UsingVersion(Version version)` | All targets. |
| `UsingVersion(string version, HttpVersionPolicy policy)` | net6.0 and later. |
| `UsingVersion(Version version, HttpVersionPolicy policy)` | net6.0 and later. |
| `UsingVersionPolicy(HttpVersionPolicy policy)` | net6.0 and later. |

```csharp
await client
    .UsingRoute("posts")
    .UsingVersion(2, 0)
    .UsingVersionPolicy(HttpVersionPolicy.RequestVersionOrHigher)
    .GetAsync();
```

Note that `UsingVersion(int, int)` has no policy overload; set the policy separately with `UsingVersionPolicy`.

The version and policy are applied to the `HttpRequestMessage`. Whether the connection can use the version depends on the handler and the server. The [`HttpVersionPolicy` enumeration](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpversionpolicy) in the Microsoft documentation describes what each value does.
