# Build context is the repository root.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first so the restore layer is cached until dependencies change.
COPY DentalRes.Model/DentalRes.Model.csproj DentalRes.Model/
COPY DentalRes.Services/DentalRes.Services.csproj DentalRes.Services/
COPY DentalRes.WebAPI/DentalRes.WebAPI.csproj DentalRes.WebAPI/
RUN dotnet restore DentalRes.WebAPI/DentalRes.WebAPI.csproj

COPY DentalRes.Model/ DentalRes.Model/
COPY DentalRes.Services/ DentalRes.Services/
COPY DentalRes.WebAPI/ DentalRes.WebAPI/
RUN dotnet publish DentalRes.WebAPI/DentalRes.WebAPI.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "DentalRes.WebAPI.dll"]
