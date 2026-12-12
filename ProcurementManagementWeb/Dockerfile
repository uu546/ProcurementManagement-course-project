FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

COPY ProcurementManagementWeb.Domain/ProcurementManagementWeb.Domain.csproj ProcurementManagementWeb.Domain/
COPY ProcurementManagementWeb.Application/ProcurementManagementWeb.Application.csproj ProcurementManagementWeb.Application/
COPY ProcurementManagementWeb.Infrastructure/ProcurementManagementWeb.Infrastructure.csproj ProcurementManagementWeb.Infrastructure/
COPY ProcurementManagementWeb.Api/ProcurementManagementWeb.Api.csproj ProcurementManagementWeb.Api/

RUN dotnet restore ProcurementManagementWeb.Api/ProcurementManagementWeb.Api.csproj

COPY . .

RUN dotnet publish ProcurementManagementWeb.Api/ProcurementManagementWeb.Api.csproj -c Release -o /src/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final

WORKDIR /app

COPY --from=build /src/publish .

ENV ASPNETCORE_HTTP_PORTS=5000
EXPOSE 5000

ENTRYPOINT ["dotnet", "ProcurementManagementWeb.Api.dll"]