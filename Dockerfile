# Stage 1: Build
FROM ubuntu:22.04 AS builder
RUN apt-get update && apt-get install -y dotnet8 ca-certificates && rm -rf /var/lib/apt/lists/*

# Set the working directory for the build stage
WORKDIR /source

# Copy the project files (update these paths as needed for your folder structure)
COPY src/Libraries/Caching/*.csproj src/Libraries/Caching/
COPY src/Libraries/Core/*.csproj src/Libraries/Core/
COPY src/Libraries/Data/*.csproj src/Libraries/Data/
COPY src/Libraries/Data.Mongo/*.csproj src/Libraries/Data.Mongo/
COPY src/Libraries/Identity/*.csproj src/Libraries/Identity/
COPY src/Libraries/Models/*.csproj src/Libraries/Models/
COPY src/Libraries/GoogleGemini/*.csproj src/Libraries/GoogleGemini/
COPY src/Libraries/Services/*.csproj src/Libraries/Services/
COPY src/Libraries/Vision/*.csproj src/Libraries/Vision/
COPY src/Libraries/Agents/*.csproj src/Libraries/Agents/
COPY src/Presentations/WebApi/*.csproj src/Presentations/WebApi/

# Restore dependencies (ensure your csproj references are correct)
RUN dotnet restore src/Presentations/WebApi/WebApi.csproj

# Copy the rest of your source files
COPY src/Libraries/Caching/ src/Libraries/Caching/
COPY src/Libraries/Core/ src/Libraries/Core/
COPY src/Libraries/Data/ src/Libraries/Data/
COPY src/Libraries/Data.Mongo/ src/Libraries/Data.Mongo/
COPY src/Libraries/Identity/ src/Libraries/Identity/
COPY src/Libraries/Models/ src/Libraries/Models/
COPY src/Libraries/Services/ src/Libraries/Services/
COPY src/Libraries/Vision/ src/Libraries/Vision/
COPY src/Libraries/Agents/ src/Libraries/Agents/
COPY src/Libraries/GoogleGemini/ src/Libraries/GoogleGemini/
COPY src/Presentations/WebApi/ src/Presentations/WebApi/

# Build and publish your application
WORKDIR /source/src/Presentations/WebApi
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish WebApi.csproj -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Stage 2: Run
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=builder /app/publish .

# Define the entry point for the container
ENTRYPOINT ["dotnet", "WebApi.dll"]