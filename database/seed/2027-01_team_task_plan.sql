/* =====================================================================================
   AbhiNiyam ERP: team task plan, 4 Jan to 5 Jul 2027
   Inserts the planned tasks for the four people at Abhi Ram Software Solutions:
     * Upender (founder)            daily tasks from the six-month founder plan, project OPS
     * QA manager (second founder)  daily tasks from the six-month QA plan, project OPS
     * Summith (Intern 1)           116 daily tasks: CareConnect, then Government AMS from May
     * Sricharan (Intern 2)         115 daily tasks: VisionCare, then Government AMS from May
   Sources: Intern_6_Month_Daily_Task_Plan_2027.xlsx and "Six-month plan: Founder and QA Manager".

   HOW TO RUN
     1. Finish the ERP setup wizard first (company + Upender's login), and create the QA
        manager as an employee (Employment type: Founder) under HR > Employees.
     2. Check the four names below. Missing interns are created as employees (status Onboarding);
        give them logins later under Administration > Users.
     3. Run the whole script in SSMS / Azure Data Studio against the ERP database.
   The script only INSERTS. It runs in one transaction and is safe to re-run: a task that
   already exists for the same person, project, title and date is skipped.
   ===================================================================================== */
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET XACT_ABORT ON;

DECLARE @FounderFirstName nvarchar(100) = N'Upender';
DECLARE @QaFirstName      nvarchar(100) = NULL;        -- first name of the QA manager; NULL = the other founder on file
DECLARE @Intern1FirstName nvarchar(100) = N'Summith';  -- CareConnect, joins 4 Jan 2027
DECLARE @Intern2FirstName nvarchar(100) = N'Sricharan';-- VisionCare, joins 6 Jan 2027
DECLARE @By nvarchar(100) = N'sql:team-task-plan-2027';
DECLARE @Now datetime2 = SYSUTCDATETIME();

IF OBJECT_ID('tempdb..#Plan') IS NOT NULL DROP TABLE #Plan;
CREATE TABLE #Plan (
    Seq int IDENTITY(1,1) PRIMARY KEY, Person varchar(10) NOT NULL, ProjectCode nvarchar(20) NOT NULL,
    Title nvarchar(450) NOT NULL, Description nvarchar(max) NULL, AcceptanceCriteria nvarchar(450) NULL,
    TaskDate date NOT NULL, EstimatedHours decimal(18,4) NOT NULL, Priority int NOT NULL);

INSERT INTO #Plan (Person, ProjectCode, Title, Description, AcceptanceCriteria, TaskDate, EstimatedHours, Priority) VALUES
(N'INTERN1', N'CC', N'Day 1: Welcome, policies, agreement, documents', N'Onboarding items 1-4. Company introduction (vision, products: CareConnect, VisionCare, Government AMS; tagline ''Innovation, Trust, and Experience''). Walk through company policies (working hours, attendance, leave, confidentiality, acceptable use). Review and sign the internship agreement and NDA. Submit joining documents (ID proof, address proof, education certificates, bank details for stipend, photo).

Deliverable: Signed internship agreement and NDA on file; document checklist complete; intern profile created.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 1, week 1, month 1 · Onboarding · Onboarding', N'Signed internship agreement and NDA on file; document checklist complete; intern profile created.', '2027-01-04', 4.5, 2),
(N'INTERN1', N'CC', N'Day 2: Email, system, GitHub access and dev environment', N'Onboarding items 5-7. Activate company email. Get GitHub access to the CareConnect repository and AbhiNiyam (read). Install: Visual Studio 2022+ (or latest), .NET 10 SDK, SQL Server Developer Edition + SSMS, Git, VS Code, Postman. Create and run a ''Hello World'' ASP.NET Core MVC app connected to local SQL Server.

Deliverable: Screenshot of running MVC app; first commit pushed to a personal sandbox branch; access checklist signed off by mentor.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 2, week 1, month 1 · Onboarding · Onboarding', N'Screenshot of running MVC app; first commit pushed to a personal sandbox branch; access checklist signed off by mentor.', '2027-01-05', 4.5, 2),
(N'INTERN1', N'CC', N'Day 3: Skill profile assessment and mentor assignment', N'Onboarding item 11. Mentor assigned and introduced; agree daily stand-up time. Complete a self-assessment and a 2-hour practical: C# (classes, LINQ, async), SQL (joins, group by), HTML/CSS/JS basics, Git. Mentor records actual levels in the Skill Profile sheet. Do not assume skills: the pace of weeks 2-4 is adjusted to this result.

Deliverable: Skill Profile sheet filled (self rating + mentor rating per skill); learning plan adjustments noted.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 3, week 1, month 1 · Onboarding · Onboarding', N'Skill Profile sheet filled (self rating + mentor rating per skill); learning plan adjustments noted.', '2027-01-06', 4.5, 2),
(N'INTERN1', N'CC', N'Day 4: Product architecture introduction', N'Onboarding item 8. Mentor walks through CareConnect: purpose, users, modules, solution structure, database, deployment. Intern reads existing docs and README and draws the architecture as they understand it.

Deliverable: One-page architecture notes + diagram reviewed by mentor; list of open questions.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 4, week 1, month 1 · Onboarding · Onboarding', N'One-page architecture notes + diagram reviewed by mentor; list of open questions.', '2027-01-07', 4.5, 2),
(N'INTERN1', N'CC', N'Day 5: Coding standards, security guidelines, first task', N'Onboarding items 9, 10, 12. Coding standards (naming, folder structure, async, no business logic in controllers, PR size). Security guidelines: secrets never in code, OWASP basics, healthcare data: use synthetic data only, never real patient data. First small task assigned (e.g. README fix, add one unit test, small UI text fix).

Deliverable: First pull request raised and reviewed; onboarding checklist 12/12 complete.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 1; Sprint checkpoint: Onboarding checklist 12/12; skill profile recorded by mentor.

Plan: day 5, week 1, month 1 · Onboarding · Onboarding', N'First pull request raised and reviewed; onboarding checklist 12/12 complete.', '2027-01-08', 4.5, 3),
(N'INTERN1', N'CC', N'Git workflow and code review', N'Branching model (main/develop/feature), commit message convention, pull requests, resolving merge conflicts, responding to review comments. Practice in sandbox repo.

Deliverable: PR with at least one review round addressed; merge conflict resolved.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 6, week 2, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'PR with at least one review round addressed; merge conflict resolved.', '2027-01-11', 4.5, 2),
(N'INTERN1', N'CC', N'C# essentials refresher', N'Types, collections, LINQ, exceptions, async/await, records, nullable reference types. 10 short exercises with xUnit tests (depth based on Day 3 skill profile).

Deliverable: Exercises repo with passing tests.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 7, week 2, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Exercises repo with passing tests.', '2027-01-12', 4.5, 2),
(N'INTERN1', N'CC', N'OOP, SOLID and dependency injection', N'Interfaces, composition, SOLID with examples; .NET DI lifetimes (singleton/scoped/transient). Refactor an exercise to use DI.

Deliverable: Refactored exercise + short note explaining each SOLID principle with own example.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 2

Plan: day 8, week 2, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Refactored exercise + short note explaining each SOLID principle with own example.', '2027-01-13', 4.5, 3),
(N'INTERN1', N'CC', N'SQL Server fundamentals', N'Tables, primary/foreign keys, constraints, joins, group by, indexes, decimal vs float for money, UTC timestamps. Design a small schema (e.g. Tasks, Timesheets) and write 15 queries.

Deliverable: SQL script (schema + queries) committed; mentor review.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 9, week 3, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'SQL script (schema + queries) committed; mentor review.', '2027-01-18', 4.5, 2),
(N'INTERN1', N'CC', N'SQL Server: transactions, procedures, query plans', N'Transactions and isolation basics, stored procedures vs EF Core, reading an execution plan, adding the right index.

Deliverable: Before/after query plan screenshots showing index effect.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 10, week 3, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Before/after query plan screenshots showing index effect.', '2027-01-19', 4.5, 2),
(N'INTERN1', N'CC', N'ASP.NET Core MVC fundamentals', N'Controllers, Razor views, layouts, partial views, ViewModels, tag helpers, routing. Start a mini app: ''Task Tracker''.

Deliverable: Mini app with list/create/edit pages (in-memory).

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 11, week 3, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Mini app with list/create/edit pages (in-memory).', '2027-01-20', 4.5, 2),
(N'INTERN1', N'CC', N'EF Core code-first with SQL Server', N'DbContext, entities, relationships, migrations, async queries, soft delete with global query filters. Connect the Task Tracker to SQL Server.

Deliverable: Task Tracker persisting to SQL Server via migrations.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 12, week 3, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Task Tracker persisting to SQL Server via migrations.', '2027-01-21', 4.5, 2),
(N'INTERN1', N'CC', N'Validation and UI: Bootstrap 5, jQuery, DataTables', N'FluentValidation, client + server validation, Bootstrap 5 forms, jQuery AJAX calls, DataTables grid with search and paging.

Deliverable: Task Tracker with validated forms and a searchable DataTables grid.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 3

Plan: day 13, week 3, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Task Tracker with validated forms and a searchable DataTables grid.', '2027-01-22', 4.5, 3),
(N'INTERN1', N'CC', N'Testing, logging and error handling', N'xUnit + Moq unit tests for services, Serilog structured logging, centralized exception middleware, user-friendly error page.

Deliverable: At least 10 unit tests; logs written to file/console.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 14, week 4, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'At least 10 unit tests; logs written to file/console.', '2027-01-25', 4.5, 2),
(N'INTERN1', N'CC', N'ASP.NET Core Web API and mini-project demo', N'REST endpoints with DTOs, status codes, Swagger/OpenAPI. Demo the complete Task Tracker to mentor.

Deliverable: Task Tracker API documented in Swagger; demo done; fundamentals checkpoint score recorded.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Fundamentals checkpoint: mini-app demo + code review (rubric).

Plan: day 15, week 4, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Task Tracker API documented in Swagger; demo done; fundamentals checkpoint score recorded.', '2027-01-27', 4.5, 3),
(N'INTERN1', N'CC', N'Buffer / catch-up day', N'Finish carried-over tasks, address review comments, or pick a backlog item agreed with mentor.

Deliverable: Carry-over list cleared or updated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 16, week 4, month 1 · Buffer · Buffer', N'Carry-over list cleared or updated.', '2027-01-28', 4.5, 2),
(N'INTERN1', N'CC', N'Interoperability overview and glossary', N'Why hospitals need integration engines; HL7 v2 vs FHIR vs CDA; message types ADT, ORM, ORU, SIU; segments MSH, EVN, PID, PV1, OBR, OBX. Build a glossary.

Deliverable: Glossary of 40+ terms in the project wiki.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 4

Plan: day 17, week 4, month 1 · CareConnect · Healthcare integration domain', N'Glossary of 40+ terms in the project wiki.', '2027-01-29', 4.5, 3),
(N'INTERN1', N'CC', N'HL7 v2 message structure deep dive', N'Delimiters (| ^ ~ \ &), segments, fields, components, repetitions, escape sequences, MSH-9 message type, MSH-10 control ID. Hand-parse 5 synthetic messages.

Deliverable: Annotated breakdown of 5 messages.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 18, week 5, month 1 · CareConnect · Healthcare integration domain', N'Annotated breakdown of 5 messages.', '2027-02-01', 4.5, 2),
(N'INTERN1', N'CC', N'FHIR R4 basics', N'Resources (Patient, Encounter, Observation, DiagnosticReport), RESTful interactions, JSON and XML representations, bundles. Explore a public FHIR test server with Postman using synthetic data.

Deliverable: Postman collection with 10 FHIR requests.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Monthly evaluation (month 1): self-assessment + mentor review using the rubric; update learning plan (1.5 h)

Evaluation: Monthly evaluation, month 1

Plan: day 19, week 5, month 1 · CareConnect · Healthcare integration domain', N'Postman collection with 10 FHIR requests.', '2027-02-02', 4.5, 3),
(N'INTERN1', N'CC', N'Transport: MLLP, SFTP, REST, ACK/NACK', N'MLLP framing (0x0B ... 0x1C 0x0D), ACK codes AA/AE/AR, SFTP file drops, REST APIs, when each is used.

Deliverable: One-page comparison note with sequence diagrams.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 20, week 5, month 2 · CareConnect · Healthcare integration domain', N'One-page comparison note with sequence diagrams.', '2027-02-03', 4.5, 2),
(N'INTERN1', N'CC', N'CareConnect codebase and backlog study', N'Read CareConnect solution, data model and open backlog items; pair with mentor on one backlog item.

Deliverable: Codebase walkthrough notes; domain quiz taken.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Domain quiz (target 70%+); mentor Q&A on HL7 v2 vs FHIR.

Plan: day 21, week 5, month 2 · CareConnect · Healthcare integration domain', N'Codebase walkthrough notes; domain quiz taken.', '2027-02-04', 4.5, 3),
(N'INTERN1', N'CC', N'Parser design with tests first', N'Design Message/Segment/Field/Component classes. Write failing unit tests from the 5 annotated sample messages.

Deliverable: Design note + red test suite.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 5

Plan: day 22, week 5, month 2 · CareConnect · HL7 v2 parser', N'Design note + red test suite.', '2027-02-05', 4.5, 3),
(N'INTERN1', N'CC', N'Delimiter detection and segment splitting', N'Read encoding characters from MSH-1/MSH-2; split segments on CR; handle LF/CRLF variants.

Deliverable: Tests for delimiters pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 23, week 6, month 2 · CareConnect · HL7 v2 parser', N'Tests for delimiters pass.', '2027-02-08', 4.5, 2),
(N'INTERN1', N'CC', N'Fields, components and repetitions', N'Parse fields, components (^), sub-components (&), repetitions (~); 1-based HL7 field indexing.

Deliverable: Field/component tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 24, week 6, month 2 · CareConnect · HL7 v2 parser', N'Field/component tests pass.', '2027-02-09', 4.5, 2),
(N'INTERN1', N'CC', N'Escape sequences and typed accessors', N'Handle \F\ \S\ \T\ \R\ \E\; typed accessors for MSH, PID, PV1 (e.g. PatientId, Name, DOB).

Deliverable: Accessor tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 25, week 6, month 2 · CareConnect · HL7 v2 parser', N'Accessor tests pass.', '2027-02-10', 4.5, 2),
(N'INTERN1', N'CC', N'Message validation rules', N'Required segments per message type, required fields, max lengths, date format checks; return a list of validation errors (not exceptions).

Deliverable: Validation result model + tests for valid/invalid messages.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 26, week 6, month 2 · CareConnect · HL7 v2 parser', N'Validation result model + tests for valid/invalid messages.', '2027-02-11', 4.5, 2),
(N'INTERN1', N'CC', N'Persist messages to SQL Server', N'Tables: Messages (raw, type, control ID, status, received UTC), MessageErrors. EF Core entities + migration + indexes on ControlId and ReceivedUtc.

Deliverable: Migration applied; repository tests.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 6

Plan: day 27, week 6, month 2 · CareConnect · HL7 v2 parser', N'Migration applied; repository tests.', '2027-02-12', 4.5, 3),
(N'INTERN1', N'CC', N'Message list screen', N'MVC page with DataTables server-side paging, filters (type, status, date).

Deliverable: Working list page with filters.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 28, week 7, month 2 · CareConnect · HL7 v2 parser', N'Working list page with filters.', '2027-02-15', 4.5, 2),
(N'INTERN1', N'CC', N'Message detail and upload screens', N'Detail view showing segment/field tree; paste/upload HL7 message and show validation result.

Deliverable: Upload + detail screens working end to end.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 29, week 7, month 2 · CareConnect · HL7 v2 parser', N'Upload + detail screens working end to end.', '2027-02-16', 4.5, 2),
(N'INTERN1', N'CC', N'Edge cases and test hardening', N'Empty fields, trailing delimiters, Z-segments, very large messages. Add 20 more synthetic test messages.

Deliverable: Test suite expanded; coverage noted.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Parser passes all sample-message tests; code review: structure and test quality.

Plan: day 30, week 7, month 2 · CareConnect · HL7 v2 parser', N'Test suite expanded; coverage noted.', '2027-02-17', 4.5, 3),
(N'INTERN1', N'CC', N'ACK message generation', N'Build AA/AE/AR ACK with MSA segment referencing MSH-10; tests.

Deliverable: ACK builder with tests.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 31, week 7, month 2 · CareConnect · ACK generation and FHIR mapping', N'ACK builder with tests.', '2027-02-18', 4.5, 2),
(N'INTERN1', N'CC', N'FHIR SDK and Patient mapping', N'Add the Firely .NET SDK (Hl7.Fhir.R4); map PID to FHIR Patient (identifiers, name, gender, birthDate, address, telecom).

Deliverable: Patient mapping tests pass; JSON output validated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 7

Plan: day 32, week 7, month 2 · CareConnect · ACK generation and FHIR mapping', N'Patient mapping tests pass; JSON output validated.', '2027-02-19', 4.5, 3),
(N'INTERN1', N'CC', N'Encounter mapping', N'Map PV1 (patient class, location, attending doctor, admit time) to Encounter.

Deliverable: Encounter mapping tests.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 33, week 8, month 2 · CareConnect · ACK generation and FHIR mapping', N'Encounter mapping tests.', '2027-02-22', 4.5, 2),
(N'INTERN1', N'CC', N'Observation mapping from ORU', N'Map OBR/OBX to DiagnosticReport and Observation (value types NM, ST, CE, units, reference range).

Deliverable: Observation mapping tests.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 34, week 8, month 2 · CareConnect · ACK generation and FHIR mapping', N'Observation mapping tests.', '2027-02-23', 4.5, 2),
(N'INTERN1', N'CC', N'Configurable mapping model', N'Tables for mapping profiles and rules (source path, target path, transform type, default value). Seed rules for Patient.

Deliverable: Migration + seeded mapping profile.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 35, week 8, month 2 · CareConnect · ACK generation and FHIR mapping', N'Migration + seeded mapping profile.', '2027-02-24', 4.5, 2),
(N'INTERN1', N'CC', N'Mapping engine', N'Engine that applies DB-driven rules; transforms: date format, code lookup, concatenation, default. Unit tests.

Deliverable: Engine produces same output as hand-coded Patient mapping.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 36, week 8, month 2 · CareConnect · ACK generation and FHIR mapping', N'Engine produces same output as hand-coded Patient mapping.', '2027-02-25', 4.5, 2),
(N'INTERN1', N'CC', N'JSON/XML output and conversion', N'Serialize FHIR resources as JSON and XML; XML/JSON conversion utility; schema validation.

Deliverable: Both formats validated for sample messages.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 8

Plan: day 37, week 8, month 2 · CareConnect · ACK generation and FHIR mapping', N'Both formats validated for sample messages.', '2027-02-26', 4.5, 3),
(N'INTERN1', N'CC', N'Mapping admin UI', N'CRUD screens for mapping profiles/rules with validation and a ''test mapping'' preview.

Deliverable: Admin can edit a rule and preview the result.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 38, week 9, month 2 · CareConnect · ACK generation and FHIR mapping', N'Admin can edit a rule and preview the result.', '2027-03-01', 4.5, 2),
(N'INTERN1', N'CC', N'Mapping regression test pack', N'Run 20 synthetic messages through mappings; compare against expected JSON fixtures.

Deliverable: Regression pack in CI-ready test project.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Monthly evaluation (month 2): self-assessment + mentor review using the rubric; update learning plan (1.5 h)

Evaluation: Monthly evaluation, month 2; Sprint checkpoint: Mapping accuracy on 20 synthetic messages; code review of mapping engine design.

Plan: day 39, week 9, month 2 · CareConnect · ACK generation and FHIR mapping', N'Regression pack in CI-ready test project.', '2027-03-02', 4.5, 3),
(N'INTERN1', N'CC', N'Buffer / catch-up day', N'Finish carried-over tasks, address review comments, or pick a backlog item agreed with mentor.

Deliverable: Carry-over list cleared or updated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 40, week 9, month 3 · Buffer · Buffer', N'Carry-over list cleared or updated.', '2027-03-03', 4.5, 2),
(N'INTERN1', N'CC', N'Channel model', N'Channel entity: name, source type (REST/MLLP/SFTP/File), port/path, destination, mapping profile, enabled flag. CRUD screens.

Deliverable: Channels can be created and edited.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 41, week 9, month 3 · CareConnect · Channels, REST and MLLP', N'Channels can be created and edited.', '2027-03-04', 4.5, 2),
(N'INTERN1', N'CC', N'REST inbound endpoint', N'POST /api/channels/{id}/messages accepting HL7 text or FHIR JSON; API-key auth; returns ACK or OperationOutcome.

Deliverable: Endpoint working in Swagger/Postman.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 9

Plan: day 42, week 9, month 3 · CareConnect · Channels, REST and MLLP', N'Endpoint working in Swagger/Postman.', '2027-03-05', 4.5, 3),
(N'INTERN1', N'CC', N'API integration tests', N'WebApplicationFactory integration tests for happy path, invalid message, bad API key.

Deliverable: Integration tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 43, week 10, month 3 · CareConnect · Channels, REST and MLLP', N'Integration tests pass.', '2027-03-08', 4.5, 2),
(N'INTERN1', N'CC', N'MLLP framing encoder/decoder', N'Encode/decode MLLP frames, handle partial reads and multiple frames in one buffer; unit tests.

Deliverable: Framing tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 44, week 10, month 3 · CareConnect · Channels, REST and MLLP', N'Framing tests pass.', '2027-03-09', 4.5, 2),
(N'INTERN1', N'CC', N'MLLP listener as hosted service', N'BackgroundService with TcpListener per enabled MLLP channel; parse, store, reply with ACK; graceful shutdown.

Deliverable: Listener receives and ACKs a message.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 10

Plan: day 45, week 10, month 3 · CareConnect · Channels, REST and MLLP', N'Listener receives and ACKs a message.', '2027-03-12', 4.5, 3),
(N'INTERN1', N'CC', N'MLLP test client tool', N'Small console app to send sample files over MLLP and print the ACK.

Deliverable: Test client in repo with usage notes.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 46, week 11, month 3 · CareConnect · Channels, REST and MLLP', N'Test client in repo with usage notes.', '2027-03-15', 4.5, 2),
(N'INTERN1', N'CC', N'Routing rules', N'Route by message type, trigger event or sending facility to one or more destinations; rule evaluation tests.

Deliverable: Routing tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 47, week 11, month 3 · CareConnect · Channels, REST and MLLP', N'Routing tests pass.', '2027-03-16', 4.5, 2),
(N'INTERN1', N'CC', N'Destination connectors', N'Destinations: write file to folder, HTTP POST to endpoint (FHIR JSON). Status tracking per destination.

Deliverable: Message delivered to both destination types.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 48, week 11, month 3 · CareConnect · Channels, REST and MLLP', N'Message delivered to both destination types.', '2027-03-17', 4.5, 2),
(N'INTERN1', N'CC', N'Channel dashboard', N'Per-channel received/processed/error counts for today and last 7 days (Chart.js).

Deliverable: Dashboard showing live counts.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: End-to-end demo: send via MLLP test client, receive ACK, see message routed; integration tests pass.

Plan: day 49, week 11, month 3 · CareConnect · Channels, REST and MLLP', N'Dashboard showing live counts.', '2027-03-18', 4.5, 3),
(N'INTERN1', N'CC', N'SFTP ingestion', N'Poll a local test SFTP server (Docker) with SSH.NET; download, process, move to archive/error folders. Credentials from configuration, never code.

Deliverable: Files picked up and processed end to end.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 11

Plan: day 50, week 11, month 3 · CareConnect · SFTP, error handling and reliability', N'Files picked up and processed end to end.', '2027-03-19', 4.5, 3),
(N'INTERN1', N'CC', N'Error queue', N'Error categories (parse, validation, mapping, delivery); error table; error list screen.

Deliverable: Errors visible with category and detail.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 51, week 12, month 3 · CareConnect · SFTP, error handling and reliability', N'Errors visible with category and detail.', '2027-03-22', 4.5, 2),
(N'INTERN1', N'CC', N'Retry with backoff', N'Polly retry with exponential backoff for deliveries; max attempts configurable per channel.

Deliverable: Simulated outage recovered by retries.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 52, week 12, month 3 · CareConnect · SFTP, error handling and reliability', N'Simulated outage recovered by retries.', '2027-03-24', 4.5, 2),
(N'INTERN1', N'CC', N'Dead-letter and manual reprocess', N'Move to dead-letter after max retries; UI to edit (with audit) and reprocess.

Deliverable: Reprocess works and is audited.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 12

Plan: day 53, week 12, month 3 · CareConnect · SFTP, error handling and reliability', N'Reprocess works and is audited.', '2027-03-25', 4.5, 3),
(N'INTERN1', N'CC', N'Audit logging', N'Audit table for config changes and reprocess actions: user, action, before/after, UTC time.

Deliverable: Audit entries created for each change.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 54, week 13, month 3 · CareConnect · SFTP, error handling and reliability', N'Audit entries created for each change.', '2027-03-29', 4.5, 2),
(N'INTERN1', N'CC', N'Duplicate detection', N'Detect duplicates by channel + MSH-10 control ID within a configurable window.

Deliverable: Duplicate test passes.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 55, week 13, month 3 · CareConnect · SFTP, error handling and reliability', N'Duplicate test passes.', '2027-03-30', 4.5, 2),
(N'INTERN1', N'CC', N'Structured logging and correlation IDs', N'Serilog enrichers, correlation ID from receipt to delivery; log search tips.

Deliverable: One message traceable across logs.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 56, week 13, month 3 · CareConnect · SFTP, error handling and reliability', N'One message traceable across logs.', '2027-03-31', 4.5, 2),
(N'INTERN1', N'CC', N'Load test', N'Send 1,000 messages via MLLP test client; measure throughput and errors; find one bottleneck.

Deliverable: Load test report with numbers.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 57, week 13, month 3 · CareConnect · SFTP, error handling and reliability', N'Load test report with numbers.', '2027-04-01', 4.5, 2),
(N'INTERN1', N'CC', N'Performance fix', N'Fix the bottleneck found (batching, indexes, async I/O) and re-measure.

Deliverable: Before/after comparison.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Monthly evaluation (month 3): self-assessment + mentor review using the rubric; update learning plan (1.5 h)

Evaluation: Monthly evaluation, month 3; Sprint checkpoint: Failure-injection test: messages survive destination outage and are retried; load test result recorded.

Plan: day 58, week 13, month 3 · CareConnect · SFTP, error handling and reliability', N'Before/after comparison.', '2027-04-02', 4.5, 3),
(N'INTERN1', N'CC', N'Buffer / catch-up day', N'Finish carried-over tasks, address review comments, or pick a backlog item agreed with mentor.

Deliverable: Carry-over list cleared or updated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 59, week 14, month 4 · Buffer · Buffer', N'Carry-over list cleared or updated.', '2027-04-06', 4.5, 2),
(N'INTERN1', N'CC', N'Tenant model', N'Tenant entity; TenantId on channels, messages, mappings; migration.

Deliverable: Migration applied.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 60, week 14, month 4 · CareConnect · Multi-tenancy, security and monitoring', N'Migration applied.', '2027-04-08', 4.5, 2),
(N'INTERN1', N'CC', N'Tenant resolution and isolation', N'Resolve tenant from API key/user; EF Core global query filters; tests proving tenant A cannot read tenant B data.

Deliverable: Isolation tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 14

Plan: day 61, week 14, month 4 · CareConnect · Multi-tenancy, security and monitoring', N'Isolation tests pass.', '2027-04-09', 4.5, 3),
(N'INTERN1', N'CC', N'Roles and permissions', N'ASP.NET Core Identity roles: Admin, Operator, Viewer; server-side policy checks on every action.

Deliverable: Unauthorized actions return 403 in tests.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 62, week 15, month 4 · CareConnect · Multi-tenancy, security and monitoring', N'Unauthorized actions return 403 in tests.', '2027-04-12', 4.5, 2),
(N'INTERN1', N'CC', N'Monitoring dashboard', N'Chart.js: volume per hour, error rate, average processing time; filters by tenant/channel/date.

Deliverable: Dashboard working with synthetic load.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 63, week 15, month 4 · CareConnect · Multi-tenancy, security and monitoring', N'Dashboard working with synthetic load.', '2027-04-13', 4.5, 2),
(N'INTERN1', N'CC', N'Alerts', N'Error-rate threshold alerts via email service stub (interface, no real sending in dev).

Deliverable: Alert raised in test scenario.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 15

Plan: day 64, week 15, month 4 · CareConnect · Multi-tenancy, security and monitoring', N'Alert raised in test scenario.', '2027-04-16', 4.5, 3),
(N'INTERN1', N'CC', N'Message search', N'Search by patient ID, control ID, message type, status, date range; supporting indexes.

Deliverable: Search returns in under 1 second on 10k rows.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 65, week 16, month 4 · CareConnect · Multi-tenancy, security and monitoring', N'Search returns in under 1 second on 10k rows.', '2027-04-19', 4.5, 2),
(N'INTERN1', N'CC', N'Retention and purge job', N'Configurable retention per tenant; background purge job with audit entry.

Deliverable: Purge job tested.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 66, week 16, month 4 · CareConnect · Multi-tenancy, security and monitoring', N'Purge job tested.', '2027-04-20', 4.5, 2),
(N'INTERN1', N'CC', N'Security review', N'OWASP checklist: input validation, CSRF, XSS, file upload checks, secrets via user-secrets/Key Vault config, HTTPS.

Deliverable: Checklist completed; issues fixed or logged.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 67, week 16, month 4 · CareConnect · Multi-tenancy, security and monitoring', N'Checklist completed; issues fixed or logged.', '2027-04-21', 4.5, 2),
(N'INTERN1', N'CC', N'Security fixes', N'Fix issues found in the review; add tests for each.

Deliverable: All high issues closed.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Tenant isolation tests pass; security checklist reviewed with mentor.

Plan: day 68, week 16, month 4 · CareConnect · Multi-tenancy, security and monitoring', N'All high issues closed.', '2027-04-22', 4.5, 3),
(N'INTERN1', N'CC', N'Test coverage and end-to-end scenarios', N'Raise unit test coverage on core CareConnect services to the agreed target; run 10 end-to-end scenarios.

Deliverable: Coverage report + executed scenario sheet.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 16

Plan: day 69, week 16, month 4 · CareConnect · CareConnect wrap-up and handover', N'Coverage report + executed scenario sheet.', '2027-04-23', 4.5, 3),
(N'INTERN1', N'CC', N'Bug fixing and regression', N'Fix highest-priority bugs from QA/mentor list; full regression run.

Deliverable: Regression green; bugs closed.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 70, week 17, month 4 · CareConnect · CareConnect wrap-up and handover', N'Regression green; bugs closed.', '2027-04-26', 4.5, 2),
(N'INTERN1', N'CC', N'CI with GitHub Actions', N'Build and test on every pull request; deployment notes for Azure App Service + Azure SQL (no secrets).

Deliverable: CI running; deployment notes reviewed.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 71, week 17, month 4 · CareConnect · CareConnect wrap-up and handover', N'CI running; deployment notes reviewed.', '2027-04-27', 4.5, 2),
(N'INTERN1', N'CC', N'User guide and technical documentation', N'User guide with screenshots; architecture, data model and flows.

Deliverable: Docs merged in repo.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 72, week 17, month 4 · CareConnect · CareConnect wrap-up and handover', N'Docs merged in repo.', '2027-04-28', 4.5, 2),
(N'INTERN1', N'CC', N'CareConnect demo and handover', N'Demo the internship''s product work to founders using synthetic data; handover note of open items.

Deliverable: Demo done; handover note.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: CareConnect demo to founders; product-phase evaluation (counts toward month-4 review).

Plan: day 73, week 17, month 4 · CareConnect · CareConnect wrap-up and handover', N'Demo done; handover note.', '2027-04-29', 4.5, 3),
(N'INTERN1', N'CC', N'Buffer / catch-up day', N'Finish carried-over tasks, address review comments, or pick a backlog item agreed with mentor.

Deliverable: Carry-over list cleared or updated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Monthly evaluation (month 4): self-assessment + mentor review using the rubric; update learning plan (1.5 h)

Evaluation: Monthly evaluation, month 4

Plan: day 74, week 17, month 4 · Buffer · Buffer', N'Carry-over list cleared or updated.', '2027-04-30', 4.5, 3),
(N'INTERN1', N'AMS', N'AMS overview and stakeholders', N'Government departments, nodal agency, media vendors (print, outdoor hoardings, digital, TV/radio), field staff, finance. Read AMS requirements and backlog.

Deliverable: Stakeholder map.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 75, week 18, month 5 · Government AMS · Government AMS domain', N'Stakeholder map.', '2027-05-03', 4.5, 2),
(N'INTERN1', N'AMS', N'Advertisement lifecycle', N'Request, budget check, approval levels, release order, publication/display, verification, invoice and payment.

Deliverable: Lifecycle process diagram reviewed by mentor.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 76, week 18, month 5 · Government AMS · Government AMS domain', N'Lifecycle process diagram reviewed by mentor.', '2027-05-04', 4.5, 2),
(N'INTERN1', N'AMS', N'GIS basics', N'Latitude/longitude, WGS84, distances, SQL Server geography type, Leaflet + OpenStreetMap map display.

Deliverable: Small map page plotting 10 sample points.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 77, week 18, month 5 · Government AMS · Government AMS domain', N'Small map page plotting 10 sample points.', '2027-05-05', 4.5, 2),
(N'INTERN1', N'AMS', N'Field verification concepts', N'Geo-tagged photos, EXIF GPS data, geofencing, timestamps, tamper risks.

Deliverable: Verification rules note.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 78, week 18, month 5 · Government AMS · Government AMS domain', N'Verification rules note.', '2027-05-06', 4.5, 2),
(N'INTERN1', N'AMS', N'AMS codebase study', N'Read AMS solution, data model and open items; pair with mentor on one item.

Deliverable: Codebase notes; domain quiz taken.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 18; Sprint checkpoint: Mentor Q&A on the AMS lifecycle; domain quiz.

Plan: day 79, week 18, month 5 · Government AMS · Government AMS domain', N'Codebase notes; domain quiz taken.', '2027-05-07', 4.5, 3),
(N'INTERN1', N'AMS', N'Department and media masters', N'CRUD for departments, media types, media vendors with rate cards (configurable, not hardcoded).

Deliverable: Masters maintainable.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 80, week 19, month 5 · Government AMS · AMS masters and request workflow', N'Masters maintainable.', '2027-05-10', 4.5, 2),
(N'INTERN1', N'AMS', N'Advertisement request form', N'Request with department, campaign, media type, dates, budget, creative attachment (validated upload).

Deliverable: Requests created.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 81, week 19, month 5 · Government AMS · AMS masters and request workflow', N'Requests created.', '2027-05-11', 4.5, 2),
(N'INTERN1', N'AMS', N'Workflow state model', N'States: Draft, Submitted, Under Review, Approved, Rejected, Release Order Issued, Published, Verified, Closed; allowed transitions enforced server-side.

Deliverable: Transition tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 82, week 19, month 5 · Government AMS · AMS masters and request workflow', N'Transition tests pass.', '2027-05-12', 4.5, 2),
(N'INTERN1', N'AMS', N'Budget check', N'Check request against department budget; warn/block per configuration.

Deliverable: Budget tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 83, week 19, month 5 · Government AMS · AMS masters and request workflow', N'Budget tests pass.', '2027-05-13', 4.5, 2),
(N'INTERN1', N'AMS', N'Request list and search', N'DataTables list with filters by department, status, media, date.

Deliverable: List working.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 19

Plan: day 84, week 19, month 5 · Government AMS · AMS masters and request workflow', N'List working.', '2027-05-14', 4.5, 3),
(N'INTERN1', N'AMS', N'Request detail and history', N'Detail page with status history and comments.

Deliverable: History shown.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 85, week 20, month 5 · Government AMS · AMS masters and request workflow', N'History shown.', '2027-05-18', 4.5, 2),
(N'INTERN1', N'AMS', N'Unit tests', N'Tests for transitions, budget rules, validators.

Deliverable: Tests green.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 86, week 20, month 5 · Government AMS · AMS masters and request workflow', N'Tests green.', '2027-05-19', 4.5, 2),
(N'INTERN1', N'AMS', N'Request API', N'REST endpoints for requests with DTOs; Swagger.

Deliverable: API documented.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 87, week 20, month 5 · Government AMS · AMS masters and request workflow', N'API documented.', '2027-05-20', 4.5, 2),
(N'INTERN1', N'AMS', N'Sprint review fixes', N'Fix review comments; demo.

Deliverable: Demo done.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 20; Sprint checkpoint: Request-to-submit demo; code review of workflow state handling.

Plan: day 88, week 20, month 5 · Government AMS · AMS masters and request workflow', N'Demo done.', '2027-05-21', 4.5, 3),
(N'INTERN1', N'AMS', N'Buffer / catch-up day', N'Finish carried-over tasks, address review comments, or pick a backlog item agreed with mentor.

Deliverable: Carry-over list cleared or updated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 89, week 21, month 5 · Buffer · Buffer', N'Carry-over list cleared or updated.', '2027-05-24', 4.5, 2),
(N'INTERN1', N'AMS', N'Approval chain configuration', N'Configurable approval levels per department/amount range.

Deliverable: Chains configurable.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 90, week 21, month 5 · Government AMS · AMS approvals and release orders', N'Chains configurable.', '2027-05-25', 4.5, 2),
(N'INTERN1', N'AMS', N'Approver inbox', N'Pending approvals list; approve/reject/return with comments; server-side permission checks.

Deliverable: Inbox working.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 91, week 21, month 5 · Government AMS · AMS approvals and release orders', N'Inbox working.', '2027-05-26', 4.5, 2),
(N'INTERN1', N'AMS', N'Escalation', N'Background service escalates approvals pending beyond configured days.

Deliverable: Escalation tested.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 92, week 21, month 5 · Government AMS · AMS approvals and release orders', N'Escalation tested.', '2027-05-27', 4.5, 2),
(N'INTERN1', N'AMS', N'Release order generation', N'Generate release order number and PDF from approved request.

Deliverable: PDF generated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 21

Plan: day 93, week 21, month 5 · Government AMS · AMS approvals and release orders', N'PDF generated.', '2027-05-28', 4.5, 3),
(N'INTERN1', N'AMS', N'Notifications', N'In-app + email stub notifications on each workflow step.

Deliverable: Notifications raised.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 94, week 22, month 5 · Government AMS · AMS approvals and release orders', N'Notifications raised.', '2027-05-31', 4.5, 2),
(N'INTERN1', N'AMS', N'Audit trail', N'Audit of every approval action with before/after state.

Deliverable: Audit entries visible.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Monthly evaluation (month 5): self-assessment + mentor review using the rubric; update learning plan (1.5 h)

Evaluation: Monthly evaluation, month 5

Plan: day 95, week 22, month 5 · Government AMS · AMS approvals and release orders', N'Audit entries visible.', '2027-06-01', 4.5, 3),
(N'INTERN1', N'AMS', N'Approval tests', N'Tests for chain resolution, escalation, permissions.

Deliverable: Tests green.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 96, week 22, month 6 · Government AMS · AMS approvals and release orders', N'Tests green.', '2027-06-03', 4.5, 2),
(N'INTERN1', N'AMS', N'Bug fixing', N'Fix issues found.

Deliverable: Bugs closed.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 22

Plan: day 97, week 22, month 6 · Government AMS · AMS approvals and release orders', N'Bugs closed.', '2027-06-04', 4.5, 3),
(N'INTERN1', N'AMS', N'Sprint review fixes', N'Fix review comments; demo.

Deliverable: Demo done.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Approval chain demo with 3 levels; permission tests pass.

Plan: day 98, week 23, month 6 · Government AMS · AMS approvals and release orders', N'Demo done.', '2027-06-07', 4.5, 3),
(N'INTERN1', N'AMS', N'Buffer / catch-up day', N'Finish carried-over tasks, address review comments, or pick a backlog item agreed with mentor.

Deliverable: Carry-over list cleared or updated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 99, week 23, month 6 · Buffer · Buffer', N'Carry-over list cleared or updated.', '2027-06-08', 4.5, 2),
(N'INTERN1', N'AMS', N'Site master with location', N'Hoarding/site master: size, type, owner, lat/long stored as SQL Server geography.

Deliverable: Sites saved with location.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 100, week 23, month 6 · Government AMS · AMS GIS and site management', N'Sites saved with location.', '2027-06-09', 4.5, 2),
(N'INTERN1', N'AMS', N'Map view', N'Leaflet map showing sites with status colours and popups.

Deliverable: Map working.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 101, week 23, month 6 · Government AMS · AMS GIS and site management', N'Map working.', '2027-06-10', 4.5, 2),
(N'INTERN1', N'AMS', N'Pick location on map', N'Set/edit a site location by clicking the map.

Deliverable: Location editing works.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 23

Plan: day 102, week 23, month 6 · Government AMS · AMS GIS and site management', N'Location editing works.', '2027-06-11', 4.5, 3),
(N'INTERN1', N'AMS', N'Spatial search', N'Find sites within X km of a point or inside a district boundary; spatial index.

Deliverable: Search returns correct sites.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 103, week 24, month 6 · Government AMS · AMS GIS and site management', N'Search returns correct sites.', '2027-06-14', 4.5, 2),
(N'INTERN1', N'AMS', N'Booking sites to campaigns', N'Assign sites to approved requests with date ranges; prevent double booking.

Deliverable: Conflict tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 104, week 24, month 6 · Government AMS · AMS GIS and site management', N'Conflict tests pass.', '2027-06-15', 4.5, 2),
(N'INTERN1', N'AMS', N'Site utilisation report', N'Occupancy by site/district/period.

Deliverable: Report with export.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 105, week 24, month 6 · Government AMS · AMS GIS and site management', N'Report with export.', '2027-06-17', 4.5, 2),
(N'INTERN1', N'AMS', N'GIS tests', N'Tests for distance and booking rules.

Deliverable: Tests green.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 24

Plan: day 106, week 24, month 6 · Government AMS · AMS GIS and site management', N'Tests green.', '2027-06-18', 4.5, 3),
(N'INTERN1', N'AMS', N'Bug fixing', N'Fix issues found.

Deliverable: Bugs closed.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 107, week 25, month 6 · Government AMS · AMS GIS and site management', N'Bugs closed.', '2027-06-21', 4.5, 2),
(N'INTERN1', N'AMS', N'Sprint review fixes', N'Fix review comments; demo.

Deliverable: Demo done.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Map demo; spatial query performance check.

Plan: day 108, week 25, month 6 · Government AMS · AMS GIS and site management', N'Demo done.', '2027-06-22', 4.5, 3),
(N'INTERN1', N'AMS', N'Buffer / catch-up day', N'Finish carried-over tasks, address review comments, or pick a backlog item agreed with mentor.

Deliverable: Carry-over list cleared or updated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 109, week 25, month 6 · Buffer · Buffer', N'Carry-over list cleared or updated.', '2027-06-23', 4.5, 2),
(N'INTERN1', N'AMS', N'AMS test coverage and scenarios', N'Raise coverage on AMS work; run end-to-end scenarios.

Deliverable: Coverage + scenario sheet.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 110, week 25, month 6 · Final · Final release, demo and evaluation', N'Coverage + scenario sheet.', '2027-06-24', 4.5, 2),
(N'INTERN1', N'AMS', N'AMS bug fixing', N'Fix highest-priority AMS bugs; regression run.

Deliverable: Regression green.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 25

Plan: day 111, week 25, month 6 · Final · Final release, demo and evaluation', N'Regression green.', '2027-06-25', 4.5, 3),
(N'INTERN1', N'AMS', N'AMS documentation', N'User guide and technical notes for the AMS features built.

Deliverable: Docs merged.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 112, week 26, month 6 · Final · Final release, demo and evaluation', N'Docs merged.', '2027-06-28', 4.5, 2),
(N'INTERN1', N'AMS', N'Final presentation preparation', N'Slides/demo covering all six months: what was built, metrics, learnings.

Deliverable: Presentation ready.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 113, week 26, month 6 · Final · Final release, demo and evaluation', N'Presentation ready.', '2027-06-29', 4.5, 2),
(N'INTERN1', N'AMS', N'Final presentation to founders', N'Present and demo; Q&A.

Deliverable: Presentation done.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 114, week 26, month 6 · Final · Final release, demo and evaluation', N'Presentation done.', '2027-06-30', 4.5, 2),
(N'INTERN1', N'AMS', N'Knowledge transfer and handover', N'Hand over open items, credentials returned, access review.

Deliverable: Handover note; access checklist.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 115, week 26, month 6 · Final · Final release, demo and evaluation', N'Handover note; access checklist.', '2027-07-01', 4.5, 2),
(N'INTERN1', N'AMS', N'Final evaluation and conversion assessment', N'Self-assessment + mentor final evaluation; full-time conversion assessment; completion certificate issued via ERP.

Deliverable: Final evaluation recorded; certificate.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Monthly evaluation (month 6): self-assessment + mentor review using the rubric; update learning plan (1.5 h)

Evaluation: Monthly evaluation, month 6; Sprint checkpoint: Final presentation to founders; final evaluation; full-time conversion assessment.

Plan: day 116, week 26, month 6 · Final · Final release, demo and evaluation', N'Final evaluation recorded; certificate.', '2027-07-02', 4.5, 3),
(N'INTERN2', N'VC', N'Day 1: Welcome, policies, agreement, documents', N'Onboarding items 1-4. Company introduction (vision, products: CareConnect, VisionCare, Government AMS; tagline ''Innovation, Trust, and Experience''). Walk through company policies (working hours, attendance, leave, confidentiality, acceptable use). Review and sign the internship agreement and NDA. Submit joining documents (ID proof, address proof, education certificates, bank details for stipend, photo).

Deliverable: Signed internship agreement and NDA on file; document checklist complete; intern profile created.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 1, week 1, month 1 · Onboarding · Onboarding', N'Signed internship agreement and NDA on file; document checklist complete; intern profile created.', '2027-01-06', 4.5, 2),
(N'INTERN2', N'VC', N'Day 2: Email, system, GitHub access and dev environment', N'Onboarding items 5-7. Activate company email. Get GitHub access to the VisionCare repository and AbhiNiyam (read). Install: Visual Studio 2022+ (or latest), .NET 10 SDK, SQL Server Developer Edition + SSMS, Git, VS Code, Postman. Create and run a ''Hello World'' ASP.NET Core MVC app connected to local SQL Server.

Deliverable: Screenshot of running MVC app; first commit pushed to a personal sandbox branch; access checklist signed off by mentor.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 2, week 1, month 1 · Onboarding · Onboarding', N'Screenshot of running MVC app; first commit pushed to a personal sandbox branch; access checklist signed off by mentor.', '2027-01-07', 4.5, 2),
(N'INTERN2', N'VC', N'Day 3: Skill profile assessment and mentor assignment', N'Onboarding item 11. Mentor assigned and introduced; agree daily stand-up time. Complete a self-assessment and a 2-hour practical: C# (classes, LINQ, async), SQL (joins, group by), HTML/CSS/JS basics, Git. Mentor records actual levels in the Skill Profile sheet. Do not assume skills: the pace of weeks 2-4 is adjusted to this result.

Deliverable: Skill Profile sheet filled (self rating + mentor rating per skill); learning plan adjustments noted.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 1

Plan: day 3, week 1, month 1 · Onboarding · Onboarding', N'Skill Profile sheet filled (self rating + mentor rating per skill); learning plan adjustments noted.', '2027-01-08', 4.5, 3),
(N'INTERN2', N'VC', N'Day 4: Product architecture introduction', N'Onboarding item 8. Mentor walks through VisionCare: purpose, users, modules, solution structure, database, deployment. Intern reads existing docs and README and draws the architecture as they understand it.

Deliverable: One-page architecture notes + diagram reviewed by mentor; list of open questions.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 4, week 2, month 1 · Onboarding · Onboarding', N'One-page architecture notes + diagram reviewed by mentor; list of open questions.', '2027-01-11', 4.5, 2),
(N'INTERN2', N'VC', N'Day 5: Coding standards, security guidelines, first task', N'Onboarding items 9, 10, 12. Coding standards (naming, folder structure, async, no business logic in controllers, PR size). Security guidelines: secrets never in code, OWASP basics, healthcare data: use synthetic data only, never real patient data. First small task assigned (e.g. README fix, add one unit test, small UI text fix).

Deliverable: First pull request raised and reviewed; onboarding checklist 12/12 complete.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Onboarding checklist 12/12; skill profile recorded by mentor.

Plan: day 5, week 2, month 1 · Onboarding · Onboarding', N'First pull request raised and reviewed; onboarding checklist 12/12 complete.', '2027-01-12', 4.5, 3),
(N'INTERN2', N'VC', N'Git workflow and code review', N'Branching model (main/develop/feature), commit message convention, pull requests, resolving merge conflicts, responding to review comments. Practice in sandbox repo.

Deliverable: PR with at least one review round addressed; merge conflict resolved.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 2

Plan: day 6, week 2, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'PR with at least one review round addressed; merge conflict resolved.', '2027-01-13', 4.5, 3),
(N'INTERN2', N'VC', N'C# essentials refresher', N'Types, collections, LINQ, exceptions, async/await, records, nullable reference types. 10 short exercises with xUnit tests (depth based on Day 3 skill profile).

Deliverable: Exercises repo with passing tests.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 7, week 3, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Exercises repo with passing tests.', '2027-01-18', 4.5, 2),
(N'INTERN2', N'VC', N'OOP, SOLID and dependency injection', N'Interfaces, composition, SOLID with examples; .NET DI lifetimes (singleton/scoped/transient). Refactor an exercise to use DI.

Deliverable: Refactored exercise + short note explaining each SOLID principle with own example.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 8, week 3, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Refactored exercise + short note explaining each SOLID principle with own example.', '2027-01-19', 4.5, 2),
(N'INTERN2', N'VC', N'SQL Server fundamentals', N'Tables, primary/foreign keys, constraints, joins, group by, indexes, decimal vs float for money, UTC timestamps. Design a small schema (e.g. Tasks, Timesheets) and write 15 queries.

Deliverable: SQL script (schema + queries) committed; mentor review.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 9, week 3, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'SQL script (schema + queries) committed; mentor review.', '2027-01-20', 4.5, 2),
(N'INTERN2', N'VC', N'SQL Server: transactions, procedures, query plans', N'Transactions and isolation basics, stored procedures vs EF Core, reading an execution plan, adding the right index.

Deliverable: Before/after query plan screenshots showing index effect.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 10, week 3, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Before/after query plan screenshots showing index effect.', '2027-01-21', 4.5, 2),
(N'INTERN2', N'VC', N'ASP.NET Core MVC fundamentals', N'Controllers, Razor views, layouts, partial views, ViewModels, tag helpers, routing. Start a mini app: ''Task Tracker''.

Deliverable: Mini app with list/create/edit pages (in-memory).

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 3

Plan: day 11, week 3, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Mini app with list/create/edit pages (in-memory).', '2027-01-22', 4.5, 3),
(N'INTERN2', N'VC', N'EF Core code-first with SQL Server', N'DbContext, entities, relationships, migrations, async queries, soft delete with global query filters. Connect the Task Tracker to SQL Server.

Deliverable: Task Tracker persisting to SQL Server via migrations.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 12, week 4, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Task Tracker persisting to SQL Server via migrations.', '2027-01-25', 4.5, 2),
(N'INTERN2', N'VC', N'Validation and UI: Bootstrap 5, jQuery, DataTables', N'FluentValidation, client + server validation, Bootstrap 5 forms, jQuery AJAX calls, DataTables grid with search and paging.

Deliverable: Task Tracker with validated forms and a searchable DataTables grid.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 13, week 4, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Task Tracker with validated forms and a searchable DataTables grid.', '2027-01-27', 4.5, 2),
(N'INTERN2', N'VC', N'Testing, logging and error handling', N'xUnit + Moq unit tests for services, Serilog structured logging, centralized exception middleware, user-friendly error page.

Deliverable: At least 10 unit tests; logs written to file/console.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 14, week 4, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'At least 10 unit tests; logs written to file/console.', '2027-01-28', 4.5, 2),
(N'INTERN2', N'VC', N'ASP.NET Core Web API and mini-project demo', N'REST endpoints with DTOs, status codes, Swagger/OpenAPI. Demo the complete Task Tracker to mentor.

Deliverable: Task Tracker API documented in Swagger; demo done; fundamentals checkpoint score recorded.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 4; Sprint checkpoint: Fundamentals checkpoint: mini-app demo + code review (rubric).

Plan: day 15, week 4, month 1 · Fundamentals · .NET MVC + SQL Server fundamentals', N'Task Tracker API documented in Swagger; demo done; fundamentals checkpoint score recorded.', '2027-01-29', 4.5, 3),
(N'INTERN2', N'VC', N'Eye-care clinic workflow', N'Registration, pre-test, examination, diagnosis, imaging, counselling, billing, follow-up. Roles: receptionist, optometrist, ophthalmologist, technician.

Deliverable: Workflow diagram reviewed by mentor.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 16, week 5, month 1 · VisionCare · Eye-care domain', N'Workflow diagram reviewed by mentor.', '2027-02-01', 4.5, 2),
(N'INTERN2', N'VC', N'Clinical terminology', N'OD/OS/OU, visual acuity (Snellen, logMAR), refraction (sphere, cylinder, axis, add), IOP, slit lamp, fundus, cup-disc ratio.

Deliverable: Glossary of 40+ terms.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 17, week 5, month 1 · VisionCare · Eye-care domain', N'Glossary of 40+ terms.', '2027-02-02', 4.5, 2),
(N'INTERN2', N'VC', N'Retina and imaging basics', N'Fundus photography, OCT, fluorescein angiography, diabetic retinopathy grading; DICOM basics and image formats.

Deliverable: Imaging notes with examples (public/synthetic images only).

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 18, week 5, month 1 · VisionCare · Eye-care domain', N'Imaging notes with examples (public/synthetic images only).', '2027-02-03', 4.5, 2),
(N'INTERN2', N'VC', N'Health-data privacy', N'India DPDP Act 2023 basics, HIPAA basics for US customers, consent, minimum necessary access, synthetic data only in dev/demo.

Deliverable: Privacy do/don''t checklist.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 19, week 5, month 1 · VisionCare · Eye-care domain', N'Privacy do/don''t checklist.', '2027-02-04', 4.5, 2),
(N'INTERN2', N'VC', N'VisionCare codebase and backlog study', N'Read VisionCare solution, data model and backlog; pair with mentor on one backlog item.

Deliverable: Codebase walkthrough notes; domain quiz taken.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Monthly evaluation (month 1): self-assessment + mentor review using the rubric; update learning plan (1.5 h)

Evaluation: Monthly evaluation, month 1; Sprint checkpoint: Domain quiz (target 70%+); mentor Q&A on clinic workflow.

Plan: day 20, week 5, month 1 · VisionCare · Eye-care domain', N'Codebase walkthrough notes; domain quiz taken.', '2027-02-05', 4.5, 3),
(N'INTERN2', N'VC', N'User stories and acceptance criteria', N'Write user stories for registration, search, edit; agree fields (demographics, contact, identifiers, emergency contact).

Deliverable: Stories with acceptance criteria approved by mentor.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 21, week 6, month 2 · VisionCare · Patient registration', N'Stories with acceptance criteria approved by mentor.', '2027-02-08', 4.5, 2),
(N'INTERN2', N'VC', N'Database design', N'Patients, PatientContacts, PatientAddresses; keys, indexes, audit columns, soft delete; EF Core migration.

Deliverable: Migration applied; ERD snippet.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 22, week 6, month 2 · VisionCare · Patient registration', N'Migration applied; ERD snippet.', '2027-02-09', 4.5, 2),
(N'INTERN2', N'VC', N'Registration form', N'MVC form with Bootstrap 5 and FluentValidation (client + server).

Deliverable: Patient can be registered.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 23, week 6, month 2 · VisionCare · Patient registration', N'Patient can be registered.', '2027-02-10', 4.5, 2),
(N'INTERN2', N'VC', N'MRN generation and duplicate detection', N'Unique medical record number; warn on likely duplicates (name + DOB + phone).

Deliverable: Duplicate warning tested.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 24, week 6, month 2 · VisionCare · Patient registration', N'Duplicate warning tested.', '2027-02-11', 4.5, 2),
(N'INTERN2', N'VC', N'Patient list and search', N'DataTables server-side paging; search by MRN, name, phone.

Deliverable: Search working on 1,000 synthetic patients.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 6

Plan: day 25, week 6, month 2 · VisionCare · Patient registration', N'Search working on 1,000 synthetic patients.', '2027-02-12', 4.5, 3),
(N'INTERN2', N'VC', N'Profile view and edit', N'Profile page; edit with audit fields (modified by/at UTC).

Deliverable: Edits audited.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 26, week 7, month 2 · VisionCare · Patient registration', N'Edits audited.', '2027-02-15', 4.5, 2),
(N'INTERN2', N'VC', N'Synthetic data seeder', N'Generate realistic fake patients with Bogus; never real patient data.

Deliverable: Seeder creates 1,000 patients.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 27, week 7, month 2 · VisionCare · Patient registration', N'Seeder creates 1,000 patients.', '2027-02-16', 4.5, 2),
(N'INTERN2', N'VC', N'Unit tests', N'Tests for validators, MRN service, duplicate detection.

Deliverable: 15+ tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 28, week 7, month 2 · VisionCare · Patient registration', N'15+ tests pass.', '2027-02-17', 4.5, 2),
(N'INTERN2', N'VC', N'Patient API', N'REST endpoints for patient CRUD with DTOs; Swagger docs.

Deliverable: API documented and tested in Postman.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Feature demo; code review of validation and data model.

Plan: day 29, week 7, month 2 · VisionCare · Patient registration', N'API documented and tested in Postman.', '2027-02-18', 4.5, 3),
(N'INTERN2', N'VC', N'Doctors and schedules', N'Doctor/resource master, working hours, slot length, leave blocks.

Deliverable: Schedules configurable.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 7

Plan: day 30, week 7, month 2 · VisionCare · Appointments and visits', N'Schedules configurable.', '2027-02-19', 4.5, 3),
(N'INTERN2', N'VC', N'Appointment booking', N'Available slot calculation, double-booking prevention, cancel/reschedule.

Deliverable: Conflict tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 31, week 8, month 2 · VisionCare · Appointments and visits', N'Conflict tests pass.', '2027-02-22', 4.5, 2),
(N'INTERN2', N'VC', N'Calendar view', N'Day/week calendar of appointments per doctor.

Deliverable: Calendar shows bookings.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 32, week 8, month 2 · VisionCare · Appointments and visits', N'Calendar shows bookings.', '2027-02-23', 4.5, 2),
(N'INTERN2', N'VC', N'Check-in and queue status', N'Status flow: booked, arrived, pre-test, with doctor, completed, no-show.

Deliverable: Queue board updates via AJAX.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 33, week 8, month 2 · VisionCare · Appointments and visits', N'Queue board updates via AJAX.', '2027-02-24', 4.5, 2),
(N'INTERN2', N'VC', N'Visit creation', N'Create a visit (encounter) from a checked-in appointment; walk-in visits.

Deliverable: Visits linked to patients.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 34, week 8, month 2 · VisionCare · Appointments and visits', N'Visits linked to patients.', '2027-02-25', 4.5, 2),
(N'INTERN2', N'VC', N'Front-desk dashboard', N'Today''s appointments, waiting count, average wait time.

Deliverable: Dashboard working.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 8

Plan: day 35, week 8, month 2 · VisionCare · Appointments and visits', N'Dashboard working.', '2027-02-26', 4.5, 3),
(N'INTERN2', N'VC', N'Reminder service stub', N'Background service that queues SMS/email reminders (interface only, no real sending in dev).

Deliverable: Reminders queued for next-day appointments.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 36, week 9, month 2 · VisionCare · Appointments and visits', N'Reminders queued for next-day appointments.', '2027-03-01', 4.5, 2),
(N'INTERN2', N'VC', N'Tests and bug fixing', N'Unit tests for slot calculation and status transitions; fix found bugs.

Deliverable: Tests green.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 37, week 9, month 2 · VisionCare · Appointments and visits', N'Tests green.', '2027-03-02', 4.5, 2),
(N'INTERN2', N'VC', N'Integration review', N'End-to-end walk: register, book, check-in, visit; fix gaps.

Deliverable: Scenario passes.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Front-desk scenario demo; conflict tests pass.

Plan: day 38, week 9, month 2 · VisionCare · Appointments and visits', N'Scenario passes.', '2027-03-03', 4.5, 3),
(N'INTERN2', N'VC', N'Buffer / catch-up day', N'Finish carried-over tasks, address review comments, or pick a backlog item agreed with mentor.

Deliverable: Carry-over list cleared or updated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 39, week 9, month 2 · Buffer · Buffer', N'Carry-over list cleared or updated.', '2027-03-04', 4.5, 2),
(N'INTERN2', N'VC', N'Exam model and history', N'Chief complaint, history, medications, allergies; exam entity per visit.

Deliverable: Migration + form.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Monthly evaluation (month 2): self-assessment + mentor review using the rubric; update learning plan (1.5 h)

Evaluation: Monthly evaluation, month 2

Plan: day 40, week 9, month 2 · VisionCare · Eye examination workflow', N'Migration + form.', '2027-03-05', 4.5, 3),
(N'INTERN2', N'VC', N'Visual acuity', N'Unaided/aided VA per eye (OD/OS), Snellen and logMAR, near vision.

Deliverable: VA captured and validated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 41, week 10, month 3 · VisionCare · Eye examination workflow', N'VA captured and validated.', '2027-03-08', 4.5, 2),
(N'INTERN2', N'VC', N'Refraction', N'Sphere, cylinder, axis, add per eye; valid ranges and steps (e.g. 0.25 D).

Deliverable: Range validation tests.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 42, week 10, month 3 · VisionCare · Eye examination workflow', N'Range validation tests.', '2027-03-09', 4.5, 2),
(N'INTERN2', N'VC', N'IOP', N'IOP per eye with method and time; flag values outside configured range.

Deliverable: Flags shown.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 10

Plan: day 43, week 10, month 3 · VisionCare · Eye examination workflow', N'Flags shown.', '2027-03-12', 4.5, 3),
(N'INTERN2', N'VC', N'Anterior segment (slit lamp)', N'Structured fields (lids, conjunctiva, cornea, AC, iris, lens) plus free text.

Deliverable: Findings saved.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 44, week 11, month 3 · VisionCare · Eye examination workflow', N'Findings saved.', '2027-03-15', 4.5, 2),
(N'INTERN2', N'VC', N'Posterior segment (fundus)', N'Disc, cup-disc ratio, macula, vessels, periphery.

Deliverable: Findings saved.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 45, week 11, month 3 · VisionCare · Eye examination workflow', N'Findings saved.', '2027-03-16', 4.5, 2),
(N'INTERN2', N'VC', N'Diagnosis and plan', N'ICD-10 lookup on a seeded subset; spectacle prescription; follow-up date.

Deliverable: Diagnosis + Rx saved.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 46, week 11, month 3 · VisionCare · Eye examination workflow', N'Diagnosis + Rx saved.', '2027-03-17', 4.5, 2),
(N'INTERN2', N'VC', N'Exam summary print view', N'Printable/PDF summary for the patient.

Deliverable: PDF generated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 47, week 11, month 3 · VisionCare · Eye examination workflow', N'PDF generated.', '2027-03-18', 4.5, 2),
(N'INTERN2', N'VC', N'Exam history timeline', N'Timeline of past exams per patient with key values (VA, IOP) over time.

Deliverable: Timeline with Chart.js trend.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 11; Sprint checkpoint: Clinical-flow demo with mentor; validation ranges reviewed.

Plan: day 48, week 11, month 3 · VisionCare · Eye examination workflow', N'Timeline with Chart.js trend.', '2027-03-19', 4.5, 3),
(N'INTERN2', N'VC', N'Image storage design', N'Metadata in SQL Server; files behind a storage interface (local disk now, Azure Blob later).

Deliverable: Design note + interface.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 49, week 12, month 3 · VisionCare · Retina and imaging', N'Design note + interface.', '2027-03-22', 4.5, 2),
(N'INTERN2', N'VC', N'Secure image upload', N'Validate type, size and file signature (magic bytes); store outside web root.

Deliverable: Bad files rejected in tests.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 50, week 12, month 3 · VisionCare · Retina and imaging', N'Bad files rejected in tests.', '2027-03-24', 4.5, 2),
(N'INTERN2', N'VC', N'Thumbnails', N'Generate thumbnails with ImageSharp in a background task.

Deliverable: Thumbnails shown in lists.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 12

Plan: day 51, week 12, month 3 · VisionCare · Retina and imaging', N'Thumbnails shown in lists.', '2027-03-25', 4.5, 3),
(N'INTERN2', N'VC', N'Image viewer', N'Zoom/pan viewer; side-by-side OD/OS comparison.

Deliverable: Viewer working.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 52, week 13, month 3 · VisionCare · Retina and imaging', N'Viewer working.', '2027-03-29', 4.5, 2),
(N'INTERN2', N'VC', N'Annotations', N'Save markers and notes per image (coordinates + text).

Deliverable: Annotations persist.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 53, week 13, month 3 · VisionCare · Retina and imaging', N'Annotations persist.', '2027-03-30', 4.5, 2),
(N'INTERN2', N'VC', N'DICOM metadata', N'Read metadata from sample/public test DICOM files with fo-dicom; show key tags.

Deliverable: Metadata displayed.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 54, week 13, month 3 · VisionCare · Retina and imaging', N'Metadata displayed.', '2027-03-31', 4.5, 2),
(N'INTERN2', N'VC', N'Link images to visits', N'Attach images to visit/exam; compare the same eye across visits.

Deliverable: Comparison view.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 55, week 13, month 3 · VisionCare · Retina and imaging', N'Comparison view.', '2027-04-01', 4.5, 2),
(N'INTERN2', N'VC', N'Retina findings template', N'Diabetic retinopathy grading (none, mild, moderate, severe NPDR, PDR) and macular edema fields.

Deliverable: Template saved with exam.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Monthly evaluation (month 3): self-assessment + mentor review using the rubric; update learning plan (1.5 h)

Evaluation: Monthly evaluation, month 3

Plan: day 56, week 13, month 3 · VisionCare · Retina and imaging', N'Template saved with exam.', '2027-04-02', 4.5, 3),
(N'INTERN2', N'VC', N'Image access security', N'Authorization on every image request; no public URLs; audit of image views.

Deliverable: Unauthorized access blocked in tests.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Imaging demo; secure upload checks reviewed.

Plan: day 57, week 14, month 4 · VisionCare · Retina and imaging', N'Unauthorized access blocked in tests.', '2027-04-06', 4.5, 3),
(N'INTERN2', N'VC', N'Buffer / catch-up day', N'Finish carried-over tasks, address review comments, or pick a backlog item agreed with mentor.

Deliverable: Carry-over list cleared or updated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 58, week 14, month 4 · Buffer · Buffer', N'Carry-over list cleared or updated.', '2027-04-08', 4.5, 2),
(N'INTERN2', N'VC', N'Roles and permissions', N'Receptionist, Optometrist, Ophthalmologist, Admin; server-side policy checks per screen and API.

Deliverable: 403 tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 14

Plan: day 59, week 14, month 4 · VisionCare · Roles, security and reports', N'403 tests pass.', '2027-04-09', 4.5, 3),
(N'INTERN2', N'VC', N'Clinical audit log', N'Log who viewed or changed clinical records, with UTC time.

Deliverable: Audit entries visible to Admin.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 60, week 15, month 4 · VisionCare · Roles, security and reports', N'Audit entries visible to Admin.', '2027-04-12', 4.5, 2),
(N'INTERN2', N'VC', N'Consent capture', N'Consent form per patient/visit with version and timestamp.

Deliverable: Consent stored.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 61, week 15, month 4 · VisionCare · Roles, security and reports', N'Consent stored.', '2027-04-13', 4.5, 2),
(N'INTERN2', N'VC', N'Clinic reports', N'Daily visits, diagnosis counts, follow-ups due, no-shows.

Deliverable: Reports with filters.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 15

Plan: day 62, week 15, month 4 · VisionCare · Roles, security and reports', N'Reports with filters.', '2027-04-16', 4.5, 3),
(N'INTERN2', N'VC', N'Clinic dashboard', N'Chart.js dashboard for the reports.

Deliverable: Dashboard working.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 63, week 16, month 4 · VisionCare · Roles, security and reports', N'Dashboard working.', '2027-04-19', 4.5, 2),
(N'INTERN2', N'VC', N'Export to Excel and PDF', N'Export report grids.

Deliverable: Exports open correctly.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 64, week 16, month 4 · VisionCare · Roles, security and reports', N'Exports open correctly.', '2027-04-20', 4.5, 2),
(N'INTERN2', N'VC', N'Demo data and masking', N'Demo data set; masking of identifiers in non-production.

Deliverable: Demo DB ready.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 65, week 16, month 4 · VisionCare · Roles, security and reports', N'Demo DB ready.', '2027-04-21', 4.5, 2),
(N'INTERN2', N'VC', N'Security review', N'OWASP checklist: CSRF, XSS, injection, file upload, secrets config, HTTPS.

Deliverable: Checklist completed.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 66, week 16, month 4 · VisionCare · Roles, security and reports', N'Checklist completed.', '2027-04-22', 4.5, 2),
(N'INTERN2', N'VC', N'Security and performance fixes', N'Fix review issues; add indexes for slow queries.

Deliverable: High issues closed.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 16; Sprint checkpoint: Role-based access tests pass; security checklist reviewed with mentor.

Plan: day 67, week 16, month 4 · VisionCare · Roles, security and reports', N'High issues closed.', '2027-04-23', 4.5, 3),
(N'INTERN2', N'VC', N'Test coverage and end-to-end scenarios', N'Raise unit test coverage on core VisionCare services to the agreed target; run 10 end-to-end scenarios.

Deliverable: Coverage report + executed scenario sheet.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 68, week 17, month 4 · VisionCare · VisionCare wrap-up and handover', N'Coverage report + executed scenario sheet.', '2027-04-26', 4.5, 2),
(N'INTERN2', N'VC', N'Bug fixing and regression', N'Fix highest-priority bugs from QA/mentor list; full regression run.

Deliverable: Regression green; bugs closed.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 69, week 17, month 4 · VisionCare · VisionCare wrap-up and handover', N'Regression green; bugs closed.', '2027-04-27', 4.5, 2),
(N'INTERN2', N'VC', N'CI with GitHub Actions', N'Build and test on every pull request; deployment notes for Azure App Service + Azure SQL (no secrets).

Deliverable: CI running; deployment notes reviewed.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 70, week 17, month 4 · VisionCare · VisionCare wrap-up and handover', N'CI running; deployment notes reviewed.', '2027-04-28', 4.5, 2),
(N'INTERN2', N'VC', N'User guide and technical documentation', N'User guide with screenshots; architecture, data model and flows.

Deliverable: Docs merged in repo.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 71, week 17, month 4 · VisionCare · VisionCare wrap-up and handover', N'Docs merged in repo.', '2027-04-29', 4.5, 2),
(N'INTERN2', N'VC', N'VisionCare demo and handover', N'Demo the internship''s product work to founders using synthetic data; handover note of open items.

Deliverable: Demo done; handover note.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 17; Sprint checkpoint: VisionCare demo to founders; product-phase evaluation (counts toward month-4 review).

Plan: day 72, week 17, month 4 · VisionCare · VisionCare wrap-up and handover', N'Demo done; handover note.', '2027-04-30', 4.5, 3),
(N'INTERN2', N'VC', N'Buffer / catch-up day', N'Finish carried-over tasks, address review comments, or pick a backlog item agreed with mentor.

Deliverable: Carry-over list cleared or updated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 73, week 18, month 4 · Buffer · Buffer', N'Carry-over list cleared or updated.', '2027-05-03', 4.5, 2),
(N'INTERN2', N'AMS', N'AMS overview and stakeholders', N'Government departments, nodal agency, media vendors (print, outdoor hoardings, digital, TV/radio), field staff, finance. Read AMS requirements and backlog.

Deliverable: Stakeholder map.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 74, week 18, month 4 · Government AMS · Government AMS domain', N'Stakeholder map.', '2027-05-04', 4.5, 2),
(N'INTERN2', N'AMS', N'Advertisement lifecycle', N'Request, budget check, approval levels, release order, publication/display, verification, invoice and payment.

Deliverable: Lifecycle process diagram reviewed by mentor.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Monthly evaluation (month 4): self-assessment + mentor review using the rubric; update learning plan (1.5 h)

Evaluation: Monthly evaluation, month 4

Plan: day 75, week 18, month 4 · Government AMS · Government AMS domain', N'Lifecycle process diagram reviewed by mentor.', '2027-05-05', 4.5, 3),
(N'INTERN2', N'AMS', N'GIS basics', N'Latitude/longitude, WGS84, distances, SQL Server geography type, Leaflet + OpenStreetMap map display.

Deliverable: Small map page plotting 10 sample points.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 76, week 18, month 5 · Government AMS · Government AMS domain', N'Small map page plotting 10 sample points.', '2027-05-06', 4.5, 2),
(N'INTERN2', N'AMS', N'Field verification concepts', N'Geo-tagged photos, EXIF GPS data, geofencing, timestamps, tamper risks.

Deliverable: Verification rules note.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 18

Plan: day 77, week 18, month 5 · Government AMS · Government AMS domain', N'Verification rules note.', '2027-05-07', 4.5, 3),
(N'INTERN2', N'AMS', N'AMS codebase study', N'Read AMS solution, data model and open items; pair with mentor on one item.

Deliverable: Codebase notes; domain quiz taken.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Mentor Q&A on the AMS lifecycle; domain quiz.

Plan: day 78, week 19, month 5 · Government AMS · Government AMS domain', N'Codebase notes; domain quiz taken.', '2027-05-10', 4.5, 3),
(N'INTERN2', N'AMS', N'Field staff and areas', N'Field staff master with assigned districts/areas.

Deliverable: Masters maintainable.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 79, week 19, month 5 · Government AMS · AMS field operations', N'Masters maintainable.', '2027-05-11', 4.5, 2),
(N'INTERN2', N'AMS', N'Verification assignments', N'Create verification tasks for published ads/sites; assign to field staff; due dates.

Deliverable: Assignments created.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 80, week 19, month 5 · Government AMS · AMS field operations', N'Assignments created.', '2027-05-12', 4.5, 2),
(N'INTERN2', N'AMS', N'Mobile-friendly task list', N'Responsive Bootstrap page for field staff: today''s tasks, directions link.

Deliverable: Usable on a phone-sized screen.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 81, week 19, month 5 · Government AMS · AMS field operations', N'Usable on a phone-sized screen.', '2027-05-13', 4.5, 2),
(N'INTERN2', N'AMS', N'Task status flow', N'Assigned, In Progress, Submitted, Accepted, Rejected; server-side checks.

Deliverable: Transition tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 19

Plan: day 82, week 19, month 5 · Government AMS · AMS field operations', N'Transition tests pass.', '2027-05-14', 4.5, 3),
(N'INTERN2', N'AMS', N'Offline-tolerant submission', N'Handle slow networks: retry upload, clear error messages.

Deliverable: Retry tested.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 83, week 20, month 5 · Government AMS · AMS field operations', N'Retry tested.', '2027-05-18', 4.5, 2),
(N'INTERN2', N'AMS', N'Supervisor board', N'Supervisor view of assignments by status/area.

Deliverable: Board working.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 84, week 20, month 5 · Government AMS · AMS field operations', N'Board working.', '2027-05-19', 4.5, 2),
(N'INTERN2', N'AMS', N'Unit tests', N'Tests for assignment and status rules.

Deliverable: Tests green.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 85, week 20, month 5 · Government AMS · AMS field operations', N'Tests green.', '2027-05-20', 4.5, 2),
(N'INTERN2', N'AMS', N'Bug fixing', N'Fix issues found.

Deliverable: Bugs closed.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 20

Plan: day 86, week 20, month 5 · Government AMS · AMS field operations', N'Bugs closed.', '2027-05-21', 4.5, 3),
(N'INTERN2', N'AMS', N'Sprint review fixes', N'Fix review comments; demo.

Deliverable: Demo done.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Field assignment demo on a phone-sized screen.

Plan: day 87, week 21, month 5 · Government AMS · AMS field operations', N'Demo done.', '2027-05-24', 4.5, 3),
(N'INTERN2', N'AMS', N'Buffer / catch-up day', N'Finish carried-over tasks, address review comments, or pick a backlog item agreed with mentor.

Deliverable: Carry-over list cleared or updated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 88, week 21, month 5 · Buffer · Buffer', N'Carry-over list cleared or updated.', '2027-05-25', 4.5, 2),
(N'INTERN2', N'AMS', N'Secure photo upload', N'Validate type, size, file signature; store via storage interface (Blob-ready).

Deliverable: Bad files rejected.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 89, week 21, month 5 · Government AMS · AMS photo and location verification', N'Bad files rejected.', '2027-05-26', 4.5, 2),
(N'INTERN2', N'AMS', N'EXIF extraction', N'Read GPS coordinates and capture time from EXIF (MetadataExtractor).

Deliverable: Metadata extracted.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 90, week 21, month 5 · Government AMS · AMS photo and location verification', N'Metadata extracted.', '2027-05-27', 4.5, 2),
(N'INTERN2', N'AMS', N'Geofence check', N'Compare photo location to site location; pass if within configurable metres.

Deliverable: Geofence tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 21

Plan: day 91, week 21, month 5 · Government AMS · AMS photo and location verification', N'Geofence tests pass.', '2027-05-28', 4.5, 3),
(N'INTERN2', N'AMS', N'Time window check', N'Photo time must fall within the campaign display period.

Deliverable: Time tests pass.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 92, week 22, month 5 · Government AMS · AMS photo and location verification', N'Time tests pass.', '2027-05-31', 4.5, 2),
(N'INTERN2', N'AMS', N'Duplicate photo detection', N'Hash-based detection of re-used photos.

Deliverable: Duplicates flagged.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 93, week 22, month 5 · Government AMS · AMS photo and location verification', N'Duplicates flagged.', '2027-06-01', 4.5, 2),
(N'INTERN2', N'AMS', N'Verification review screen', N'Reviewer sees photo, map pin vs site pin, check results; accept/reject with reason.

Deliverable: Review screen working.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 94, week 22, month 5 · Government AMS · AMS photo and location verification', N'Review screen working.', '2027-06-03', 4.5, 2),
(N'INTERN2', N'AMS', N'Verification audit', N'Audit of review decisions.

Deliverable: Audit entries visible.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Monthly evaluation (month 5): self-assessment + mentor review using the rubric; update learning plan (1.5 h)

Evaluation: Monthly evaluation, month 5

Plan: day 95, week 22, month 5 · Government AMS · AMS photo and location verification', N'Audit entries visible.', '2027-06-04', 4.5, 3),
(N'INTERN2', N'AMS', N'Bug fixing', N'Fix issues found.

Deliverable: Bugs closed.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 96, week 23, month 6 · Government AMS · AMS photo and location verification', N'Bugs closed.', '2027-06-07', 4.5, 2),
(N'INTERN2', N'AMS', N'Sprint review fixes', N'Fix review comments; demo.

Deliverable: Demo done.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Verification demo with valid and invalid synthetic photos.

Plan: day 97, week 23, month 6 · Government AMS · AMS photo and location verification', N'Demo done.', '2027-06-08', 4.5, 3),
(N'INTERN2', N'AMS', N'Buffer / catch-up day', N'Finish carried-over tasks, address review comments, or pick a backlog item agreed with mentor.

Deliverable: Carry-over list cleared or updated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 98, week 23, month 6 · Buffer · Buffer', N'Carry-over list cleared or updated.', '2027-06-09', 4.5, 2),
(N'INTERN2', N'AMS', N'Campaign status report', N'Requests by status, department, media, period.

Deliverable: Report working.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 99, week 23, month 6 · Government AMS · AMS reports and analytics', N'Report working.', '2027-06-10', 4.5, 2),
(N'INTERN2', N'AMS', N'Spend vs budget report', N'Approved/released amounts vs department budget (decimal amounts, INR).

Deliverable: Report with totals checked.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 23

Plan: day 100, week 23, month 6 · Government AMS · AMS reports and analytics', N'Report with totals checked.', '2027-06-11', 4.5, 3),
(N'INTERN2', N'AMS', N'Verification compliance report', N'Verified/failed/pending by vendor and area.

Deliverable: Report working.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 101, week 24, month 6 · Government AMS · AMS reports and analytics', N'Report working.', '2027-06-14', 4.5, 2),
(N'INTERN2', N'AMS', N'Analytics dashboard', N'Chart.js dashboard with filters (financial year, department, media).

Deliverable: Dashboard working.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 102, week 24, month 6 · Government AMS · AMS reports and analytics', N'Dashboard working.', '2027-06-15', 4.5, 2),
(N'INTERN2', N'AMS', N'Map heat view', N'Verification results on the map by area.

Deliverable: Map view working.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 103, week 24, month 6 · Government AMS · AMS reports and analytics', N'Map view working.', '2027-06-17', 4.5, 2),
(N'INTERN2', N'AMS', N'Exports', N'Excel/PDF export of reports.

Deliverable: Exports open correctly.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 24

Plan: day 104, week 24, month 6 · Government AMS · AMS reports and analytics', N'Exports open correctly.', '2027-06-18', 4.5, 3),
(N'INTERN2', N'AMS', N'Report tests', N'Tests checking report totals against seeded synthetic data.

Deliverable: Tests green.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 105, week 25, month 6 · Government AMS · AMS reports and analytics', N'Tests green.', '2027-06-21', 4.5, 2),
(N'INTERN2', N'AMS', N'Performance', N'Indexes and query tuning for reports.

Deliverable: Reports load in under 2 seconds on test data.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 106, week 25, month 6 · Government AMS · AMS reports and analytics', N'Reports load in under 2 seconds on test data.', '2027-06-22', 4.5, 2),
(N'INTERN2', N'AMS', N'Sprint review fixes', N'Fix review comments; demo.

Deliverable: Demo done.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Evaluation: Sprint checkpoint: Dashboard demo; report figures cross-checked against test data.

Plan: day 107, week 25, month 6 · Government AMS · AMS reports and analytics', N'Demo done.', '2027-06-23', 4.5, 3),
(N'INTERN2', N'AMS', N'Buffer / catch-up day', N'Finish carried-over tasks, address review comments, or pick a backlog item agreed with mentor.

Deliverable: Carry-over list cleared or updated.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 108, week 25, month 6 · Buffer · Buffer', N'Carry-over list cleared or updated.', '2027-06-24', 4.5, 2),
(N'INTERN2', N'AMS', N'AMS test coverage and scenarios', N'Raise coverage on AMS work; run end-to-end scenarios.

Deliverable: Coverage + scenario sheet.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 25

Plan: day 109, week 25, month 6 · Final · Final release, demo and evaluation', N'Coverage + scenario sheet.', '2027-06-25', 4.5, 3),
(N'INTERN2', N'AMS', N'AMS bug fixing', N'Fix highest-priority AMS bugs; regression run.

Deliverable: Regression green.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 110, week 26, month 6 · Final · Final release, demo and evaluation', N'Regression green.', '2027-06-28', 4.5, 2),
(N'INTERN2', N'AMS', N'AMS documentation', N'User guide and technical notes for the AMS features built.

Deliverable: Docs merged.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 111, week 26, month 6 · Final · Final release, demo and evaluation', N'Docs merged.', '2027-06-29', 4.5, 2),
(N'INTERN2', N'AMS', N'Final presentation preparation', N'Slides/demo covering all six months: what was built, metrics, learnings.

Deliverable: Presentation ready.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 112, week 26, month 6 · Final · Final release, demo and evaluation', N'Presentation ready.', '2027-06-30', 4.5, 2),
(N'INTERN2', N'AMS', N'Final presentation to founders', N'Present and demo; Q&A.

Deliverable: Presentation done.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h)

Plan: day 113, week 26, month 6 · Final · Final release, demo and evaluation', N'Presentation done.', '2027-07-01', 4.5, 2),
(N'INTERN2', N'AMS', N'Knowledge transfer and handover', N'Hand over open items, credentials returned, access review.

Deliverable: Handover note; access checklist.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Weekly review: demo the week''s work, weekly evaluation scores, plan next week (1.0 h)

Evaluation: Weekly evaluation, week 26

Plan: day 114, week 26, month 6 · Final · Final release, demo and evaluation', N'Handover note; access checklist.', '2027-07-02', 4.5, 3),
(N'INTERN2', N'AMS', N'Final evaluation and conversion assessment', N'Self-assessment + mentor final evaluation; full-time conversion assessment; completion certificate issued via ERP.

Deliverable: Final evaluation recorded; certificate.

Daily routine: Stand-up (0.25 h) · Timesheet in ERP (0.25 h) · Monthly evaluation (month 6): self-assessment + mentor review using the rubric; update learning plan (1.5 h)

Evaluation: Monthly evaluation, month 6; Sprint checkpoint: Final presentation to founders; final evaluation; full-time conversion assessment.

Plan: day 115, week 27, month 6 · Final · Final release, demo and evaluation', N'Final evaluation recorded; certificate.', '2027-07-05', 4.5, 3),
(N'FOUNDER', N'OPS', N'Mon 04 Jan: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-04', 8.0, 2),
(N'QA', N'OPS', N'Mon 04 Jan: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-04', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 05 Jan: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-05', 8.0, 2),
(N'QA', N'OPS', N'Tue 05 Jan: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-05', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 06 Jan: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-06', 8.0, 2),
(N'QA', N'OPS', N'Wed 06 Jan: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-06', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 07 Jan: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-07', 8.0, 2),
(N'QA', N'OPS', N'Thu 07 Jan: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-07', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 08 Jan: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-08', 8.0, 2),
(N'QA', N'OPS', N'Fri 08 Jan: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-08', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 11 Jan: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-11', 8.0, 2),
(N'QA', N'OPS', N'Mon 11 Jan: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-11', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 12 Jan: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-12', 8.0, 2),
(N'QA', N'OPS', N'Tue 12 Jan: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-12', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 13 Jan: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-13', 8.0, 2),
(N'QA', N'OPS', N'Wed 13 Jan: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-13', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 18 Jan: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-18', 8.0, 2),
(N'QA', N'OPS', N'Mon 18 Jan: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-18', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 19 Jan: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-19', 8.0, 2),
(N'QA', N'OPS', N'Tue 19 Jan: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-19', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 20 Jan: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-20', 8.0, 2),
(N'QA', N'OPS', N'Wed 20 Jan: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-20', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 21 Jan: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-21', 8.0, 2),
(N'QA', N'OPS', N'Thu 21 Jan: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-21', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 22 Jan: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-22', 8.0, 2),
(N'QA', N'OPS', N'Fri 22 Jan: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-22', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 25 Jan: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-25', 8.0, 2),
(N'QA', N'OPS', N'Mon 25 Jan: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-25', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 27 Jan: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-27', 8.0, 2),
(N'QA', N'OPS', N'Wed 27 Jan: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-27', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 28 Jan: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-28', 8.0, 2),
(N'QA', N'OPS', N'Thu 28 Jan: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done', NULL, '2027-01-28', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 29 Jan: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (January 2027): Onboard team; ERP milestone 1 live; CareConnect and VisionCare architecture; website and LinkedIn page; DPIIT, Udyam and GeM registration

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done

Today is the monthly review: scorecard per person, stipend release.', NULL, '2027-01-29', 8.0, 3),
(N'QA', N'OPS', N'Fri 29 Jan: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (January 2027): Set up bug tracker, test environment, test plan template; run intern stand-ups; write SOPs for timesheets and releases

Month checkpoint: Interns productive, ERP in daily use, sprint 1 demo done

Today is the monthly review: scorecard per person.', NULL, '2027-01-29', 8.0, 3),
(N'FOUNDER', N'OPS', N'Mon 01 Feb: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-01', 8.0, 2),
(N'QA', N'OPS', N'Mon 01 Feb: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-01', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 02 Feb: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-02', 8.0, 2),
(N'QA', N'OPS', N'Tue 02 Feb: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-02', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 03 Feb: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-03', 8.0, 2),
(N'QA', N'OPS', N'Wed 03 Feb: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-03', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 04 Feb: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-04', 8.0, 2),
(N'QA', N'OPS', N'Thu 04 Feb: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-04', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 05 Feb: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-05', 8.0, 2),
(N'QA', N'OPS', N'Fri 05 Feb: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-05', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 08 Feb: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-08', 8.0, 2),
(N'QA', N'OPS', N'Mon 08 Feb: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-08', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 09 Feb: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-09', 8.0, 2),
(N'QA', N'OPS', N'Tue 09 Feb: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-09', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 10 Feb: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-10', 8.0, 2),
(N'QA', N'OPS', N'Wed 10 Feb: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-10', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 11 Feb: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-11', 8.0, 2),
(N'QA', N'OPS', N'Thu 11 Feb: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-11', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 12 Feb: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-12', 8.0, 2),
(N'QA', N'OPS', N'Fri 12 Feb: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-12', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 15 Feb: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-15', 8.0, 2),
(N'QA', N'OPS', N'Mon 15 Feb: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-15', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 16 Feb: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-16', 8.0, 2),
(N'QA', N'OPS', N'Tue 16 Feb: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-16', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 17 Feb: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-17', 8.0, 2),
(N'QA', N'OPS', N'Wed 17 Feb: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-17', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 18 Feb: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-18', 8.0, 2),
(N'QA', N'OPS', N'Thu 18 Feb: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-18', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 19 Feb: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-19', 8.0, 2),
(N'QA', N'OPS', N'Fri 19 Feb: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-19', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 22 Feb: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-22', 8.0, 2),
(N'QA', N'OPS', N'Mon 22 Feb: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-22', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 23 Feb: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-23', 8.0, 2),
(N'QA', N'OPS', N'Tue 23 Feb: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-23', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 24 Feb: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-24', 8.0, 2),
(N'QA', N'OPS', N'Wed 24 Feb: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-24', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 25 Feb: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-25', 8.0, 2),
(N'QA', N'OPS', N'Thu 25 Feb: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test', NULL, '2027-02-25', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 26 Feb: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (February 2027): Code reviews; build target lead lists; first 15 clinic visits; ERP payroll and expenses

Month checkpoint: CareConnect MVP passes internal test

Today is the monthly review: scorecard per person, stipend release.', NULL, '2027-02-26', 8.0, 3),
(N'QA', N'OPS', N'Fri 26 Feb: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (February 2027): Test CareConnect MVP end to end; write regression checklist; record demo videos

Month checkpoint: CareConnect MVP passes internal test

Today is the monthly review: scorecard per person.', NULL, '2027-02-26', 8.0, 3),
(N'FOUNDER', N'OPS', N'Mon 01 Mar: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-01', 8.0, 2),
(N'QA', N'OPS', N'Mon 01 Mar: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-01', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 02 Mar: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-02', 8.0, 2),
(N'QA', N'OPS', N'Tue 02 Mar: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-02', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 03 Mar: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-03', 8.0, 2),
(N'QA', N'OPS', N'Wed 03 Mar: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-03', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 04 Mar: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-04', 8.0, 2),
(N'QA', N'OPS', N'Thu 04 Mar: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-04', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 05 Mar: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-05', 8.0, 2),
(N'QA', N'OPS', N'Fri 05 Mar: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-05', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 08 Mar: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-08', 8.0, 2),
(N'QA', N'OPS', N'Mon 08 Mar: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-08', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 09 Mar: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-09', 8.0, 2),
(N'QA', N'OPS', N'Tue 09 Mar: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-09', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 12 Mar: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-12', 8.0, 2),
(N'QA', N'OPS', N'Fri 12 Mar: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-12', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 15 Mar: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-15', 8.0, 2),
(N'QA', N'OPS', N'Mon 15 Mar: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-15', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 16 Mar: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-16', 8.0, 2),
(N'QA', N'OPS', N'Tue 16 Mar: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-16', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 17 Mar: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-17', 8.0, 2),
(N'QA', N'OPS', N'Wed 17 Mar: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-17', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 18 Mar: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-18', 8.0, 2),
(N'QA', N'OPS', N'Thu 18 Mar: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-18', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 19 Mar: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-19', 8.0, 2),
(N'QA', N'OPS', N'Fri 19 Mar: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-19', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 22 Mar: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-22', 8.0, 2),
(N'QA', N'OPS', N'Mon 22 Mar: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-22', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 24 Mar: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-24', 8.0, 2),
(N'QA', N'OPS', N'Wed 24 Mar: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-24', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 25 Mar: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-25', 8.0, 2),
(N'QA', N'OPS', N'Thu 25 Mar: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-25', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 29 Mar: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-29', 8.0, 2),
(N'QA', N'OPS', N'Mon 29 Mar: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-29', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 30 Mar: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-30', 8.0, 2),
(N'QA', N'OPS', N'Tue 30 Mar: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-30', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 31 Mar: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (March 2027): Sign 2 CareConnect pilots; check cash is above ₹2 lakh; prepare FY close with CA; advance tax if due

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-31', 8.0, 2),
(N'QA', N'OPS', N'Wed 31 Mar: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (March 2027): Release CareConnect to pilots; start automated tests; L1 support for pilot clinics; test VisionCare MVP

Month checkpoint: 2 pilots live; FY close checklist ready', NULL, '2027-03-31', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 01 Apr: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-01', 8.0, 2),
(N'QA', N'OPS', N'Thu 01 Apr: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-01', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 02 Apr: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-02', 8.0, 2),
(N'QA', N'OPS', N'Fri 02 Apr: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-02', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 06 Apr: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-06', 8.0, 2),
(N'QA', N'OPS', N'Tue 06 Apr: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-06', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 08 Apr: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-08', 8.0, 2),
(N'QA', N'OPS', N'Thu 08 Apr: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-08', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 09 Apr: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-09', 8.0, 2),
(N'QA', N'OPS', N'Fri 09 Apr: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-09', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 12 Apr: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-12', 8.0, 2),
(N'QA', N'OPS', N'Mon 12 Apr: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-12', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 13 Apr: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-13', 8.0, 2),
(N'QA', N'OPS', N'Tue 13 Apr: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-13', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 16 Apr: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-16', 8.0, 2),
(N'QA', N'OPS', N'Fri 16 Apr: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-16', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 19 Apr: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-19', 8.0, 2),
(N'QA', N'OPS', N'Mon 19 Apr: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-19', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 20 Apr: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-20', 8.0, 2),
(N'QA', N'OPS', N'Tue 20 Apr: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-20', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 21 Apr: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-21', 8.0, 2),
(N'QA', N'OPS', N'Wed 21 Apr: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-21', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 22 Apr: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-22', 8.0, 2),
(N'QA', N'OPS', N'Thu 22 Apr: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-22', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 23 Apr: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-23', 8.0, 2),
(N'QA', N'OPS', N'Fri 23 Apr: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-23', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 26 Apr: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-26', 8.0, 2),
(N'QA', N'OPS', N'Mon 26 Apr: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-26', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 27 Apr: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-27', 8.0, 2),
(N'QA', N'OPS', N'Tue 27 Apr: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-27', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 28 Apr: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-28', 8.0, 2),
(N'QA', N'OPS', N'Wed 28 Apr: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-28', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 29 Apr: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-29', 8.0, 2),
(N'QA', N'OPS', N'Thu 29 Apr: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed', NULL, '2027-04-29', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 30 Apr: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (April 2027): Close FY 2026-27 books; CareConnect v1.0; sign VisionCare pilot; Government AMS requirements

Month checkpoint: CareConnect v1.0 released; books closed

Today is the monthly review: scorecard per person, stipend release.', NULL, '2027-04-30', 8.0, 3),
(N'QA', N'OPS', N'Fri 30 Apr: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (April 2027): Pilot feedback triage; CareConnect v1.0 release testing; interns'' mid-term reviews (with founder)

Month checkpoint: CareConnect v1.0 released; books closed

Today is the monthly review: scorecard per person.', NULL, '2027-04-30', 8.0, 3),
(N'FOUNDER', N'OPS', N'Mon 03 May: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-03', 8.0, 2),
(N'QA', N'OPS', N'Mon 03 May: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-03', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 04 May: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-04', 8.0, 2),
(N'QA', N'OPS', N'Tue 04 May: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-04', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 05 May: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-05', 8.0, 2),
(N'QA', N'OPS', N'Wed 05 May: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-05', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 06 May: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-06', 8.0, 2),
(N'QA', N'OPS', N'Thu 06 May: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-06', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 07 May: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-07', 8.0, 2),
(N'QA', N'OPS', N'Fri 07 May: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-07', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 10 May: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-10', 8.0, 2),
(N'QA', N'OPS', N'Mon 10 May: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-10', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 11 May: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-11', 8.0, 2),
(N'QA', N'OPS', N'Tue 11 May: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-11', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 12 May: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-12', 8.0, 2),
(N'QA', N'OPS', N'Wed 12 May: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-12', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 13 May: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-13', 8.0, 2),
(N'QA', N'OPS', N'Thu 13 May: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-13', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 14 May: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-14', 8.0, 2),
(N'QA', N'OPS', N'Fri 14 May: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-14', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 18 May: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-18', 8.0, 2),
(N'QA', N'OPS', N'Tue 18 May: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-18', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 19 May: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-19', 8.0, 2),
(N'QA', N'OPS', N'Wed 19 May: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-19', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 20 May: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-20', 8.0, 2),
(N'QA', N'OPS', N'Thu 20 May: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-20', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 21 May: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-21', 8.0, 2),
(N'QA', N'OPS', N'Fri 21 May: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-21', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 24 May: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-24', 8.0, 2),
(N'QA', N'OPS', N'Mon 24 May: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-24', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 25 May: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-25', 8.0, 2),
(N'QA', N'OPS', N'Tue 25 May: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-25', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 26 May: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-26', 8.0, 2),
(N'QA', N'OPS', N'Wed 26 May: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-26', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 27 May: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-27', 8.0, 2),
(N'QA', N'OPS', N'Thu 27 May: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-27', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 28 May: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0

Today is the monthly review: scorecard per person, stipend release.', NULL, '2027-05-28', 8.0, 3),
(N'QA', N'OPS', N'Fri 28 May: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0

Today is the monthly review: scorecard per person.', NULL, '2027-05-28', 8.0, 3),
(N'FOUNDER', N'OPS', N'Mon 31 May: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (May 2027): Convert first pilot to paid; AMS architecture; approach system integrators

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-31', 8.0, 2),
(N'QA', N'OPS', N'Mon 31 May: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (May 2027): VisionCare v1.0 testing; AMS test plan; move interns to AMS

Month checkpoint: First paid customer; VisionCare v1.0', NULL, '2027-05-31', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 01 Jun: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-01', 8.0, 2),
(N'QA', N'OPS', N'Tue 01 Jun: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-01', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 03 Jun: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-03', 8.0, 2),
(N'QA', N'OPS', N'Thu 03 Jun: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-03', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 04 Jun: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-04', 8.0, 2),
(N'QA', N'OPS', N'Fri 04 Jun: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-04', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 07 Jun: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-07', 8.0, 2),
(N'QA', N'OPS', N'Mon 07 Jun: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-07', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 08 Jun: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-08', 8.0, 2),
(N'QA', N'OPS', N'Tue 08 Jun: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-08', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 09 Jun: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-09', 8.0, 2),
(N'QA', N'OPS', N'Wed 09 Jun: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-09', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 10 Jun: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-10', 8.0, 2),
(N'QA', N'OPS', N'Thu 10 Jun: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-10', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 11 Jun: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-11', 8.0, 2),
(N'QA', N'OPS', N'Fri 11 Jun: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-11', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 14 Jun: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-14', 8.0, 2),
(N'QA', N'OPS', N'Mon 14 Jun: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-14', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 15 Jun: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-15', 8.0, 2),
(N'QA', N'OPS', N'Tue 15 Jun: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-15', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 17 Jun: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-17', 8.0, 2),
(N'QA', N'OPS', N'Thu 17 Jun: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-17', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 18 Jun: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-18', 8.0, 2),
(N'QA', N'OPS', N'Fri 18 Jun: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-18', 8.0, 2),
(N'FOUNDER', N'OPS', N'Mon 21 Jun: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-21', 8.0, 2),
(N'QA', N'OPS', N'Mon 21 Jun: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-21', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 22 Jun: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-22', 8.0, 2),
(N'QA', N'OPS', N'Tue 22 Jun: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-22', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 23 Jun: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-23', 8.0, 2),
(N'QA', N'OPS', N'Wed 23 Jun: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-23', 8.0, 2),
(N'FOUNDER', N'OPS', N'Thu 24 Jun: Code reviews, demos and calls', N'Code reviews on open pull requests (morning). Demos and customer calls (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-24', 8.0, 2),
(N'QA', N'OPS', N'Thu 24 Jun: Regression run, release prep and support', N'Regression run; release preparation; L1 support queue.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-24', 8.0, 2),
(N'FOUNDER', N'OPS', N'Fri 25 Jun: Sprint demo, QA one-on-one, next week''s plan', N'Sprint demo or review; one-on-one with the QA manager; plan next week.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved

Today is the monthly review: scorecard per person, stipend release.', NULL, '2027-06-25', 8.0, 3),
(N'QA', N'OPS', N'Fri 25 Jun: Release, weekly QA report and timesheet approval', N'Release (if planned) with release notes; weekly QA report; approve the week''s timesheets.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved

Today is the monthly review: scorecard per person.', NULL, '2027-06-25', 8.0, 3),
(N'FOUNDER', N'OPS', N'Mon 28 Jun: Weekly plan and money review', N'Weekly plan; sprint planning (alternate weeks); bank and ERP money review: record bank transactions, check cash against the ₹35,000 monthly budget.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-28', 8.0, 2),
(N'QA', N'OPS', N'Mon 28 Jun: Load the week''s intern tasks and sprint test plan', N'Check this week''s intern tasks in the ERP; sprint planning; write the test plan for the sprint.

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-28', 8.0, 2),
(N'FOUNDER', N'OPS', N'Tue 29 Jun: Development and clinic visits', N'Development (morning). 2 to 3 clinic visits (afternoon); log each lead and demo in the ERP CRM.

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-29', 8.0, 2),
(N'QA', N'OPS', N'Tue 29 Jun: Intern stand-up, testing and bug triage', N'Intern stand-up at 10:00; testing; bug triage by severity (critical, major, minor).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-29', 8.0, 2),
(N'FOUNDER', N'OPS', N'Wed 30 Jun: Development and LinkedIn outreach', N'Development (morning). LinkedIn post and lead follow-ups (afternoon).

Daily: founder and QA sync at 18:00 (15 min).

This month''s focus (June 2027): Second paid customer; AMS demo to 2 departments or partners; plan next 6 months and hiring

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-30', 8.0, 2),
(N'QA', N'OPS', N'Wed 30 Jun: Testing, automation and intern one-on-ones', N'Testing; automation work; one-on-one with each intern (notes in the ERP).

Daily: intern stand-up at 10:00 and founder sync at 18:00; approve timesheets by 19:00.

This month''s focus (June 2027): AMS demo testing; full regression on live products; interns'' final reviews

Month checkpoint: AMS demo ready; next half-year plan approved', NULL, '2027-06-30', 8.0, 2),
(N'FOUNDER', N'OPS', N'Week 1: offer letters, NDAs, laptops, accounts and ERP logins for both interns', N'Offer letters and NDAs signed, laptops and accounts ready, ERP logins, code of conduct and leave policy shared.', NULL, '2027-01-08', 2.0, 3),
(N'FOUNDER', N'OPS', N'Apply for DPIIT Startup India recognition, Udyam and GeM seller registration', N'Apply for DPIIT recognition and Udyam (MSME) registration; register on GeM using the GSTIN.', NULL, '2027-01-29', 2.0, 3),
(N'FOUNDER', N'OPS', N'Apply to the Startup India Seed Fund and Telangana startup programmes', N'Apply to the Startup India Seed Fund and Telangana startup programmes', NULL, '2027-01-29', 2.0, 3),
(N'FOUNDER', N'OPS', N'Website with product pages and demo form; LinkedIn page; Google Business Profile', N'Website with product pages and demo form; LinkedIn page; Google Business Profile', NULL, '2027-01-29', 2.0, 3),
(N'FOUNDER', N'OPS', N'Decide share capital or director loan for the ₹2 lakh top-up', N'Record it with a board resolution and keep the bank proof.', NULL, '2027-01-31', 2.0, 3),
(N'FOUNDER', N'OPS', N'Pick a pay-per-filing tax practitioner for GST returns', N'Pick a pay-per-filing tax practitioner for GST returns', NULL, '2027-01-31', 2.0, 3),
(N'FOUNDER', N'OPS', N'Lists of 100 target clinics and 30 optical stores in the CRM', N'Lists of 100 target clinics and 30 optical stores in the CRM', NULL, '2027-02-26', 2.0, 3),
(N'FOUNDER', N'OPS', N'First written feedback for each intern', N'First written feedback for each intern', NULL, '2027-02-05', 2.0, 3),
(N'FOUNDER', N'OPS', N'Mid-term reviews for interns; founders role and workload review', N'Mid-term reviews for interns; founders role and workload review', NULL, '2027-04-02', 2.0, 3),
(N'FOUNDER', N'OPS', N'Close FY 2026-27 books in the ERP', N'Close FY 2026-27 books in the ERP', NULL, '2027-04-30', 2.0, 3),
(N'FOUNDER', N'OPS', N'Final intern reviews, certificates and full-time offer decision', N'Final intern reviews, certificates and full-time offer decision', NULL, '2027-06-30', 2.0, 3),
(N'QA', N'OPS', N'Set up bug tracker with severity levels and the QA-owned test environment', N'Set up bug tracker with severity levels and the QA-owned test environment', NULL, '2027-01-08', 2.0, 3),
(N'QA', N'OPS', N'Write SOPs for timesheets and releases; test plan and release notes templates', N'Write SOPs for timesheets and releases; test plan and release notes templates', NULL, '2027-01-15', 2.0, 3),
(N'QA', N'OPS', N'Regression checklist for CareConnect; record demo videos', N'Regression checklist for CareConnect; record demo videos', NULL, '2027-02-26', 2.0, 3),
(N'QA', N'OPS', N'Automated regression tests: login, registration and billing flows', N'Automated regression tests: login, registration and billing flows', NULL, '2027-03-31', 2.0, 3),
(N'FOUNDER', N'OPS', N'Reconcile the bank statement and close December 2026 books by the 7th', N'Record every bank transaction in the ERP and reconcile with the bank statement.', NULL, '2027-01-07', 2.0, 3),
(N'FOUNDER', N'OPS', N'Reconcile the bank statement and close January 2027 books by the 7th', N'Record every bank transaction in the ERP and reconcile with the bank statement.', NULL, '2027-02-05', 2.0, 3),
(N'FOUNDER', N'OPS', N'Pay January intern stipends by the 5th and record them in the ERP', N'Two interns at ₹10,000 a month each; payroll run approved by a second person.', NULL, '2027-02-05', 2.0, 3),
(N'FOUNDER', N'OPS', N'Reconcile the bank statement and close February 2027 books by the 7th', N'Record every bank transaction in the ERP and reconcile with the bank statement.', NULL, '2027-03-05', 2.0, 3),
(N'FOUNDER', N'OPS', N'Pay February intern stipends by the 5th and record them in the ERP', N'Two interns at ₹10,000 a month each; payroll run approved by a second person.', NULL, '2027-03-05', 2.0, 3),
(N'FOUNDER', N'OPS', N'Reconcile the bank statement and close March 2027 books by the 7th', N'Record every bank transaction in the ERP and reconcile with the bank statement.', NULL, '2027-04-06', 2.0, 3),
(N'FOUNDER', N'OPS', N'Pay March intern stipends by the 5th and record them in the ERP', N'Two interns at ₹10,000 a month each; payroll run approved by a second person.', NULL, '2027-04-02', 2.0, 3),
(N'FOUNDER', N'OPS', N'Reconcile the bank statement and close April 2027 books by the 7th', N'Record every bank transaction in the ERP and reconcile with the bank statement.', NULL, '2027-05-07', 2.0, 3),
(N'FOUNDER', N'OPS', N'Pay April intern stipends by the 5th and record them in the ERP', N'Two interns at ₹10,000 a month each; payroll run approved by a second person.', NULL, '2027-05-05', 2.0, 3),
(N'FOUNDER', N'OPS', N'Reconcile the bank statement and close May 2027 books by the 7th', N'Record every bank transaction in the ERP and reconcile with the bank statement.', NULL, '2027-06-07', 2.0, 3),
(N'FOUNDER', N'OPS', N'Pay May intern stipends by the 5th and record them in the ERP', N'Two interns at ₹10,000 a month each; payroll run approved by a second person.', NULL, '2027-06-04', 2.0, 3);

BEGIN TRANSACTION;

/* ---------- company ---------- */
DECLARE @CompanyId bigint = (SELECT TOP 1 Id FROM Organization.Companies ORDER BY Id);
IF @CompanyId IS NULL THROW 50001, 'No company found. Finish the ERP setup wizard first.', 1;

/* ---------- people ---------- */
DECLARE @Founder bigint = (SELECT TOP 1 Id FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND FirstName = @FounderFirstName ORDER BY Id);
IF @Founder IS NULL SET @Founder = (SELECT TOP 1 Id FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND EmploymentType = 1 ORDER BY Id);
IF @Founder IS NULL THROW 50002, 'Founder employee not found. Check @FounderFirstName.', 1;

DECLARE @Qa bigint = (SELECT TOP 1 Id FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND @QaFirstName IS NOT NULL AND FirstName = @QaFirstName ORDER BY Id);
IF @Qa IS NULL SET @Qa = (SELECT TOP 1 Id FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND EmploymentType = 1 AND Id <> @Founder ORDER BY Id);
IF @Qa IS NULL THROW 50003, 'QA manager not found. Add the second founder under HR > Employees (type Founder) or set @QaFirstName.', 1;

/* employee codes come from the ERP's numbering table (prefix ARS) */
IF NOT EXISTS (SELECT 1 FROM Platform.NumberSequences WHERE CompanyId = @CompanyId AND Prefix = N'ARS' AND [Year] = 0)
    INSERT Platform.NumberSequences (CompanyId, Prefix, [Year], [Next])
    SELECT @CompanyId, N'ARS', 0, ISNULL(MAX(TRY_CAST(SUBSTRING(EmployeeCode, 5, 10) AS int)), 0) + 1 FROM HR.Employees WHERE CompanyId = @CompanyId AND EmployeeCode LIKE N'ARS-%';

DECLARE @Interns TABLE (Person varchar(10), FirstName nvarchar(100), Joining date);
INSERT @Interns VALUES ('INTERN1', @Intern1FirstName, '2027-01-04'), ('INTERN2', @Intern2FirstName, '2027-01-06');
DECLARE @p varchar(10), @fn nvarchar(100), @jd date, @n int;
DECLARE c CURSOR LOCAL FAST_FORWARD FOR SELECT Person, FirstName, Joining FROM @Interns;
OPEN c; FETCH NEXT FROM c INTO @p, @fn, @jd;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND FirstName = @fn)
    BEGIN
        UPDATE Platform.NumberSequences SET @n = [Next], [Next] = [Next] + 1 WHERE CompanyId = @CompanyId AND Prefix = N'ARS' AND [Year] = 0;
        INSERT HR.Employees (EmployeeCode, FirstName, EmploymentType, EmploymentStatus, JoiningDate, CostRatePerHour, CreatedBy, CreatedAtUtc, CompanyId, IsDeleted)
        VALUES (N'ARS-' + RIGHT(N'0000' + CAST(@n AS nvarchar(10)), 4), @fn, 3 /*Intern*/, 2 /*Onboarding*/, @jd, 0, @By, @Now, @CompanyId, 0);
        PRINT N'Created employee ' + @fn;
    END
    FETCH NEXT FROM c INTO @p, @fn, @jd;
END
CLOSE c; DEALLOCATE c;

DECLARE @People TABLE (Person varchar(10) PRIMARY KEY, EmployeeId bigint NOT NULL, ReporterId bigint NOT NULL);
INSERT @People VALUES ('FOUNDER', @Founder, @Founder), ('QA', @Qa, @Founder),
    ('INTERN1', (SELECT TOP 1 Id FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND FirstName = @Intern1FirstName ORDER BY Id), @Qa),
    ('INTERN2', (SELECT TOP 1 Id FROM HR.Employees WHERE CompanyId = @CompanyId AND IsDeleted = 0 AND FirstName = @Intern2FirstName ORDER BY Id), @Qa);

/* ---------- projects (created only if missing) ---------- */
DECLARE @Projects TABLE (Code nvarchar(20), Name nvarchar(200), Category int, Descr nvarchar(400));
INSERT @Projects VALUES
  (N'CC',  N'CareConnect',           1, N'Healthcare integration product.'),
  (N'VC',  N'VisionCare',            1, N'Eye-care platform.'),
  (N'AMS', N'Government AMS',        1, N'Government asset and advertisement management system.'),
  (N'OPS', N'Company operations',    3, N'Founder and QA manager work: sales, money, compliance, team and quality.');
INSERT Projects.Projects (Code, Name, Description, Category, ProjectManagerId, StartDate, ExpectedEndDate, Status, Priority, Methodology, CreatedBy, CreatedAtUtc, CompanyId, IsDeleted)
SELECT p.Code, p.Name, p.Descr, p.Category, @Founder, '2027-01-04', '2027-07-05', 2 /*Active*/, 3 /*High*/, CASE WHEN p.Code = N'OPS' THEN 2 ELSE 1 END, @By, @Now, @CompanyId, 0
FROM @Projects p
WHERE NOT EXISTS (SELECT 1 FROM Projects.Projects x WHERE x.CompanyId = @CompanyId AND x.IsDeleted = 0 AND x.Code = p.Code);

/* ---------- project members (added only if missing) ---------- */
DECLARE @Members TABLE (Code nvarchar(20), Person varchar(10), Role int, FromDate date);
INSERT @Members VALUES
  (N'OPS', 'FOUNDER', 1, '2027-01-04'), (N'OPS', 'QA', 4, '2027-01-04'),
  (N'CC', 'QA', 4, '2027-01-04'), (N'VC', 'QA', 4, '2027-01-04'), (N'AMS', 'QA', 4, '2027-01-04'),
  (N'CC', 'INTERN1', 6, '2027-01-04'), (N'AMS', 'INTERN1', 6, '2027-05-01'),
  (N'VC', 'INTERN2', 6, '2027-01-06'), (N'AMS', 'INTERN2', 6, '2027-05-01');
INSERT Projects.ProjectMembers (ProjectId, EmployeeId, Role, AllocationPercent, FromDate, Billable, CreatedBy, CreatedAtUtc, CompanyId, IsDeleted)
SELECT pr.Id, pe.EmployeeId, m.Role, 100, m.FromDate, 0, @By, @Now, @CompanyId, 0
FROM @Members m
JOIN @People pe ON pe.Person = m.Person
JOIN Projects.Projects pr ON pr.CompanyId = @CompanyId AND pr.IsDeleted = 0 AND pr.Code = m.Code
WHERE NOT EXISTS (SELECT 1 FROM Projects.ProjectMembers x WHERE x.CompanyId = @CompanyId AND x.IsDeleted = 0 AND x.ProjectId = pr.Id AND x.EmployeeId = pe.EmployeeId);

/* ---------- tasks ---------- */
IF OBJECT_ID('tempdb..#New') IS NOT NULL DROP TABLE #New;
SELECT pl.*, pr.Id AS ProjectId, pr.Code AS Prefix, pe.EmployeeId, pe.ReporterId,
       ROW_NUMBER() OVER (PARTITION BY pr.Code ORDER BY pl.TaskDate, pl.Seq) AS RowInProject
INTO #New
FROM #Plan pl
JOIN @People pe ON pe.Person = pl.Person
JOIN Projects.Projects pr ON pr.CompanyId = @CompanyId AND pr.IsDeleted = 0 AND pr.Code = pl.ProjectCode
WHERE NOT EXISTS (SELECT 1 FROM Projects.WorkItems w WHERE w.CompanyId = @CompanyId AND w.IsDeleted = 0
                  AND w.ProjectId = pr.Id AND w.AssigneeId = pe.EmployeeId AND w.Title = pl.Title AND w.DueDate = pl.TaskDate);

/* task keys (CC-001, OPS-001, ...) continue the ERP's own numbering */
INSERT Platform.NumberSequences (CompanyId, Prefix, [Year], [Next])
SELECT DISTINCT @CompanyId, n.Prefix, 0, 1 FROM #New n
WHERE NOT EXISTS (SELECT 1 FROM Platform.NumberSequences s WHERE s.CompanyId = @CompanyId AND s.Prefix = n.Prefix AND s.[Year] = 0);
-- never reuse a key that already exists
UPDATE s SET [Next] = x.NextFree
FROM Platform.NumberSequences s
CROSS APPLY (SELECT ISNULL(MAX(v.Num), 0) + 1 AS NextFree
             FROM (SELECT TRY_CAST(SUBSTRING(w.[Key], LEN(s.Prefix) + 2, 20) AS int) AS Num
                   FROM Projects.WorkItems w WHERE w.CompanyId = @CompanyId AND w.[Key] LIKE s.Prefix + N'-%') v) x
WHERE s.CompanyId = @CompanyId AND s.[Year] = 0 AND s.Prefix IN (SELECT Prefix FROM #New) AND x.NextFree > s.[Next];

INSERT Projects.WorkItems ([Key], ProjectId, Type, Title, Description, AcceptanceCriteria, AssigneeId, ReporterId, StartDate, DueDate,
                           Priority, Status, EstimatedHours, ActualHours, ReviewStatus, CreatedBy, CreatedAtUtc, CompanyId, IsDeleted)
SELECT n.Prefix + N'-' + CASE WHEN k.Num < 1000 THEN RIGHT(N'00' + CAST(k.Num AS nvarchar(10)), 3) ELSE CAST(k.Num AS nvarchar(10)) END,
       n.ProjectId, 4 /*Task*/, n.Title, n.Description, NULLIF(n.AcceptanceCriteria, N''), n.EmployeeId, n.ReporterId, n.TaskDate, n.TaskDate,
       n.Priority, 2 /*Assigned*/, n.EstimatedHours, 0, 0, @By, @Now, @CompanyId, 0
FROM #New n
JOIN Platform.NumberSequences s ON s.CompanyId = @CompanyId AND s.Prefix = n.Prefix AND s.[Year] = 0
CROSS APPLY (SELECT s.[Next] + n.RowInProject - 1 AS Num) k;

UPDATE s SET [Next] = s.[Next] + c.Cnt
FROM Platform.NumberSequences s
JOIN (SELECT Prefix, COUNT(*) AS Cnt FROM #New GROUP BY Prefix) c ON c.Prefix = s.Prefix
WHERE s.CompanyId = @CompanyId AND s.[Year] = 0;

COMMIT TRANSACTION;

SELECT pe.Person, e.FirstName + ISNULL(N' ' + e.LastName, N'') AS Name, n.Prefix AS Project, COUNT(*) AS TasksInserted
FROM #New n JOIN @People pe ON pe.Person = n.Person JOIN HR.Employees e ON e.Id = pe.EmployeeId
GROUP BY pe.Person, e.FirstName, e.LastName, n.Prefix ORDER BY pe.Person, n.Prefix;
