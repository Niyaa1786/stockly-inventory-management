FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Stockly.Api/Stockly.Api.csproj Stockly.Api/
COPY Stockly.Application/Stockly.Application.csproj Stockly.Application/
COPY Stockly.Infrastructure/Stockly.Infrastructure.csproj Stockly.Infrastructure/
COPY Stockly.Domain/Stockly.Domain.csproj Stockly.Domain/
RUN dotnet restore "Stockly.Api/Stockly.Api.csproj"

COPY . .
RUN dotnet publish "Stockly.Api/Stockly.Api.csproj" --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT [ "dotnet", "Stockly.Api.dll" ]