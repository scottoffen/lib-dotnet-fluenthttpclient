---
sidebar_position: 9
title: XML Content
---

`WithXmlContent` serializes an object with `XmlSerializer` and sets a `StringContent` with UTF-8 encoding and the media type `application/xml`.

```csharp
await client
    .UsingRoute("posts")
    .WithXmlContent(new Post { Id = 17 })
    .PostAsync();
```

`T` must be a reference type that `XmlSerializer` can handle (public, with a parameterless constructor).

## Overloads

| Extra arguments | Effect |
|---|---|
| none | Default writer settings, `application/xml`. |
| `XmlWriterSettings settings` | Uses the supplied settings. The content encoding comes from `settings.Encoding`, falling back to UTF-8. |
| `string contentType` | Custom media type string. |
| `MediaTypeHeaderValue` | Custom media type object. |
| `XmlWriterSettings` plus a content type | Both. |

The default writer settings omit the XML declaration and check characters. To include a declaration, pass settings with `OmitXmlDeclaration = false`.

## Existing XML Text

To send XML that already exists as text, pass a string: `WithXmlContent(xml)`, optionally with an `Encoding` and content type, or a `MediaTypeHeaderValue`. The string overloads use UTF-8 unless an encoding is given.

```csharp
await client.UsingRoute("posts").WithXmlContent("<ping/>", "text/xml").PostAsync();
```

## Notes

`XmlSerializer` is not trim or Native AOT safe. The typed overloads are annotated accordingly.
