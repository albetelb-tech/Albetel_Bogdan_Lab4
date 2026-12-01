# Laboratorul 2 – Catalog de cărți

Aplicație ASP.NET Core Razor Pages cu Entity Framework Core Code First și SQL Server Express LocalDB.
Oferă operații de adăugare, afișare, modificare și ștergere pentru cărți, autori și edituri.
Lista de cărți poate fi filtrată după autor, iar formularele folosesc liste pentru alegerea autorului și a editurii.
Migrațiile creează schema și adaugă trei edituri și două cărți demonstrative.

## Rulare

Pe Windows, cu .NET SDK 10 și SQL Server Express LocalDB, execută din rădăcina repository-ului:

```powershell
dotnet restore
dotnet tool restore
dotnet ef database update --project Albetel_Bogdan_Lab2
dotnet run --project Albetel_Bogdan_Lab2
```

Deschide adresa HTTP afișată în terminal și alege **Books**, **Authors** sau **Publishers** din meniu.
Poți seta cheia `ConnectionStrings:Library` pentru a folosi o altă bază SQL Server.
Dacă rulezi mai multe versiuni ale proiectului, folosește un nume de bază distinct pentru fiecare sau migrează în ordine.
