# Etapa de construcción
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copiar la solución y restaurar dependencias
COPY AuthService.slnx ./
COPY src/AuthService.Api/AuthService.Api.csproj src/AuthService.Api/
COPY src/AuthService.Application/AuthService.Application.csproj src/AuthService.Application/
COPY src/AuthService.Domain/AuthService.Domain.csproj src/AuthService.Domain/
COPY src/AuthService.Persistence/AuthService.Persistence.csproj src/AuthService.Persistence/

# Restaurar paquetes NuGet
RUN dotnet restore src/AuthService.Api/AuthService.Api.csproj

# Copiar el código fuente
COPY src/ src/

# Publicar la aplicación
WORKDIR /app/src/AuthService.Api
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Etapa de runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Exponer el puerto
EXPOSE 80
EXPOSE 443

# Variables de entorno por defecto
ENV ASPNETCORE_URLS=http://+:80
ENV DOTNET_RUNNING_IN_CONTAINER=true

# Ejecutar la API
ENTRYPOINT ["dotnet", "AuthService.Api.dll"]