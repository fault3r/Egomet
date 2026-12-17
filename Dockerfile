FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/Egomet.Api/Egomet.Api.csproj", "src/Egomet.Api/"]
COPY ["src/Egomet.Infrastructure/Egomet.Infrastructure.csproj", "src/Egomet.Infrastructure/"]
COPY ["src/Egomet.Application/Egomet.Application.csproj", "src/Egomet.Application/"]
COPY ["src/Egomet.Core/Egomet.Core.csproj", "src/Egomet.Core/"]
RUN dotnet restore "src/Egomet.Api/Egomet.Api.csproj"
COPY src/ ./src/
RUN dotnet publish "src/Egomet.Api/Egomet.Api.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "Egomet.Api.dll"]