---
sidebar_position: 6
title: Cookies
---

`WithCookie` and `WithCookies` add cookies to a single request. They are written into one `Cookie` header, joined with `; `.

```csharp
await client.UsingRoute("todos")
    .WithCookie("session", sessionId)
    .WithCookies(new Dictionary<string, string> { ["theme"] = "dark", ["lang"] = "en" })
    .GetAsync();
// Cookie: session=<sessionId>; theme=dark; lang=en
```

| Method | Notes |
|---|---|
| `WithCookie(name, value, encode = true)` | A null name throws `ArgumentNullException`. An empty or white-space name throws `ArgumentException`. A null value is sent as an empty string. |
| `WithCookies(IEnumerable<KeyValuePair<string, string>>, encode = true)` | Calls `WithCookie` for each pair. |

## Encoding

By default each value goes through `Uri.EscapeDataString`, so `a b;c` is sent as `a%20b%3Bc`. When the value is already encoded or must be sent byte for byte, pass `encode: false`. Cookie names are never encoded.

## Limits

- Adding a cookie with an existing name replaces it.
- Cookies are stored on the builder (`builder.Cookies`) and apply to that request only. To store cookies sent by the server, use a `CookieContainer` on the client's handler.
