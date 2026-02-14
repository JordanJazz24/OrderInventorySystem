# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/Services/Order.API/Order.API.csproj", "src/Services/Order.API/"]
COPY ["src/Services/Product.API/Product.API.csproj", "src/Services/Product.API/"]

# Restore dependencies
ARG PROJECT_NAME
RUN dotnet restore "src/Services/${PROJECT_NAME}/${PROJECT_NAME}.csproj"

# Copy all source code
COPY . .

# Build and publish the specific project
WORKDIR "/src/src/Services/${PROJECT_NAME}"
RUN dotnet build "${PROJECT_NAME}.csproj" -c Release -o /app/build
RUN dotnet publish "${PROJECT_NAME}.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Create non-root user for security
RUN groupadd -r appuser && useradd -r -g appuser appuser

# Copy published output from build stage
COPY --from=build /app/publish .

# Change ownership to non-root user
RUN chown -R appuser:appuser /app
USER appuser

# Expose port
EXPOSE 8080

# Set environment variable
ENV ASPNETCORE_URLS=http://+:8080

# Entry point
ARG PROJECT_NAME
ENV PROJECT_DLL="${PROJECT_NAME}.dll"
ENTRYPOINT dotnet $PROJECT_DLL
