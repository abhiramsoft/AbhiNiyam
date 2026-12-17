/* Rename the existing AbhiNiyam database to Setu, keeping all data.
   Run once in SSMS (or sqlcmd) as a sysadmin, after stopping the Setu web app and API.
   Then point ConnectionStrings:Erp at Database=Setu (appsettings.json already does;
   update user-secrets or the Azure app setting if you set it there). */
USE master;
GO
IF DB_ID(N'AbhiNiyam') IS NOT NULL AND DB_ID(N'Setu') IS NULL
BEGIN
    ALTER DATABASE [AbhiNiyam] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;  -- closes open connections
    ALTER DATABASE [AbhiNiyam] MODIFY NAME = [Setu];
    ALTER DATABASE [Setu] SET MULTI_USER;
    PRINT 'Renamed AbhiNiyam to Setu.';
END
ELSE
    PRINT 'Nothing to do: AbhiNiyam is missing or Setu already exists.';
GO
