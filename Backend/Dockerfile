FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
ENV DOTNET_SYSTEM_NET_DISABLEIPV6=1
COPY src/ECommerce.Api/ECommerce.Api.csproj src/ECommerce.Api/
COPY src/ECommerce.Application/ECommerce.Application.csproj src/ECommerce.Application/
COPY src/ECommerce.Domain/ECommerce.Domain.csproj src/ECommerce.Domain/
COPY src/ECommerce.Infrastructure/ECommerce.Infrastructure.csproj src/ECommerce.Infrastructure/
RUN dotnet restore src/ECommerce.Api/ECommerce.Api.csproj
COPY . .
RUN dotnet publish src/ECommerce.Api/ECommerce.Api.csproj -c Release -o /app/publish /p:UseAppHost=false --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
RUN apt-get update && apt-get install -y --no-install-recommends libgssapi-krb5-2 && rm -rf /var/lib/apt/lists/*
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
COPY --from=build /app/publish/wwwroot/images /app/default-images
ENTRYPOINT ["sh", "-c", "cp -a --update=none /app/default-images/. /app/wwwroot/images/ && exec dotnet ECommerce.Api.dll"]