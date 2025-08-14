# Use the official .NET SDK image for building the app
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-env

# Set working directory
WORKDIR /app

# Copy all project files
COPY . .

# Restore dependencies for all projects
RUN dotnet restore TaskManager.API/TaskManager.API.csproj

# Build the application
RUN dotnet build TaskManager.API/TaskManager.API.csproj -c Release --no-restore

# Publish the application
RUN dotnet publish TaskManager.API/TaskManager.API.csproj -c Release -o out --no-restore

# Use the official .NET runtime image for running the app
FROM mcr.microsoft.com/dotnet/aspnet:9.0

# Set working directory
WORKDIR /app

# Copy published app from build stage
COPY --from=build-env /app/out .

# Expose port 80
EXPOSE 80

# Set environment variable for ASP.NET Core
ENV ASPNETCORE_URLS=http://+:80

# Define entry point
ENTRYPOINT ["dotnet", "TaskManager.API.dll"]