# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

ARG BUILD_CONFIGURATION=Release

# Copy csproj and restore
COPY ["PlatformService.csproj", "."]
RUN dotnet restore "PlatformService.csproj"

# Copy the rest of the source
COPY . .
RUN dotnet build "PlatformService.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
RUN dotnet publish "PlatformService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Force the app to listen on port 80
ENV ASPNETCORE_URLS=http://+:80
ENV DOTNET_RUNNING_IN_CONTAINER=true
EXPOSE 80

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PlatformService.dll"]
