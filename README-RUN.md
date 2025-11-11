# ForumMini Client - Assignment 6

## Configuration

- **API**: https://localhost:7005
- **Client**: https://localhost:5001 (or http://localhost:5000)
- **Login test credentials**: `test` / `test`
- **Login endpoint**: POST /auth/login
- **Login request body**: `{"UserName":"test","Password":"test"}`
- **Protected page**: /create-post (requires login)

## Running the Application

### Prerequisites
- .NET 8.0 SDK
- Web API (Assignment 4) must be running on https://localhost:7005

### Steps

1. **Start the Web API** (Assignment 4):
   ```bash
   cd <WebAPI-Project-Path>
   dotnet run
   ```
   Ensure it's running on https://localhost:7005

2. **Start the Blazor Client**:
   ```bash
   cd ForumMini.Client
   dotnet run
   ```

3. **Open the application**:
   - Navigate to https://localhost:5001 or http://localhost:5000
   - Click "Login" in the navigation
   - Enter credentials: `test` / `test`
   - After successful login, you should see "Hello, test" on the home page
   - Access to /create-post should now be granted

## Features

- **Authentication**: Simple authentication via POST /auth/login
- **Authorization**: Protected pages using [Authorize] attribute
- **Login/Logout**: Toggle links in navigation based on authentication state
- **User Display**: Shows logged-in user's name on the home page

## Project Structure

- `Auth/SimpleAuthProvider.cs` - Custom authentication state provider
- `Pages/Login.razor` - Login page
- `Pages/Index.razor` - Home page with user greeting
- `Pages/CreatePost.razor` - Protected page (requires login)
- `Shared/MainLayout.razor` - Main layout with login/logout navigation
- `Models/DTOs.cs` - Data transfer objects including LoginRequest and UserDto
- `Program.cs` - Application configuration and service registration

## Testing

1. **Test Login**:
   - Navigate to /login
   - Enter `test` / `test`
   - Should redirect to home page showing "Hello, test"

2. **Test Protected Page**:
   - Without login: Navigate to /create-post → Should show "You'll have to log in!"
   - With login: Navigate to /create-post → Should show the create post form

3. **Test Logout**:
   - Click "Logout" in navigation
   - Should redirect to home page
   - "Hello, test" should disappear
   - Access to /create-post should be denied

## Notes

- Authentication state is stored in memory (server-side Blazor)
- Page refresh will maintain authentication state during the session
- The API must return UserDto with `UserName` property (capital N)
- HttpClient is configured to use https://localhost:7005 as BaseAddress
