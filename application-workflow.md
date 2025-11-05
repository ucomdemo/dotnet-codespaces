# Application Workflow Diagram

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────────┐
│                          USER BROWSER                            │
└───────────────────────────────┬─────────────────────────────────┘
                                │
                                │ HTTP Request
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│                    FRONTEND (Blazor Server)                      │
│                         Port: 5000/5001                          │
├─────────────────────────────────────────────────────────────────┤
│                                                                   │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  1. Static Files & Pages                                  │  │
│  │     • MainLayout.razor                                     │  │
│  │     • NavMenu.razor                                        │  │
│  │     • CSS (Bootstrap, Open Iconic)                         │  │
│  └──────────────────────────────────────────────────────────┘  │
│                          │                                        │
│                          │ User navigates to "/"                 │
│                          ▼                                        │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  2. FetchData.razor Component                             │  │
│  │     • @page "/"                                            │  │
│  │     • @inject WeatherForecastClient                        │  │
│  └──────────────────────────────────────────────────────────┘  │
│                          │                                        │
│                          │ OnInitializedAsync()                  │
│                          ▼                                        │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  3. WeatherForecastClient                                 │  │
│  │     • Injected HttpClient                                  │  │
│  │     • GetForecastAsync(DateTime)                           │  │
│  └──────────────────────────────────────────────────────────┘  │
│                          │                                        │
└──────────────────────────┼────────────────────────────────────────┘
                           │
                           │ HTTP GET /weatherforecast
                           │ (BaseAddress from WEATHER_URL config)
                           │
                           ▼
┌─────────────────────────────────────────────────────────────────┐
│                    BACKEND (Minimal API)                         │
│                         Port: 5002/5003                          │
├─────────────────────────────────────────────────────────────────┤
│                                                                   │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  4. API Endpoint                                           │  │
│  │     GET /weatherforecast                                   │  │
│  │                                                             │  │
│  │     • Generate random weather data                         │  │
│  │     • 5 days forecast                                      │  │
│  │     • Random temperature (-20°C to 55°C)                   │  │
│  │     • Random summary (Freezing, Cool, Hot, etc.)           │  │
│  └──────────────────────────────────────────────────────────┘  │
│                          │                                        │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  5. OpenAPI / Scalar Documentation                         │  │
│  │     • /openapi/v1.json                                     │  │
│  │     • /scalar/v1 (API Reference UI)                        │  │
│  └──────────────────────────────────────────────────────────┘  │
│                          │                                        │
└──────────────────────────┼────────────────────────────────────────┘
                           │
                           │ JSON Response
                           │ WeatherForecast[]
                           ▼
┌─────────────────────────────────────────────────────────────────┐
│                    FRONTEND (Continued)                          │
├─────────────────────────────────────────────────────────────────┤
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  6. FetchData.razor Rendering                             │  │
│  │     • Receive WeatherForecast[] data                       │  │
│  │     • Render HTML table with:                              │  │
│  │       - Date                                               │  │
│  │       - Temperature (Celsius)                              │  │
│  │       - Temperature (Fahrenheit)                           │  │
│  │       - Summary                                            │  │
│  └──────────────────────────────────────────────────────────┘  │
│                          │                                        │
└──────────────────────────┼────────────────────────────────────────┘
                           │
                           │ SignalR/Blazor Server Connection
                           │ Updates UI in real-time
                           ▼
┌─────────────────────────────────────────────────────────────────┐
│                          USER BROWSER                            │
│                    (Displays Weather Table)                      │
└─────────────────────────────────────────────────────────────────┘
```

## Detailed Workflow Steps

### 1. **Application Startup**

**Frontend (FrontEnd.csproj):**
- Configures Razor Pages and Server-Side Blazor
- Registers `WeatherForecastClient` with HttpClient
- Reads `WEATHER_URL` from configuration (environment variable or appsettings)
- Sets up static file serving, routing, and Blazor Hub

**Backend (BackEnd.csproj):**
- Configures OpenAPI/Swagger documentation
- Adds Scalar API reference UI
- Registers minimal API endpoint for weather forecast

### 2. **User Request Flow**

```
User Opens Browser
      ↓
Navigates to Frontend URL
      ↓
FrontEnd serves _Host.cshtml (Blazor Server entry point)
      ↓
Blazor initializes App.razor
      ↓
Routes to "/" → FetchData.razor
      ↓
Component lifecycle: OnInitializedAsync()
      ↓
Injects WeatherForecastClient
      ↓
Calls GetForecastAsync(DateTime.Now)
      ↓
HttpClient sends GET request to Backend
      ↓
Backend receives /weatherforecast request
      ↓
Generates random weather data (5 days)
      ↓
Returns JSON response: WeatherForecast[]
      ↓
Frontend deserializes JSON
      ↓
Component updates state: forecasts = data
      ↓
Blazor re-renders with table data
      ↓
SignalR pushes updates to browser
      ↓
User sees weather forecast table
```

### 3. **Data Model**

**WeatherForecast Record:**
```csharp
{
  Date: DateOnly,
  TemperatureC: int,
  Summary: string,
  TemperatureF: int (calculated property)
}
```

### 4. **Configuration**

**Frontend requires:**
- `WEATHER_URL` environment variable pointing to Backend URL
- Example: `http://localhost:5002` or `https://backend-url`

### 5. **Technology Stack**

- **Frontend:** ASP.NET Core Blazor Server (.NET 9.0)
- **Backend:** ASP.NET Core Minimal API (.NET 9.0)
- **Communication:** HTTP/REST with JSON serialization
- **Real-time Updates:** SignalR (via Blazor Server)
- **Styling:** Bootstrap + Open Iconic fonts

### 6. **Key Components**

| Component | Purpose |
|-----------|---------|
| `FetchData.razor` | Main UI component displaying weather table |
| `WeatherForecastClient` | HTTP client service for API calls |
| `BackEnd Program.cs` | Minimal API endpoint definition |
| `FrontEnd Program.cs` | Blazor Server configuration |
| `MainLayout.razor` | Application layout wrapper |
| `NavMenu.razor` | Navigation component |

