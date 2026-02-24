# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["simplebank.slnx", "."]
COPY ["src/SimpleBank.Api/SimpleBank.Api.csproj", "src/SimpleBank.Api/"]
COPY ["src/SimpleBank.Infrastructure/SimpleBank.Infrastructure.csproj", "src/SimpleBank.Infrastructure/"]
COPY ["src/SimpleBank.Domain/SimpleBank.Domain.csproj", "src/SimpleBank.Domain/"]
COPY ["src/SimpleBank.Tests/SimpleBank.Tests.csproj", "src/SimpleBank.Tests/"]

RUN dotnet restore "src/SimpleBank.Api/SimpleBank.Api.csproj" && \
    dotnet restore "src/SimpleBank.Tests/SimpleBank.Tests.csproj"

COPY src/ src/

RUN dotnet build "src/SimpleBank.Api/SimpleBank.Api.csproj" -c Release -o /app/build

RUN dotnet build "src/SimpleBank.Tests/SimpleBank.Tests.csproj" -c Release && \
    dotnet test "src/SimpleBank.Tests/SimpleBank.Tests.csproj" -c Release --no-build --verbosity normal

# Publish stage
FROM build AS publish
RUN dotnet publish "src/SimpleBank.Api/SimpleBank.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SimpleBank.Api.dll"]
