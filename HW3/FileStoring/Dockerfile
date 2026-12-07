FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY FileStoring/FileStoring.csproj FileStoring/
RUN dotnet restore FileStoring/FileStoring.csproj

COPY FileStoring/ FileStoring/
RUN dotnet publish FileStoring/FileStoring.csproj --configuration Release --output /app/publish --no-restore


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Нужна папка не root, в которую можно будет сохранять файлы
RUN mkdir -p /data/files && chown $APP_UID /data/files
ENV FileStorage__RootDirectory=/data/files

COPY --from=build /app/publish .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "FileStoring.dll"]
