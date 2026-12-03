-- Optional one-time local creation. On MonsterASP, provision the database through the provider panel.
IF DB_ID(N'StudentRecordsManagement_Dev') IS NULL
BEGIN
    CREATE DATABASE StudentRecordsManagement_Dev;
END;
GO
