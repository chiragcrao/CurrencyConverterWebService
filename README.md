\# Currency Converter API



\## Overview



This is an ASP.NET Core Web API that converts currency amounts between supported currencies.



Supported currencies:



\- USD

\- INR

\- EUR



Exchange rates are loaded from a local `exchangeRates.json` file and can be overridden using environment variables.



\---



\## Prerequisites



\- .NET 8 SDK (or .NET 6+)



Verify installation:



```bash

dotnet --version

```



\---



\## Running the Application



Restore packages:



```bash

dotnet restore

```



Build the solution:



```bash

dotnet build

```



Run the API:



```bash

dotnet run

```



\---



\## Swagger



After starting the application, navigate to:



```

https://localhost:<port>/swagger

```



The port number is displayed in the application console output.



\---



\## API Endpoint



\### Convert Currency



\*\*GET\*\* `/convert`



\### Query Parameters



| Parameter | Description |

|------------|------------|

| sourceCurrency | Source currency code (USD, INR, EUR) |

| targetCurrency | Target currency code (USD, INR, EUR) |

| amount | Amount to convert |



\### Example Request



```http

GET /convert?sourceCurrency=USD\&targetCurrency=INR\&amount=100

```



\### Example Response



```json

{

&#x20; "exchangeRate": 74,

&#x20; "convertedAmount": 7400

}

```



\---



\## Exchange Rate Configuration



Exchange rates are stored in:



```

Config/exchangeRates.json

```



Example:



```json

{

&#x20; "ExchangeRates": {

&#x20;   "USD\_TO\_INR": 74.00,

&#x20;   "INR\_TO\_USD": 0.013,

&#x20;   "USD\_TO\_EUR": 0.85,

&#x20;   "EUR\_TO\_USD": 1.18,

&#x20;   "INR\_TO\_EUR": 0.011,

&#x20;   "EUR\_TO\_INR": 88.00

&#x20; }

}

```



\---



\## Environment Variable Overrides



Environment variables take precedence over values defined in `exchangeRates.json`.



\### Windows PowerShell



```powershell

$env:USD\_TO\_INR="81"

dotnet run

```



\### Linux/macOS



```bash

export USD\_TO\_INR=81

dotnet run

```



Example:



\- exchangeRates.json value = 74

\- Environment variable value = 81



The API will use:



```json

{

&#x20; "exchangeRate": 81,

&#x20; "convertedAmount": 8100

}

```



\---



\## Dynamic Configuration



The application is configured with:



```csharp

builder.Configuration.AddJsonFile(

&#x20;   "Config/exchangeRates.json",

&#x20;   optional: false,

&#x20;   reloadOnChange: true);

```



Changes made to `exchangeRates.json` are automatically detected without restarting the application.



\---



\## Unit Tests



Run all tests:



```bash

dotnet test

```



The test suite covers:



\- Successful conversions

\- Same currency conversion

\- Invalid amounts

\- Unsupported currencies

\- Environment variable overrides

\- Edge cases



\---



\## Design Decisions



\- ASP.NET Core Web API

\- Dependency Injection

\- Configuration-driven exchange rates

\- Environment variable overrides

\- Structured logging using ILogger

\- Unit testing with xUnit

\- Dynamic configuration using reloadable JSON configuration

