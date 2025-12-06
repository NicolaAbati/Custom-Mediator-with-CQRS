# ============================
# STAGE 1 – BUILD
# ============================
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
# WORKDIR di partenza
WORKDIR /app

# Copia solution e progetti rispettando i percorsi reali
COPY CustomMediator.sln ./
COPY CustomMediator/ ./CustomMediator/
COPY CustomMediator.Mediator/ ./CustomMediator.Mediator/

# Restore pacchetti
RUN dotnet restore CustomMediator.sln

# Copia tutto il resto della solution
COPY . .

# Build in Release (compila entrambi i progetti)
RUN dotnet build CustomMediator.sln -c Release -o /app/build

# ============================
# STAGE 2 – PUBLISH
# ============================
RUN dotnet publish CustomMediator/CustomMediator.Api.csproj -c Release -o /app/publish --no-restore

# ============================
# STAGE 3 – RUNTIME
# ============================
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app

# Copia i binari pubblicati
COPY --from=build /app/publish .

# Espone la porta dell’API (modifica se necessario)
EXPOSE 7121

# Avvio dell’app
ENTRYPOINT ["dotnet", "CustomMediator.Api.dll"]
