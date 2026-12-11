# DummyJSON API Automation

## Overview

This project contains nine API test scenarios for DummyJSON: Auth, Users, Products and Carts.

## Framework choices

- C# on .NET 10
- Reqnroll for Gherkin scenarios
- NUnit as the test runner
- Playwright .NET `APIRequestContext` for HTTP requests
- Resource services keep endpoint calls separate from step definitions
- JSON fixtures hold request and expected test data

## Prerequisites

- .NET 10 SDK
- Visual Studio Code
- C# Dev Kit extension for VS Code, if you want to use Test Explorer

## Run all scenarios from the terminal

```powershell
dotnet restore
dotnet build
dotnet test
```
## Run one scenario from the terminal

For example, run only the cart discount scenario:

```powershell
dotnet test --filter "FullyQualifiedName~AddFiveProductsAndValidateTheAggregateDiscountPercentage"
```

Replace the filter text with part of the generated test name for another scenario. To see generated test names, run:

```powershell
dotnet test --list-tests
```
## Run in VS Code Test Explorer

1. Install the Microsoft C# Dev Kit extension from the Extensions view (`Ctrl+Shift+X`).
2. Open the project folder in VS Code and build the project.
3. Open Test Explorer from the Testing icon. Refresh the tests if needed.
4. Run or debug a scenario from the test list.

## Test data and DummyJSON behavior

Expected user counts and product details are based on DummyJSON's public sample dataset as reviewed on 11 December 2026. These values are maintained test baselines, not API guarantees. If the API dataset changes, verify the affected endpoint responses and update the corresponding fixtures.

## AI use
AI tools assisted in reviewing parts of this project. I reviewed and adapted the suggestions and am responsible for the submitted implementation.

## Additional notes
- Have created separate Service classes for easy maintenance rather than written everything in step definition files
- Used fixtures for test data.
- The APITestContext.cs file for now capture different attributes based on responses from different API calls. This can be fine-tuned further, to handle the scenario specific responses. I mean we can create individual response classes and use them rather than holding all the objects in this single class.