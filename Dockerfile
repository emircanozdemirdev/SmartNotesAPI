FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["SmartNotesAPI.csproj", "./"]
RUN dotnet restore "SmartNotesAPI.csproj"
COPY . .
RUN dotnet publish "SmartNotesAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
RUN mkdir -p /data && chown app:app /data
COPY --from=build /app/publish .
USER app
ENTRYPOINT ["dotnet", "SmartNotesAPI.dll"]
