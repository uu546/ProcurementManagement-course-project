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

RUN apt-get update \
    && apt-get install -y --no-install-recommends libomp5 \
    && ln -s /usr/lib/x86_64-linux-gnu/libomp.so.5 /usr/lib/x86_64-linux-gnu/libiomp5.so \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /src/publish .

ENV ASPNETCORE_HTTP_PORTS=5001
EXPOSE 5001

ENTRYPOINT ["dotnet", "ProcurementManagementWeb.Api.dll"]