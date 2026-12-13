# Build context is the repository root.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first so the restore layer is cached until dependencies change.
COPY DentalRes.Model/DentalRes.Model.csproj DentalRes.Model/
COPY DentalRes.Worker/DentalRes.Worker.csproj DentalRes.Worker/
RUN dotnet restore DentalRes.Worker/DentalRes.Worker.csproj

COPY DentalRes.Model/ DentalRes.Model/
COPY DentalRes.Worker/ DentalRes.Worker/
RUN dotnet publish DentalRes.Worker/DentalRes.Worker.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "DentalRes.Worker.dll"]
