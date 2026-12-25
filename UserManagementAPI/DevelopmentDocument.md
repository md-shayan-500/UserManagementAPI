# User Management API Development Documentation

## Initial Work Done by Copilot

1. **Project Scaffolding**
   - Created a lightweight User Management API project structure.
   - Added the following directories and files:
     - `Controllers/UserController.cs`
     - `Models/User.cs`
     - `Services/UserService.cs`
     - `Program.cs`

2. **Boilerplate Code**
   - Added a `User` model in `Models/User.cs` with properties: `Id`, `Name`, `Email`, and `DateOfBirth`.
   - Implemented a `UserService` class in `Services/UserService.cs` to handle in-memory data storage and CRUD operations.
   - Created a `UserController` in `Controllers/UserController.cs` to define API endpoints for user management.
   - Updated `Program.cs` to configure the application and register `UserService` as a dependency.

---

## Issues Identified and Fixed after code review

1. **Missing Import in `UserController` and `Program.cs`**
   - **Issue:** The namespace directive was missing in both `UserController.cs` and `Program.cs`, causing compilation errors.
   - **Fix:** Added the following directive to both files:
     ```csharp
     using UserManagementAPI.Services;
     ```

2. **Method Name Mismatch**
   - **Issue:** Method names called in `UserController` did not match the method signatures defined in `UserService`.
   - **Fix:** Aligned the method names in `UserController` with the corresponding methods in `UserService`.

3. **Incorrect Parameters in `UpdateUser` Method**
   - **Issue:** In `UserController`, the `UpdateUser` call only passed the `User` object and omitted the `Id` parameter.
   - **Fix:** Updated the `UpdateUser` method call to pass both `id` and the `user` object.


---

## Data Validation and Error Handling

### Validation Rules
We have implemented data validation for the `POST` (CreateUser) and `PUT` (UpdateUser) methods in the `UserController`. The following validation rules are enforced:

1. **User Model Validation**:
   - **Name**:
     - Required.
     - Maximum length of 100 characters.
   - **Email**:
     - Required.
     - Must be in a valid email format.
   - **Date of Birth**:
     - Required.
     - Must be a valid date in the format `YYYY-MM-DD`.

2. **Controller-Level Validation**:
   - **POST (CreateUser)**:
     - Validates the incoming `User` object using `ModelState.IsValid`.
     - Returns `400 Bad Request` with validation errors if the data is invalid.
   - **PUT (UpdateUser)**:
     - Validates the incoming `User` object using `ModelState.IsValid`.
     - Ensures that the `id` in the URL matches the `id` in the request body.
     - Returns:
       - `400 Bad Request` if the IDs do not match or if the data is invalid.
       - `404 Not Found` if the user with the specified ID does not exist.

### Error Handling Scenarios
- **POST (CreateUser)**:
  - Missing required fields (e.g., Name, Email, Date of Birth).
  - Invalid email format.
- **PUT (UpdateUser)**:
  - Mismatched IDs in the URL and body.
  - Missing required fields.
  - Invalid email format.
  - Attempting to update a non-existent user.

## Global Exception Handling
### Implementation
To ensure the application handles unexpected crashes gracefully, a global exception handling middleware was implemented. This middleware catches all unhandled exceptions, logs them, and returns a standardized error response to the client.

### Middleware Details
### 1. **Authentication Middleware**
#### Purpose:
- Validates tokens from incoming requests.
- Allows access only to users with valid tokens.
- Returns a `401 Unauthorized` response for invalid or missing tokens.

#### Implementation Details:
- Checks for the presence of the `Authorization` header in the request.
- Validates the token against a predefined dummy token (`Bearer dummy-token`).
- If the token is invalid or missing:
  - Returns a `401 Unauthorized` response with an appropriate error message.
- If the token is valid, the request proceeds to the next middleware.

#### Example Responses:
- **Missing Authorization Header**:
  ```json
  {
    "statusCode": 401,
    "message": "Authorization header is missing."
  }
  ```
- **Invalid Token**:
  ```json
  {
    "statusCode": 401,
    "message": "Invalid token."
  }
  ```

---

### 2. **Request-Response Logging Middleware**
#### Purpose:
- Logs incoming requests and outgoing responses for auditing and debugging purposes.

#### Implementation Details:
- Logs the following details:
  - HTTP method (e.g., `GET`, `POST`).
  - Request path (e.g., `/api/User`).
  - Response status code (e.g., `200`, `404`, `500`).
- Uses `Debug.WriteLine` for logging (can be replaced with a logging framework like Serilog or NLog).

#### Example Logs:
- **Incoming Request**:
  ```
  Incoming Request: Method = GET, Path = /api/User/1
  ```
- **Outgoing Response**:
  ```
  Outgoing Response: Status Code = 200
  ```

---

### 3. **Global Exception Handling Middleware**
#### Purpose:
- Handles unhandled exceptions globally.
- Prevents the application from crashing due to unexpected errors.
- Returns a standardized error response to the client.

#### Implementation Details:
- Wraps the request pipeline in a `try-catch` block.
- Logs the exception details to the console (or a logging framework).
- Returns a JSON response with:
  - `StatusCode`: HTTP status code (`500` for internal server errors).
  - `Message`: A user-friendly error message.
  - `Details`: The exception message (optional, for debugging purposes).

#### Example Error Response:
```json
{
  "StatusCode": 500,
  "Message": "Internal server error.",
  "Details": "Object reference not set to an instance of an object."
}
```

---

### Middleware Execution Order
The middlewares are executed in the following order:
1. **Authentication Middleware**: Ensures only authenticated users can access the API.
2. **Request-Response Logging Middleware**: Logs details of the request and response.
3. **Global Exception Handling Middleware**: Catches and handles any unhandled exceptions.

---


### Expected Responses
- **400 Bad Request**:
  - Returned when validation fails.
  - Includes detailed error messages for each invalid field.
- **404 Not Found**:
  - Returned when attempting to update or delete a user that does not exist.
- **201 Created**:
  - Returned when a new user is successfully created.
- **204 No Content**:
  - Returned when a user is successfully updated or deleted.

### Testing
The validation and error handling were tested using the following scenarios:
1. Creating a user with valid and invalid data.
2. Updating a user with valid and invalid data.
3. Attempting to update or delete a non-existent user.

---

## Summary

The User Management API project is now scaffolded and functional with the necessary fixes and data validation applied. The API supports creating, updating, retrieving, and deleting user records using an in-memory data structure.