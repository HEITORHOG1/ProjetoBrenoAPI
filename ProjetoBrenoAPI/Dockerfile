FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["ProjetoBrenoAPI/ProjetoBrenoAPI.csproj", "ProjetoBrenoAPI/"]
RUN dotnet restore "ProjetoBrenoAPI/ProjetoBrenoAPI.csproj"
COPY . .
WORKDIR "/src/ProjetoBrenoAPI"
RUN dotnet publish "ProjetoBrenoAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Development
ENTRYPOINT ["dotnet", "ProjetoBrenoAPI.dll"]
