# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["src/Web/EliteAI.Web.MVC/EliteAI.Web.MVC.csproj", "src/Web/EliteAI.Web.MVC/"]
RUN dotnet restore "src/Web/EliteAI.Web.MVC/EliteAI.Web.MVC.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/src/Web/EliteAI.Web.MVC"
RUN dotnet build "EliteAI.Web.MVC.csproj" -c Release -o /app/build

# Publish Stage
FROM build AS publish
RUN dotnet publish "EliteAI.Web.MVC.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EliteAI.Web.MVC.dll"]
