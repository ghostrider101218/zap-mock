FROM node:22-bookworm AS frontend
WORKDIR /src/frontend
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
RUN npx ng build --configuration production

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend
WORKDIR /src
COPY backend/Portal.Api/Portal.Api.csproj backend/Portal.Api/
RUN dotnet restore backend/Portal.Api/Portal.Api.csproj
COPY backend/Portal.Api/ backend/Portal.Api/
RUN dotnet publish backend/Portal.Api/Portal.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_ENVIRONMENT=Production
COPY --from=backend /app/publish .
COPY --from=frontend /src/frontend/dist/frontend/browser ./wwwroot
EXPOSE 8080
ENTRYPOINT ["dotnet", "Portal.Api.dll"]
