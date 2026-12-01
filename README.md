# Laboratorul 4 – Catalog de cărți

Aplicație ASP.NET Core Razor Pages cu Entity Framework Core Code First și SQL Server Express LocalDB.
Oferă operații de adăugare, afișare, modificare și ștergere pentru cărți, autori și edituri.
Lista de cărți poate fi filtrată după autor, iar formularele folosesc liste pentru alegerea autorului și a editurii.
Migrațiile creează schema și adaugă trei edituri și trei cărți demonstrative. Include o carte cu două categorii și o carte nouă cu o categorie.

În **Categories** poți administra categoriile. În formularele **Create** și **Edit** ale unei cărți poți bifa mai multe categorii. Acestea apar în lista de cărți și pe pagina **Details**.

## Laboratorul 4

- În **Books**, caută după titlu sau numele autorului. Apasă pe titlul coloanelor **Book Title** și **Author** pentru a schimba ordinea.
- În **Publishers** și **Categories**, folosește **Select** pentru a vedea cărțile asociate, cu titlurile și autorii lor.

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
