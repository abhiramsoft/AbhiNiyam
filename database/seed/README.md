# Seed scripts

Plain SQL scripts that load real company plans into an ERP database. They are not part of the
application and never run automatically: run them yourself in SSMS or Azure Data Studio.

| Script | What it inserts |
|---|---|
| `2027-01_team_task_plan.sql` | 485 dated tasks, 4 Jan to 5 Jul 2027: Upender (136) and the QA manager (118) in a new *Company operations* (OPS) project, Summith (116: CareConnect, then Government AMS) and Sricharan (115: VisionCare, then Government AMS). Also adds the two interns as employees and project members if they are missing. |

Before running: finish the setup wizard, add the QA manager under HR > Employees with
employment type *Founder*, and check the names at the top of the script. The script runs in one
transaction and skips tasks that already exist, so running it twice is safe.

The intern tasks come from `Intern_6_Month_Daily_Task_Plan_2027.xlsx`; the founder and QA tasks
from the six-month founder and QA manager plan (weekly rhythm, monthly focus and checkpoints).
