# The build stage always runs on the build host's native CPU ($BUILDPLATFORM), so
# `dotnet restore/publish` never runs under x86 emulation (it hangs under QEMU on
# Apple Silicon). The published output is portable, so the runtime stage can be any arch.
# (wrangler forces --platform linux/amd64 for the final image.)
# ---- Build stage ----
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore first for better layer caching
COPY MyApp/MyApp.csproj MyApp/
RUN dotnet restore MyApp/MyApp.csproj

COPY MyApp/ MyApp/
RUN dotnet publish MyApp/MyApp.csproj -c Release -o /app --no-restore

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .

# Must match defaultPort in src/index.ts
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "MyApp.dll"]
