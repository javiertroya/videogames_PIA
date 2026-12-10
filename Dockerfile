FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .
RUN dotnet publish src/RA1.Api/RA1.Api.csproj -c Release -o /app/api
RUN dotnet publish src/RA1.McpServer/RA1.McpServer.csproj -c Release -o /app/mcp

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/api ./
COPY --from=build /app/mcp ./mcp
COPY data ./data

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Development
ENV Importacion__RutaCsv=/app/data/PS4_GamesSales.csv
ENV Persistencia__RutaXmlMemoria=/app/data/memoria.xml
ENV Mcp__RutaServidor=/app/mcp/RA1.McpServer
EXPOSE 8080

ENTRYPOINT ["dotnet", "RA1.Api.dll"]
