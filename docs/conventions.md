# Development Conventions

## Target framework

This C# project targets **.NET 10**.

## Project structure

Applications generally follow a traditional **hub-and-spoke** structure:

- The executable project is a spoke and references a central hub project.
- The hub project is typically named `Core`.
- `Core` contains the central application logic and references additional spoke projects.
- These additional spokes typically define interfaces and integrations for external resources such as web APIs and databases.

Dependencies should flow through the hub rather than allowing unrelated spokes to reference one another directly.

## Entry points

Projects must not use C# top-level statements. Applications should use an explicit entry-point type and method, such as a `Program` class with a `Main` method.

## Type declarations

C# code must never use `var` for local variable declarations. Use explicit type declarations because they make code easier to read and understand.
