FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY FileAnalysis/FileAnalysis.csproj FileAnalysis/
RUN dotnet restore FileAnalysis/FileAnalysis.csproj

COPY FileAnalysis/ FileAnalysis/
RUN dotnet publish FileAnalysis/FileAnalysis.csproj --configuration Release --output /app/publish --no-restore


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "FileAnalysis.dll"]
