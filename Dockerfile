# Build aşaması
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Proje dosyalarını kopyala ve restore et
COPY ["Ulgen.Api/Ulgen.Api.csproj", "Ulgen.Api/"]
COPY ["Ulgen.Core.Application/Ulgen.Core.Application.csproj", "Ulgen.Core.Application/"]
COPY ["Ulgen.Core.Domain/Ulgen.Core.Domain.csproj", "Ulgen.Core.Domain/"]
COPY ["Ulgen.Infra.Data/Ulgen.Infra.Data.csproj", "Ulgen.Infra.Data/"]

RUN dotnet restore "Ulgen.Api/Ulgen.Api.csproj"

# Tüm kodları kopyala ve yayınla
COPY . .
WORKDIR "/src/Ulgen.Api"
RUN dotnet publish "Ulgen.Api.csproj" -c Release -o /app/publish

# Runtime aşaması
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Ulgen.Api.dll"]