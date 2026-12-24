FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY OrderService/OrderService/OrderService.csproj OrderService/OrderService/
COPY Contracts/payments/v1/payment_commands.proto Contracts/payments/v1/
RUN dotnet restore OrderService/OrderService/OrderService.csproj
COPY OrderService/ OrderService/
COPY Contracts/ Contracts/
RUN dotnet publish OrderService/OrderService/OrderService.csproj -c Release -o /app/publish --no-restore

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OrderService.dll"]
