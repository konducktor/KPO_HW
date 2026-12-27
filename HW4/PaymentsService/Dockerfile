FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY PaymentsService/PaymentsService/PaymentsService.csproj PaymentsService/PaymentsService/
COPY Contracts/payments/v1/payment_commands.proto Contracts/payments/v1/
RUN dotnet restore PaymentsService/PaymentsService/PaymentsService.csproj
COPY PaymentsService/ PaymentsService/
COPY Contracts/ Contracts/
RUN dotnet publish PaymentsService/PaymentsService/PaymentsService.csproj -c Release -o /app/publish --no-restore

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PaymentsService.dll"]
