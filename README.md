# LuhnChecker

A lightweight .NET library for validating numeric identifiers using the [Luhn algorithm](https://en.wikipedia.org/wiki/Luhn_algorithm).

[![NuGet](https://img.shields.io/nuget/v/LuhnChecker.svg)](https://www.nuget.org/packages/LuhnChecker)

## Features

- Validates the Luhn checksum
- Ignores whitespace in input
- Rejects null, empty, whitespace-only, and non-numeric values
- Targets .NET 10

## Installation

```powershell
Install-Package LuhnChecker
```

Or with the .NET CLI:

```bash
dotnet add package LuhnChecker
```

## Usage

```csharp
using LuhnChecker;

bool valid = LuhnValidator.IsValid("79927398713");
```

```text
Examples:
  "79927398713"  -> true
  "79927398714"  -> false
  "7992 7398 713" -> true
```

A valid Luhn checksum does not mean that an identifier belongs to a real or active card account.

## Development

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
dotnet restore
dotnet build
```

## About the Luhn Algorithm

The Luhn algorithm is a checksum formula used to validate identification numbers, including payment card numbers. It helps detect common accidental input errors, such as mistyped digits.
