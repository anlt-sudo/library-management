# Image backend cho dịch vụ api của docker-compose.yml (architecture.md §7).

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore riêng theo csproj để Docker cache lại khi chỉ sửa mã nguồn.
COPY src/Library.Api/Library.Api.csproj src/Library.Api/
RUN dotnet restore src/Library.Api/Library.Api.csproj

COPY src/ src/
RUN dotnet publish src/Library.Api/Library.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .

EXPOSE 5080
ENTRYPOINT ["dotnet", "Library.Api.dll"]
