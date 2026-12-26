# Squidnet

Squidnet is the roster app of the Bloopy Junior Navy (BJN), a fictional navy for children.

It uses ASP.NET Core Razor Pages (.NET 11), EF Core 11 (code first), ASP.NET Core Identity and Bootstrap 5.
One SQL database contains the roster, the photos, the users and the Data Protection keys.

## Access

| User | Can do |
| --- | --- |
| Not logged in | Only see the login page |
| User | View personnel records and photos |
| Administrator | Also add, change and delete records and users |

There is no public registration. The app creates the first administrator from the settings
`SeedAdmin:Email` and `SeedAdmin:Password` when it starts, if there is no administrator.

## Run on your computer

You need the .NET 11 SDK and SQL Server LocalDB (or change `ConnectionStrings:DefaultConnection`).

```
cd src/Squidnet.Web
dotnet user-secrets set "SeedAdmin:Email" "you@example.com"
dotnet user-secrets set "SeedAdmin:Password" "<12 or more characters, with upper case, lower case, a number and a symbol>"
dotnet run --launch-profile https
```

In Development, the app creates the database and applies the migrations when it starts.

To change the database after you change a model:

```
dotnet tool restore
dotnet ef migrations add <Name> --project src/Squidnet.Web --output-dir Data/Migrations
```

## Deploy to Azure

The workflow `.github/workflows/build-deploy.yml` builds each pull request. On `main`, it also applies the
migrations and deploys the app. It does not deploy until you set the variable `AZURE_WEBAPP_NAME`.

### 1. Create the Azure resources

- An App Service (Linux, .NET 11) with a system-assigned managed identity and "HTTPS only" on.
- An Azure SQL server and database, with a Microsoft Entra administrator. Permit access from Azure services.
- A Microsoft Entra app registration for GitHub, with a federated credential for the environment `Production`
  of this repository. Give it the Contributor role on the resource group.

### 2. Give access to the database

Connect to the database as the Microsoft Entra administrator, then run:

```sql
-- The app
CREATE USER [<app-service-name>] FROM EXTERNAL PROVIDER;
ALTER ROLE db_datareader ADD MEMBER [<app-service-name>];
ALTER ROLE db_datawriter ADD MEMBER [<app-service-name>];

-- The GitHub workflow, which applies the migrations
CREATE USER [<github-app-registration-name>] FROM EXTERNAL PROVIDER;
ALTER ROLE db_datareader ADD MEMBER [<github-app-registration-name>];
ALTER ROLE db_datawriter ADD MEMBER [<github-app-registration-name>];
ALTER ROLE db_ddladmin ADD MEMBER [<github-app-registration-name>];
```

### 3. Set the App Service configuration

| Type | Name | Value |
| --- | --- | --- |
| Connection string (SQLAzure) | `DefaultConnection` | `Server=tcp:<server>.database.windows.net,1433;Database=<database>;Authentication=Active Directory Managed Identity;Encrypt=True` |
| App setting | `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | `true` (necessary on Linux, so that the app knows that the request uses HTTPS) |
| App setting | `SeedAdmin__Email` | Email address of the first administrator |
| App setting | `SeedAdmin__Password` | Temporary password. Delete this setting after the first login, then change the password. |
| App setting | `APPLICATIONINSIGHTS_CONNECTION_STRING` | Optional. Starts Application Insights. |

Set the App Service health check path to `/healthz`. The path `/healthz/ready` also examines the database,
but frequent calls prevent the automatic pause of a serverless database.

### 4. Set the GitHub repository variables

`AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`, `AZURE_RESOURCE_GROUP`, `AZURE_WEBAPP_NAME`,
`AZURE_SQL_SERVER` (the name only, without `.database.windows.net`) and `AZURE_SQL_DATABASE`.

## Photos

You can upload a photo or take one with the camera of the device. The camera needs HTTPS (or `localhost`).

The server decodes each uploaded photo and saves a new JPEG with a maximum edge of 1600 pixels. This refuses files
that are not photos, and it removes metadata such as the GPS location. The original file is not kept.
