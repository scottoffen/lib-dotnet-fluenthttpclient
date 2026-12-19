---
sidebar_position: 13
title: Conditional Configuration
---

`When` applies configuration only if a condition holds, without breaking the chain. It has two forms with different timing.

## Immediate

```csharp
await client.UsingRoute("posts")
    .When(onlyMine, b => b.WithQueryParameter("userId", 1))
    .GetAsync();
```

`When(bool condition, Action<TBuilder> configure)` checks the condition now. If true, `configure` runs now. It is an `if` kept inside the chain.

## Deferred

```csharp
await client.UsingRoute("posts")
    .When(() => flags.IsEnabled("beta"), b => b.WithHeader("X-Beta", "1"))
    .GetAsync();
```

`When(Func<bool> predicate, Action<TBuilder> configure)` stores the pair on `builder.DeferredConfigurators`. The predicate runs each time a request is built from the builder, just before the URI, headers, and cookies are assembled. For state that is only known at send time, use this form.

Because deferred configurators run at every build, sending the same builder twice evaluates the predicate twice, and `configure` runs again each time it is true. Configuration that adds values (headers, query parameters) then adds them again.

## Not the Same `When`

`When` on a builder (above) is unrelated to `When` on a `Task<HttpResponseMessage>`, which runs a handler on the response. See [Response Handlers](../responses/handlers.md).
