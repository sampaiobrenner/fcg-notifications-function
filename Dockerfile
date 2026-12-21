FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY global.json nuget.config Directory.Build.props Directory.Build.targets Directory.Packages.props ./
COPY src/Fcg.Notifications.Domain/Fcg.Notifications.Domain.csproj src/Fcg.Notifications.Domain/
COPY src/Fcg.Notifications.Application/Fcg.Notifications.Application.csproj src/Fcg.Notifications.Application/
COPY src/Fcg.Notifications.Infrastructure/Fcg.Notifications.Infrastructure.csproj src/Fcg.Notifications.Infrastructure/
COPY src/Fcg.Notifications.Function/Fcg.Notifications.Function.csproj src/Fcg.Notifications.Function/
RUN dotnet restore src/Fcg.Notifications.Function/Fcg.Notifications.Function.csproj

COPY src/ src/
RUN dotnet publish src/Fcg.Notifications.Function/Fcg.Notifications.Function.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated10.0 AS runtime
ENV AzureWebJobsScriptRoot=/home/site/wwwroot \
    AzureFunctionsJobHost__Logging__Console__IsEnabled=true \
    AzureWebJobsSecretStorageType=files \
    ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish /home/site/wwwroot
USER $APP_UID
