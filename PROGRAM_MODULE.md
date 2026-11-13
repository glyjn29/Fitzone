# Program Module (Coaches, Programs, Plans, Enrollments)

Idinagdag para sa project: pwedeng sumali ang isang **member** sa isang **program** na may **coach** at may mga **plan**.

## Bagong tables (6)
| Table | Gamit |
|---|---|
| Coaches | Mga coach (pangalan, contact, specialty) |
| Programs | Mga program (haba sa linggo, presyo, max slots) |
| ProgramPlans | Weekly workout plan ng bawat program |
| ProgramSchedules | Klase: program + coach + araw + oras + slots |
| ProgramEnrollments | Pag-apply ng member (may invoice at status) |
| ProgramAttendance | Present / Absent kada session |

Walang ginalaw sa dating 10 tables maliban sa `Invoices.Kind`, na may bagong value na `'Program'`
(awtomatikong naia-update ng `Schema.EnsureCreated()` sa unang pagbukas ng app).

## Mga bagong file
- `Models/ProgramEntities.cs`
- `Services/ProgramService.cs`  (CoachService, ProgramService, EnrollmentService)
- Mga form (bawat isa ay may `.cs` at `.Designer.cs`, kaya nabubuksan at nae-edit sa Visual Studio Designer):
  `ProgramsForm` (page na may 4 tab), `EnrollForm`, `AttendanceForm`, `CoachEditForm`, `ProgramEditForm`,
  `ProgramWeeksForm`, `ProgramWeekEditForm`, `ScheduleEditForm`

## Mga binago
- `Data/Schema.cs` : bagong tables, Invoices.Kind migration, permission + sample data
- `Models/Perm.cs` : `ManagePrograms`, `EnrollPrograms`
- `Forms/Nav.cs` : bagong menu item na **Programs**
- `Gymora_full_query.sql` : dinagdagan ng Program module section

## Mga rule (nasa EnrollmentService.Enroll)
- Kailangang **Active** ang membership ng member bago sumali.
- Hindi puwedeng pumasok sa parehong program habang Active pa ang enrollment.
- May limit ang slots ng schedule at ng program.
- Kailangang hindi mag-expire ang membership bago matapos ang program.
- Gumagawa ng **Invoice (Kind = Program)** na mababayaran sa Payments page (puwede ang discount).
- Kapag na-cancel: na-void ang invoice kung wala pang bayad.
- Hindi puwedeng mag-overlap ang klase ng iisang coach sa parehong araw at oras.
- Otomatikong Completed ang enrollment kapag lumampas na ang end date.

## Sino ang makakagamit
- **Administrator**: lahat (Programs, Schedules, Coaches, Enrollments).
- **Staff**: Enrollments at Attendance (`EnrollPrograms`).
- **Cashier**: wala; ang bayad ng program ay sa Payments page gaya ng dati.
