---
sidebar_position: 4
title: Reading XML
---

XML readers extend `HttpResponseMessage` and `Task<HttpResponseMessage>`. Both return `null` when the body is empty or only white space.

## Typed Objects

```csharp
var post = await client.UsingRoute("posts/9").GetAsync().ReadXmlAsync<Post>();
```

`ReadXmlAsync<T>` uses `XmlSerializer`, and `T` must be a reference type. Overloads accept `XmlReaderSettings`, a `CancellationToken`, or both. The default reader settings check characters, ignore comments and white space, and prohibit DTD processing. Passing settings replaces these defaults, so set `DtdProcessing` explicitly when supplying them.

Malformed XML or a mismatch with `T` throws from the underlying parser or `XmlSerializer` (typically `InvalidOperationException`).

`XmlSerializer` generates and caches code for each type that it is used with, and this applies to `WithXmlContent<T>` as well. On .NET Framework and some older .NET Core versions, the generated assemblies cannot be unloaded, so a long-running application that reads many different XML types accumulates memory. For a small, fixed set of types this is not a concern. For many varied schemas, use `ReadXmlElementAsync`, or on .NET Framework pre-generate the serializers with [sgen.exe](https://learn.microsoft.com/en-us/dotnet/standard/serialization/xml-serializer-generator-tool-sgen-exe).

## XElement

```csharp
XElement? root = await client.UsingRoute("posts").GetAsync().ReadXmlElementAsync();
var title = root?.Element("title")?.Value;
```

`ReadXmlElementAsync` parses with `XElement.Parse`. Overloads accept `LoadOptions`, a token, or both. Invalid XML throws `XmlException`.

This method does not use the reader settings that `ReadXmlAsync<T>` applies. It does not prohibit DTD processing, so a `DOCTYPE` declaration in the response is processed and internal entities in it are expanded. For a response from a source that is not trusted, parse it with `ReadXmlAsync<T>`, or read the content as a string and load it with an `XmlReader` that has the settings that are required.

## Notes

`XmlSerializer` is not trim or Native AOT safe, so `ReadXmlAsync<T>` is annotated with `RequiresDynamicCode` and `RequiresUnreferencedCode`. `ReadXmlElementAsync` is not.
