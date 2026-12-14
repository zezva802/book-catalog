#---------------- stage 1: build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

#1) only project files => restore (cached until dependencies change)
COPY src/BookCatalog.Domain/BookCatalog.Domain.csproj               src/BookCatalog.Domain/
COPY src/BookCatalog.Application/BookCatalog.Application.csproj     src/BookCatalog.Application/
COPY src/BookCatalog.Infrastructure/BookCatalog.Infrastructure.csproj src/BookCatalog.Infrastructure/
COPY src/BookCatalog.Api/BookCatalog.Api.csproj                     src/BookCatalog.Api/
RUN dotnet restore src/BookCatalog.Api/BookCatalog.Api.csproj

#2) actual source => publish
COPY src/ src/
RUN dotnet publish src/BookCatalog.Api/BookCatalog.Api.csproj -c Release -o /app --no-restore


#--------------- stage: build the migration bundle -------------
FROM build AS migrator-build
COPY dotnet-tools.json .
RUN dotnet tool restore
RUN ConnectionStrings__BookCatalog="Server=design-time-only" \
    dotnet ef migrations bundle \
      --project src/BookCatalog.Infrastructure \
      --startup-project src/BookCatalog.Api \
      --configuration Release \
      -o /efbundle

#---------------- stage: migrator image -------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS migrator
WORKDIR /migrator
COPY --from=migrator-build /efbundle .
USER $APP_UID
ENTRYPOINT ["./efbundle"]

#--------------- stage 2: runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "BookCatalog.Api.dll"]