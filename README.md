# Veloura — RapidAPI Booking Integration

Veloura is a modern travel dashboard and hotel discovery application built with ASP.NET Core MVC. The project consumes live data from RapidAPI without using a database or an admin panel.

## Features

### Travel dashboard

- Current weather for Paris
- USD/TRY and EUR/TRY exchange rates
- UK petrol and diesel prices
- Bitcoin, Ethereum, BNB and Solana market data
- International travel headlines
- Food of the day area with a graceful provider-unavailable state
- Hotel search form directly inside the hero section

### Hotel search

- Destination lookup using the first result returned by the Booking destination endpoint
- Search by destination, check-in, check-out and guest count
- A minimum of 20 properties requested from Booking
- Hotel name, cover photo, guest score, star rating and EUR price
- Client-side filtering by rating, maximum price and facilities
- Sorting by price, rating and distance
- Five properties per page with numbered pagination

### Hotel details

- Booking hotel detail endpoint integration
- Hotel name, address, description and facilities
- Check-in and check-out information
- Two or three hotel photos
- Guest and night summary
- Price per night and estimated total

## Project requirements

- No database
- No admin panel
- No authentication system
- All live travel data is fetched through RapidAPI
- Application content is in English
- Destinations focus on cities such as Paris, Rome and London

## Technology stack

- .NET 10
- ASP.NET Core MVC
- Razor Views
- Bootstrap 5
- Bootstrap Icons
- JavaScript
- Newtonsoft.Json
- RapidAPI

## RapidAPI services

The application is configured for the following services:

| Feature | RapidAPI service |
| --- | --- |
| Hotels | Booking COM by DataCrawler |
| Weather | WeatherAPI.com |
| Currency | Currency Conversion and Exchange Rates |
| Crypto | Coinranking |
| News | Real-Time News Data |
| Fuel | UK Daily Fuel Prices |
| Food | Recipes API |

API providers can change their quotas, response formats or availability. The UI displays a clear empty state when an optional dashboard provider is temporarily unavailable.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A RapidAPI account
- Free subscriptions for the APIs listed above

### 1. Clone the repository

```bash
git clone https://github.com/melisajs/Project6RapidApiNight.git
cd Project6RapidApiNight
```

### 2. Add the RapidAPI key securely

The API key must not be written into `appsettings.json`. Store it with .NET User Secrets:

```bash
dotnet user-secrets set "RapidApi:ApiKey" "YOUR_RAPIDAPI_KEY"
```

### 3. Restore and run

```bash
dotnet restore
dotnet run
```

Open the address displayed in the terminal. The Visual Studio development profile normally uses:

```text
http://localhost:5278
```

## Application flow

```text
Dashboard
   └── Hotel search form
         └── Search Destination API
               └── First destination result
                     └── Search Hotels API
                           └── 20 hotel results + pagination
                                 └── Hotel Detail API + Hotel Photos API
```

## Security

- The RapidAPI key is stored using .NET User Secrets.
- `bin`, `obj`, Visual Studio user files and local secret files are excluded through `.gitignore`.
- No API key is committed to this repository.

## Notes

- Free API quotas are limited. Booking searches and hotel photo calls consume quota.
- The food provider may occasionally return a gateway error; the dashboard continues working and shows an informative fallback.
- Fuel prices are presented as UK averages in GBP per litre.

## License

This project was created for educational purposes.
