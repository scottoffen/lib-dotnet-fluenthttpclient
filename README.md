# FluentHttpClient

[![docs](https://img.shields.io/badge/docs-github.io-blue)](https://scottoffen.github.io/lib-dotnet-fluenthttpclient)
[![NuGet](https://img.shields.io/nuget/v/fluenthttpclient)](https://www.nuget.org/packages/fluenthttpclient/)
[![MIT](https://img.shields.io/github/license/scottoffen/lib-dotnet-fluenthttpclient?color=blue)](./LICENSE)
[![Contributor Covenant](https://img.shields.io/badge/Contributor%20Covenant-2.1-blue.svg)](.github/code_of_conduct.md)
[![FluentHttpClient](https://img.shields.io/badge/FluentHttpClient-strong%20named-ff8038.svg)](https://learn.microsoft.com/dotnet/standard/assembly/strong-named)
[![Multi-targeted](https://img.shields.io/badge/TFMs-multi--targeted-652f94)](#target-frameworks)

FluentHttpClient adds a chainable API on top of [`HttpClient`](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient). Configuring a request, sending it, and reading the response happen in one expression, instead of building an `HttpRequestMessage`, checking the status code, and deserializing by hand every time.

It works with an existing `HttpClient` rather than replacing it. Each request is built on its own without changing the client or its shared configuration, so existing setup, including `IHttpClientFactory` and typed clients, is unaffected.

## Features

- Fluent configuration of headers, query parameters, cookies, authentication, options, content, and content buffering, all in one readable chain.
- JSON and XML serialization and deserialization. On .NET 7 and later, `JsonTypeInfo<T>` overloads support trimming and Native AOT.
- Conditional configuration that applies immediately or defers until the request is built, so branching does not break the chain.
- Response handlers that attach success and failure callbacks inline, without interrupting the chain.
- Custom builders: derive from `HttpRequestBuilder`, add chainable methods, and override `SendAsync` to apply logic to every request.

> [!NOTE]
> FluentHttpClient has always included the ability to use custom HTTP verbs when sending requests. As of 5.1.0, we've added a dedicated `QueryAsync` method family, mirroring `GetAsync`, `PostAsync`, and the rest with the same four overloads, for the QUERY verb defined in [RFC 10008](https://datatracker.ietf.org/doc/html/rfc10008).

## Side-by-Side

The same request, written with raw `HttpClient` and with FluentHttpClient. Both deserialize the response into the same model:

```csharp
public class Post
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Body { get; set; }
}
```

### Raw HttpClient

```csharp
using System.Net.Http.Json;

var client = new HttpClient
{
    BaseAddress = new Uri("https://jsonplaceholder.typicode.com/")
};

var request = new HttpRequestMessage(HttpMethod.Get, "posts/1");
request.Headers.Add("X-Correlation-Id", correlationId);

var response = await client.SendAsync(request);

Post? post = null;
if (response.IsSuccessStatusCode)
{
    post = await response.Content.ReadFromJsonAsync<Post>();
    Console.WriteLine($"Success: {response.StatusCode}");
}
else
{
    Console.WriteLine($"Failed: {response.StatusCode}");
}
```

### FluentHttpClient

```csharp
using FluentHttpClient;

var client = new HttpClient
{
    BaseAddress = new Uri("https://jsonplaceholder.typicode.com/")
};

var post = await client
    .UsingRoute("posts/1")
    .WithHeader("X-Correlation-Id", correlationId)
    .GetAsync()
    .OnSuccess(r => Console.WriteLine($"Success: {r.StatusCode}"))
    .OnFailure(r => Console.WriteLine($"Failed: {r.StatusCode}"))
    .ReadJsonAsync<Post>();
```

The FluentHttpClient version expresses the same logic in fewer lines, and keeps configuration, sending, error handling, and deserialization together in one chain.

## Target Frameworks

FluentHttpClient multitargets .NET Standard 2.0 and 2.1, and .NET 6, 7, 8, 9, and 10. Through .NET Standard 2.0 it also runs on .NET Framework 4.6.1 and later. The assemblies are strong-named. The `JsonTypeInfo<T>` JSON overloads, which make serialization trim and Native AOT safe, exist on .NET 7 and later; see [Trimming and Native AOT](https://scottoffen.github.io/lib-dotnet-fluenthttpclient/advanced/native-aot). `HttpRequestOptions` and HTTP version policy members require .NET 5 or later.

### .NET Standard Consumers

.NET Standard 2.0 and 2.1 do not ship `System.Text.Json`, and FluentHttpClient does not bring it in transitively. Projects that target either one, or any other framework that does not include `System.Text.Json`, must add an explicit package reference: at least `4.6.0` for `netstandard2.0` or `6.0.10` for `netstandard2.1`. A higher version than the minimum is recommended. Apps on .NET 5 and later already include it and need no extra step.

## Documentation

Full documentation, including how to create custom builders, is at https://scottoffen.github.io/lib-dotnet-fluenthttpclient.

## Community and Support

- Engage in our [community discussions](https://github.com/scottoffen/lib-dotnet-fluenthttpclient/discussions) for Q&A, ideas, and show and tell!

- **Issues created to ask "how to" questions will be closed.**

## Contributing

We welcome contributions from the community! In order to ensure the best experience for everyone, before creating an issue or submitting a pull request, please see the [contributing guidelines](.github/contributing.md) and the [code of conduct](.github/code_of_conduct.md). Failure to adhere to these guidelines can result in significant delays in getting contributions included in the project.

## Versioning

We use [SemVer](http://semver.org/) for versioning. For the versions available, see the [tags on this repository](https://github.com/scottoffen/lib-dotnet-fluenthttpclient/releases).

## Test Coverage

Run the following command in the project root to generate and open a test coverage report:

```bash
pwsh ./test-coverage.ps1
```

> [!NOTE]
> This is a [Powershell](https://learn.microsoft.com/en-us/powershell/) script. Powershell must be installed to run this command.

## License

FluentHttpClient is licensed under the [MIT](./LICENSE) license.

## Using FluentHttpClient? We'd Love To Hear About It!

Few things are as satisfying as hearing that an open source project is being used and appreciated by others. Jump over to the discussion boards and [share the love](https://github.com/scottoffen/lib-dotnet-fluenthttpclient/discussions)!