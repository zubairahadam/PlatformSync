# PlatformSync

## Overview

PlatformSync is an ASP.NET Core Web API application that synchronizes Platform and Well data from an external API into a SQL Server database using Entity Framework Core (Code First).

## Technologies Used

* ASP.NET Core Web API
* Entity Framework Core (Code First)
* SQL Server
* JWT Authentication

## Features

* Authenticate and store JWT token
* Retrieve Platform and Well data from external API
* Synchronize Actual Platform/Well data
* Synchronize Dummy Platform/Well data
* Insert new records and update existing records
* Token validation and error handling

## Notes

* Entity Framework Code First approach was used to create and manage the database schema.
* The application handles missing or additional fields in the API response through DTO-based deserialization.

## Author

Siti Norzubairah Adam
