USE master;
GO

IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = 'retail_app')
    CREATE LOGIN retail_app WITH PASSWORD = '$(AppPassword)';
GO

USE RetailStore;
GO

CREATE USER retail_app FOR LOGIN retail_app;
ALTER ROLE db_datareader ADD MEMBER retail_app;
ALTER ROLE db_datawriter ADD MEMBER retail_app;
GRANT EXECUTE TO retail_app;
GO
