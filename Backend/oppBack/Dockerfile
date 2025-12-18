# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY ["Diagramma Ganta.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o out

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Копируем сборку
COPY --from=build /app/out .

# Слушать HTTP на всех интерфейсах
ENV ASPNETCORE_URLS=http://+:5000

# Запуск приложения
ENTRYPOINT ["dotnet", "Diagramma Ganta.dll"]
