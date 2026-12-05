FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY src/CupcakeStore/CupcakeStore.csproj src/CupcakeStore/
RUN dotnet restore src/CupcakeStore/CupcakeStore.csproj
COPY src/CupcakeStore/ src/CupcakeStore/
RUN dotnet publish src/CupcakeStore/CupcakeStore.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /out .
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080} dotnet CupcakeStore.dll"]
