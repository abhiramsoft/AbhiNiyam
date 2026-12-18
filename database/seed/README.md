# Seed scripts

Plain SQL scripts that load real company plans into an ERP database. They are not part of the
application and never run automatically: run them yourself in SSMS or Azure Data Studio.

| Script | What it inserts |
|---|---|
| `2027-01_team_task_plan.sql` | **Deletes** the tasks loaded by any earlier task-plan script, then inserts 552 dated tasks, 4 Jan to 5 Jul 2027, around one goal: sell from month one. January is a sales sprint (testing the demo, marketing, finding and calling clients) aiming for at least one signed paying client by 29 January; later months start that client, win more and connect CareConnect to them. Upender (138), the QA manager (138), Summith (139: the demo, then CareConnect development) and Sricharan (137: testing and lead research). All four also get one growth task a week (learn our products, marketing, sales, advertising) inside the product it is about (CareConnect, VisionCare or Government AMS), with no separate marketing project. Interns get no Government AMS tasks unless the QA manager assigns them. Also adds the interns as employees and project members if they are missing. |

Before running: finish the setup wizard, add the QA manager under HR > Employees with
employment type *Founder*, and check the names at the top of the script. The script runs in one
transaction. It only deletes tasks that a task-plan script created (CreatedBy starts with
`sql:team-task-plan-2027`); tasks typed into the ERP stay, and timesheet hours logged against a
deleted task are kept. Running it again replaces the plan with a fresh copy.

A readable copy of the same plan (one sheet per person) is kept with the project files as
`Team_6_Month_Plan_2027.xlsx`.
