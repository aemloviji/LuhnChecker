# LuhnChecker

A lightweight .NET library for validating card numbers using the [Luhn algorithm](https://en.wikipedia.org/wiki/Luhn_algorithm).

[![NuGet](https://img.shields.io/nuget/v/LuhnChecker.svg)](https://www.nuget.org/packages/LuhnChecker)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

## Features

- Validates numeric card numbers
- Ignores spaces in input
- Rejects non-numeric or empty values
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

## Development

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
dotnet restore
dotnet build
dotnet test
```

## About the Luhn Algorithm

The Luhn algorithm is a checksum formula used to validate identification numbers, including payment card numbers. It detects common accidental errors such as mistyped digits.
