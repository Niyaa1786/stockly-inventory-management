FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Stocky.Api/Stocky.Api.csproj Stockly.Api/
COPY Stocky.Api/Stocky.Application.csproj Stockly.Application/
COPY Stocky.Api/Stocky.Infrastructure.csproj Stockly.Infrastructure/
COPY Stocky.Api/Stocky.Domain.csproj Stockly.Domain/
RUN dotnet restore "Stockyly.Api/Stockly.Api.csproj"

COPY . .
RUN dotnet publish "Stockly.Api/Stockly.Api.csproj" -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT [ "dotnet", "Stockly.Api.dll" ]