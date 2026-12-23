FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY src/Workora.Api/Workora.Api.csproj src/Workora.Api/
COPY src/Workora.Application/Workora.Application.csproj src/Workora.Application/
COPY src/Workora.Domain/Workora.Domain.csproj src/Workora.Domain/
COPY src/Workora.Infrastructure/Workora.Infrastructure.csproj src/Workora.Infrastructure/
COPY src/Workora.Web/Workora.Web.csproj src/Workora.Web/
RUN dotnet restore src/Workora.Api/Workora.Api.csproj
COPY src/ src/
RUN dotnet publish src/Workora.Api/Workora.Api.csproj -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Workora.Api.dll"]
