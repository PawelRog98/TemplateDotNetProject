@ECHO OFF
SETLOCAL EnableDelayedExpansion
CLS

REM Run from the repository root so DotNetEnv picks up .env.
PUSH "%CD%"
CD /D "%~dp0.."
SET "migratorProject=src\TemplateDotNetProject.Migrator"

IF NOT EXIST ".env" IF NOT DEFINED SQL_CONN (
    ECHO No .env found and SQL_CONN is not set. 1>&2
    ECHO Copy .env.example to .env and configure SQL_CONN first. 1>&2
    PAUSE
    POPD
    EXIT /B 1
)

ECHO Choose option to run:
ECHO 1) Migration
ECHO 2) Rollback number of migrations
ECHO 3) Rollback all migrations

SET /P choice=Choose option (1-3): 

IF "%choice%"=="1" SET "command=migrate"
IF "%choice%"=="2" (
    SET /P rollbackQuantity=Set quantity of migrations to rollback: 
    IF "!rollbackQuantity!"=="" (
        ECHO Error: quantity is required. 1>&2
        PAUSE
        POPD
        EXIT /B 1
    )
    ECHO !rollbackQuantity!| FINDSTR /R /C:"^[0-9][0-9]*$" >NUL
    IF ERRORLEVEL 1 (
        ECHO Error: enter a positive number. 1>&2
        PAUSE
        POPD
        EXIT /B 1
    )
    SET "command=rollback !rollbackQuantity!"
)
IF "%choice%"=="3" SET "command=rollbackall"

IF NOT DEFINED command (
    ECHO Error: invalid option. 1>&2
    PAUSE
    POPD
    EXIT /B 1
)

ECHO Running: !command!

dotnet run --project "%migratorProject%" -- !command!
SET "exitCode=!ERRORLEVEL!"

POPD
PAUSE
EXIT /B !exitCode!
