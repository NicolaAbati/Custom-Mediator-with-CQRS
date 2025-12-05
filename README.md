# Custom Mediator demo with CQRS

This is a small .NET application demonstrating a custom mediator pattern implementation and CQRS. The app is designed to handle basic CRUD operations using commands and queries.
Each feature is implemented using a Command or Query object along with a corresponding Handler.
The custom mediator dynamically resolves the correct handler for a given request.
