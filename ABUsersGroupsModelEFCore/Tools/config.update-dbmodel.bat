@echo off

rem load config secret
if not exist config.update-dbmodel-secret.bat exit
call config.update-dbmodel-secret.bat

rem Configuration string
set CONFIGSTRING=%CONFIGSTRINGSECRET%
rem Project path
set PROJECT=..\ABUsersGroupsModelEFCore.csproj
rem Set the database name
set DATABASE=usersgroups
rem Set the context name
set CONTEXT=%DATABASE%Context
rem Connectionstring name, as in appSettings App.Config section
set CONNECTIONSTRINGNAME=%DATABASE%ConnectionString
rem Additional scaffold parameters
set SCAFFOLDPARAMS=--no-pluralize --use-database-names --table ugp_groups --table ugp_groups2groups --table ugp_users --table ugp_users2groups --table ugp_usersextraattributes

rem Context dir
set CONTEXTDIR=Entity\Context
rem Models dir
set OUTPUTDIR=Entity\Models
rem Base context folder
set CONTEXTBASEDIR=..\Entity\Context
rem Additional code to insert after OnConfiguring
set ADDITIONALONCONFIGURINGCODE=
