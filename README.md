# 🌍 GeoBatch API

A .NET 8 Web API for geographical identification of IP addresses.  
Supports both single IP lookups and batch processing of multiple IPs asynchronously.

---

## 🚀 Features
- **GET /api/geo/{ip}**
  - Looks up a single IP address.
  - Returns: IP, country code, country name, time zone, latitude, longitude.
- **POST /api/geo/batch**
  - Accepts a list of IP addresses.
  - Starts a background batch job that resolves them asynchronously.
  - Returns a `batchId` and a `statusUrl`.
- **GET /api/geo/batch/{batchId}**
  - Returns the progress of the batch (`20/100`, ETA, failures, etc.).

---

## 🛠️ Tech Stack
- C# / .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server Express 2022
- BackgroundService (for batch processing)
- HttpClient with retry policy (Polly)

---

## 📦 Setup

### 1. Database
Make sure **SQL Server Express 2022** is installed and running.

Create the database manually or let EF migrations handle it.  
If creating manually, run => CreateDB.sql
