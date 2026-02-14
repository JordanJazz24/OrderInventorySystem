# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["src/Services/Product.API/Product.API.csproj", "src/Services/Product.API/"]
RUN dotnet restore "src/Services/Product.API/Product.API.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/src/Services/Product.API"
RUN dotnet build "Product.API.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "Product.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Product.API.dll"]
