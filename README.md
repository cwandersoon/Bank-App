# Bank App

School project: a bank system for cashiers and admins, made with ASP.NET Core Razor Pages (.NET 10) and the BankAppData database.

The project is **Database First**. The entities and DbContext are scaffolded from the existing BankAppData database, and the database schema is not changed. The only migration adds the Identity tables.

Requirements: [Specifications](docs/Specifications.pdf)

## Azure

https://bankapp-wa-dadtb2ceatc9bnhs.swedencentral-01.azurewebsites.net/

## Login

- Admin: robert.johansson@admin.se / Abc123#
- Cashier: robert.johansson@cashier.se / Abc123#


## Projects

- BankApp.Web – Razor Pages
- BankApp.Services – services
- BankApp.Data – DbContext, entities and DTOs
- BankApp.SuspiciousTransactions – console app that checks for suspicious transactions and writes a .txt report per country