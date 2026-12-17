# Entities

A C# incremental source generator that generates ADO.NET helpers for your entity types.

## Usage

```csharp
using System.Data;
using Entities;

[Entity]
public sealed class Person
{
    [Parameter(DbType.String, 42)]
    public required string Name { get; init; }

    public required int Age { get; init; }
}
```

For each `[Entity]` type the generator emits extension methods:

- `AddParameters(IDbCommand)` adds a parameter per property.
- `Query(IDbCommand)` executes the command and materializes the entities.
- `Enumerate(IDataReader)` lazily reads entities from a reader.
- `Create(IDataRecord)` creates an entity from the current record.

## Requirements

The generated code uses C# 14 extension members, so the consuming project needs `<LangVersion>14</LangVersion>` or later.
