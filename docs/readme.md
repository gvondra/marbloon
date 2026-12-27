# Marbloon

Marbloon is an API for collecting logging and metrics data according to the [OpenTelemetry specification](https://opentelemetry.io/).

## Architecture

Marbloon exposes a [gRPC](https://grpc.io/) interface for receiving telemetry data. Collected logs and metrics are persisted in a [MongoDB](https://www.mongodb.com/docs/) database for storage and later analysis.

The gRPC service uses protocol buffer definitions from the [OpenTelemetry Protocol repository, v1.12.0](https://github.com/open-telemetry/opentelemetry-proto/tree/v1.12.0).

The core data flow is:

1. An instrumented application emits OpenTelemetry logs and metrics.
2. Marbloon receives the telemetry over gRPC.
3. Marbloon writes the collected data to MongoDB.

## Goals

- Provide a service-compatible endpoint for OpenTelemetry logging and metrics data.
- Use gRPC for efficient telemetry ingestion.
- Persist collected telemetry in MongoDB.

## Documentation

- [Development conventions](conventions.md)
- [Upcoming features](feature.md)
