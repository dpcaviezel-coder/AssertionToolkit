# AssertionToolkit

A small, beginner-friendly C# assertion library designed to make tests more readable and expressive for QA engineers and developers.

## Features

- String assertions (`Contain`, `NotBeNullOrEmpty`, `BeEqualTo`)
- Number assertions (`BeGreaterThan`, `BeLessThan`, `BeBetween`, `BeEqualTo`)
- JSON assertions (`HaveProperty`, `PropertyEquals`)
- HTTP assertions (`HaveStatus`, `BeJson`, `BodyShouldContain`)
- Fluent `Should()` extensions for natural test syntax

## Example

```csharp
"hello world".Should().Contain("world");
5.Should().BeGreaterThan(3);

var json = "{\"id\":1,\"name\":\"Alice\"}";
json.ShouldJson().HaveProperty("name");
json.ShouldJson().PropertyEquals("name", "Alice");
