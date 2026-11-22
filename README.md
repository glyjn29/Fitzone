# FITZONE GYM — Basic Windows Desktop App

A simplified C# Windows Forms gym membership management system using SQLite.

## Included features
- Login
- Dashboard
- Member management (add, edit, search, view)
- Membership plans
- Membership registration and renewal
- Payment recording
- Service-based SQL Server LocalDB database (`Gymora.mdf`)

Advanced feature forms have been removed from this basic edition: staff management, freezing/reactivation, invoices, prorated billing, reports, settings, and backup screens.

## Requirements
- Windows
- Visual Studio 2022 or newer
- .NET desktop development workload
- SQL Server LocalDB (kasama sa Visual Studio "Data storage and processing" workload)
- Internet connection on first build to restore the NuGet packages

## Run
1. Extract the ZIP.
2. Open `FitZoneGym.csproj` in Visual Studio.
3. Restore NuGet packages.
4. Press F5.
5. The app creates `Gymora.mdf` in the project folder on first run (sa %LocalAppData%\FitZoneGym kung installed na ang app). Add it in Server Explorer: Add Connection > Microsoft SQL Server Database File.
6. Kung may lumang `%LocalAppData%\FitZoneGym\fitzone.db`, itatanong ng app kung ililipat ang data sa Gymora.mdf.

## Demo accounts
- Administrator: `admin` / `Admin@123`
- Staff: `staff1` / `Staff@123`
- Cashier: `cashier1` / `Cashier@123`

These are demo credentials; change them before using real data.


## Basic edition modules
This edition includes Dashboard, Members, Membership Plans, Registration & Renewal, Payments, Reports Generation (CSV export), and User Management (accounts, roles/permissions, activity log). Advanced modules such as freeze management, reactivation, prorated billing, invoices, settings, and backup screens are excluded from navigation and the project files.

## UI editing rules (para hindi nawawala ang controls)

Lahat ng screen (Members, Plans, Staff, Reports, ...) ay nag-inherit sa `ShellForm`.

1. **Header buttons** (Add Member / Add Plan / Add Staff, atbp.) ay dapat nasa `actionsFlow`
   (Dock Right, auto-size). Huwag lagyan ng Location / Anchor - flow layout ang bahala.
2. **Title** ay `titleLabel` (Dock Fill). Huwag i-set ang Size ng `titleLabel`, `headerPanel`, `contentPanel` sa derived forms.
3. **Bawat control** na ginawa sa designer ay dapat may parent (`Controls.Add`). Kapag wala, mawawala ito sa runtime at kapag nag-save ang designer.
4. Gamitin ang Dock / TableLayoutPanel / FlowLayoutPanel para sa layout, hindi absolute Location, para hindi mapuputol sa ibang DPI/laki ng window.
5. Ang `Visible` ng Add button ay kinokontrol din ng permission sa code (`Perm.RegisterMembers`, `Perm.ManagePlans`) - Administrator ay nakikita lahat.

## Added in this revision
- **Print Preview / Print (Reports page):** after "Generate Report", use *Print Preview* to see the report on a white sheet of paper (page navigation, zoom, portrait/landscape, page setup, Print). *Print* opens the Windows print dialog directly. Code: `Helpers/ReportPrinter.cs`, `Forms/ReportPreviewForm`.
- **Input validation on every form:** `Helpers/InputGuard.cs`. Typing a disallowed character (e.g. a letter in a phone number, a number in a name) is blocked and a warning balloon appears; pasted text is cleaned; fields show a red icon when empty/invalid; Save checks everything again and focuses the first bad field. Applied to Login, Members, Coaches, Plans, Programs, Program weeks, Schedules, Staff, Payments, Registration/Renewal, Enrollment, Attendance, Walk-in check-in and walk-in payment.
