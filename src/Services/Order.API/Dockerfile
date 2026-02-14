# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["src/Services/Order.API/Order.API.csproj", "src/Services/Order.API/"]
RUN dotnet restore "src/Services/Order.API/Order.API.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/src/Services/Order.API"
RUN dotnet build "Order.API.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "Order.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Order.API.dll"]
