@echo off
:: Establece el título de la ventana de la consola
TITLE API en modo Desarrollo

:: Muestra un mensaje informativo
echo Iniciando la API en modo de desarrollo...

:: Define la variable de entorno y ejecuta la API
:: Define la variable de entorno para la cadena de conexión
 set ConnectionStrings__DefaultConnection=Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=Admin123
::set ConnectionStrings__DefaultConnection=Host=localhost;Port=5432;Database=zenithdb;Username=user;Password=password
set Jwt__Key=0UdNaN4t3qmIneWPxs3lyyknzSNcHG5v/q6ZerCXAldq/PFStDx+GUHMEf34lj5QlACoy1fl+fE1n4f+oBhh9g==
set PurposeToken__Key=E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855


set ASPNETCORE_ENVIRONMENT=Development
echo Aplicando migraciones de la base de datos...
dotnet ef database update --startup-project . --project ..\AuthCheck.Infrastructure
dotnet run

:: Mantiene la consola abierta al finalizar para ver cualquier mensaje
pause