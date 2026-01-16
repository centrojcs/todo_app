# Consulte https://aka.ms/customizecontainer para aprender a personalizar su contenedor.

# --- ETAPA BASE ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
# Importante: Definimos el usuario pero aún no lo activamos para poder crear carpetas como root
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# --- ETAPA DE COMPILACIÓN (BUILD) ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copia de los archivos de proyecto (csproj) para aprovechar la caché de capas
COPY ["TodoApp.API/TodoApp.API.csproj", "TodoApp.API/"]
COPY ["TodoApp.Application/TodoApp.Application.csproj", "TodoApp.Application/"]
COPY ["TodoApp.Domain/TodoApp.Rules.csproj", "TodoApp.Domain/"]
COPY ["TodoApp.DTO/TodoApp.DTO.csproj", "TodoApp.DTO/"]
COPY ["TodoApp.Infrastructure/TodoApp.Infrastructure.csproj", "TodoApp.Infrastructure/"]

# Restaurar dependencias
RUN dotnet restore "./TodoApp.API/TodoApp.API.csproj"

# Copiar el resto del código fuente
COPY . .
WORKDIR "/src/TodoApp.API"
RUN dotnet build "./TodoApp.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# --- ETAPA DE PUBLICACIÓN ---
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TodoApp.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# --- ETAPA FINAL ---
FROM base AS final
WORKDIR /app

# 1. Copiamos la aplicación publicada
COPY --from=publish /app/publish .

# 2. CONFIGURACIÓN PARA SQLITE (CRÍTICO)
# Cambiamos temporalmente a root para crear la carpeta de datos y dar permisos
USER root
RUN mkdir -p /app/data
# Asignamos la propiedad de la carpeta al usuario de la app ($APP_UID es una variable de entorno de las imágenes .NET)
RUN chown -R $APP_UID:$APP_UID /app/data

# 3. Volvemos al usuario seguro para ejecutar la app
USER $APP_UID

ENTRYPOINT ["dotnet", "TodoApp.API.dll"]