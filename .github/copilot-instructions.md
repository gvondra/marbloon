# Copilot instructions for marbloon

## Repository status

marbloon is intended to be a logging and monitoring API built on OpenTelemetry. The repository is currently a minimal scaffold: implementation, tests, and CI configuration have not been added yet. The `src` directory contains the shared .NET MSBuild and central package-management configuration.

## Build, test, and lint

No build, test, or lint commands are defined in the current repository because no project files have been added yet. The repository uses central NuGet package management through `src/Directory.Packages.props`; shared build behavior belongs in `src/Directory.Build.props`.

## Architecture

The only documented product boundary is an API for logging and monitoring with OpenTelemetry as the observability foundation. There is not yet enough implementation to establish service boundaries, data flow, storage, transport, configuration, or instrumentation conventions.

## Project-specific conventions

- Treat `README.md` as the current source of product intent; keep it aligned with the implementation as the project develops.
- Preserve OpenTelemetry as the core observability integration when adding logging or monitoring functionality.
- Keep package versions in `src/Directory.Packages.props` and shared package/build behavior in `src/Directory.Build.props`.
- `SonarAnalyzer.CSharp` is included as a private analyzer dependency for projects under `src`.
- Add and document canonical build, test, lint, and single-test commands when introducing the corresponding tooling.
- Keep repository guidance grounded in checked-in configuration and documentation; do not infer conventions from empty directories.
