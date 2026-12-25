# User Management API

This project is a lightweight User Management API that allows for the creation, updating, retrieval, and deletion of user records. It uses an in-memory data structure to store user data efficiently.

## Project Structure

- **Controllers/UserController.cs**: Handles HTTP requests related to user operations.
- **Models/User.cs**: Defines the user data structure with properties such as `Id`, `Name`, `Email`, and `DateOfBirth`.
- **Program.cs**: The entry point of the application, setting up the web application and configuring services.
- **Services/UserService.cs**: Manages user data in memory, providing methods for user operations.

## Setup Instructions

1. Clone the repository to your local machine.
2. Navigate to the project directory.
3. Run the application using the command:
   ```
   dotnet run
   ```
4. The API will be available at `https://localhost:5000`.

## API Usage

### Create User

- **Endpoint**: `POST /api/users`
- **Request Body**: JSON object containing user details.

### Update User

- **Endpoint**: `PUT /api/users/{id}`
- **Request Body**: JSON object containing updated user details.

### Retrieve User

- **Endpoint**: `GET /api/users/{id}`
- **Response**: JSON object containing user details.

### Delete User

- **Endpoint**: `DELETE /api/users/{id}`

## Notes

- This API is designed for demonstration purposes and uses in-memory storage. For production use, consider implementing a persistent storage solution.
- Ensure that you have .NET SDK installed to run the application.