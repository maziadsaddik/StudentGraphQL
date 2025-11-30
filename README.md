# Student GraphQL API

A simple GraphQL API built with ASP.NET Core for managing student information.

## Getting Started

1. Clone the repository
2. Navigate to the project directory
3. Run the application:
   ```
   dotnet run
   ```

The application will start on `http://localhost:5289`.

## GraphQL Endpoints

- GraphQL API: `http://localhost:5289/graphql`
- GraphiQL Interface: `http://localhost:5289`

## Available Queries

### Get all students
```graphql
query {
  students {
    id
    firstName
    lastName
    email
    age
  }
}
```

### Get a student by ID
```graphql
query {
  student(id: 1) {
    id
    firstName
    lastName
    email
    age
  }
}
```

## Available Mutations

### Create a new student
```graphql
mutation {
  createStudent(student: {
    firstName: "John"
    lastName: "Doe"
    email: "john.doe@example.com"
    age: 25
  }) {
    id
    firstName
    lastName
    email
    age
  }
}
```

### Update a student
```graphql
mutation {
  updateStudent(id: 1, student: {
    firstName: "Jane"
    lastName: "Smith"
    email: "jane.smith@example.com"
    age: 23
  }) {
    id
    firstName
    lastName
    email
    age
  }
}
```

### Delete a student
```graphql
mutation {
  deleteStudent(id: 1)
}
```

## Project Structure

- `Models/` - Contains the Student model
- `Services/` - Contains the student service for data operations
- `GraphQL/` - Contains all GraphQL-related code
  - `Types/` - GraphQL types for Student entity
  - `Queries/` - GraphQL queries
  - `Mutations/` - GraphQL mutations
  - `Schemas/` - GraphQL schema definition

## Technologies Used

- ASP.NET Core
- GraphQL.NET
- GraphQL.Server.Transports.AspNetCore
- GraphQL.Server.Ui.GraphiQL