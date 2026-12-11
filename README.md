# ChatRoom Legacy Code Exam

## Student Information
*   **Name:** [Твоето Име]
*   **Class:** [Твоят Клас / Група]

## Project Overview
This repository contains the completed solution for the "Working with Legacy Code" exam. The main goal was to upgrade the legacy .NET 6 application to the latest .NET 10 LTS, refactor the business logic by extracting it into a separate service layer, implement asynchronous database operations, and write automated unit tests to ensure functionality.

## Required SDK
*   **.NET 10.0 SDK** (LTS)
*   Visual Studio 2022 (or newer) or JetBrains Rider

## Setup and Run Instructions

### 1. Database Setup
The application uses SQL Server Express LocalDB by default. The connection string is configured in `ChatRoom.WebApp/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ChatRoomDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}