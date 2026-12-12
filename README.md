# AuthServer

AuthServer is a .NET 10 solution that demonstrates JWT authentication across an authentication API and three small consumer APIs. It uses ASP.NET Core Identity for user accounts, EF Core with SQL Server for persistence, and Swagger UI for local API testing.

## Solution structure

| Project | Responsibility |
| --- | --- |
| AuthServer.API | User registration, token endpoints, and product endpoints |
| AuthServer.Core | Domain models, DTOs, and service and repository contracts |
| AuthServer.Data | EF Core database context, repositories, and migrations |
| AuthServer.Services | Authentication, token creation, and application services |
| SharedLibrary | Shared JWT validation, OpenAPI configuration, and API response types |
| MiniApp1.API, MiniApp2.API, MiniApp3.API | Sample APIs with their own JWT audience settings |

## Run locally

Install the .NET 10 SDK, SQL Server Express LocalDB, and the EF Core CLI tool (dotnet-ef 10.x). Run the following commands from the solution root in PowerShell.

1. Check your LocalDB instances with **sqllocaldb info**. If **LocalRedrockDB** is missing, create it with **sqllocaldb create LocalRedrockDB**. Start it with **sqllocaldb start LocalRedrockDB**. The default connection in **AuthServer.API/appsettings.json** targets the **JwtDb** database. To use a different instance, update **ConnectionStrings:SqlCon**.
2. Restore and build the solution.

   ~~~powershell
   dotnet restore AuthServer.slnx
   dotnet build AuthServer.slnx --no-restore
   ~~~

3. Apply the existing database migrations.

   ~~~powershell
   dotnet ef database update --project AuthServer.Data --startup-project AuthServer.API
   ~~~

4. Trust the ASP.NET Core development certificate and start AuthServer.API.

   ~~~powershell
   dotnet dev-certs https --trust
   dotnet run --project AuthServer.API --launch-profile https
   ~~~

To start a MiniApp, run the same command with its project name, for example **dotnet run --project MiniApp1.API --launch-profile https**. Run each API in a separate terminal, or select its **https** launch profile in Visual Studio.

## Swagger UI

Swagger UI and the OpenAPI document are available in the **Development** environment.

| API | Swagger UI |
| --- | --- |
| AuthServer.API | [localhost:7276/swagger](https://localhost:7276/swagger) |
| MiniApp1.API | [localhost:7129/swagger](https://localhost:7129/swagger) |
| MiniApp2.API | [localhost:7263/swagger](https://localhost:7263/swagger) |
| MiniApp3.API | [localhost:7221/swagger](https://localhost:7221/swagger) |

1. Register a user with **POST /api/User**, supplying a username, email, and password.
2. Sign in with **POST /api/Auth/CreateToken** using the same email and password.
3. Copy the **accessToken** value from the response. In Swagger UI, click **Authorize** and paste the JWT without quotes or a Bearer prefix.
4. Call **GET /api/User** to verify that the authenticated user can be retrieved. Requests to endpoints marked with **[Authorize]** include the Bearer token automatically.

To import the endpoint definitions into Postman, use the running API's **/openapi/v1.json** URL.

## Token configuration

The default access token lifetime is **30 minutes** and the default refresh token lifetime is **600 minutes**. These settings are defined in the AuthServer.API **TokenOption** section. Each MiniApp uses the first entry in its own **TokenOption:Audience** list for validation. The issuer and signing key must match AuthServer's settings, and AuthServer must include the MiniApp's audience in the token.

Keep real signing keys and client secrets in user secrets or environment variables when configuring the APIs.
