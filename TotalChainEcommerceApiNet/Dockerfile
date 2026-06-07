# Dockerfile for the TotalChainEcommerceApiNet application

# Compilation stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Skip XML doc downloads to reduce restore time
ENV NUGET_XMLDOC_MODE=off

# Ensure TLS 1.2 and CA certificates are current
RUN apt-get update -o Acquire::http::Timeout=30 -o Acquire::https::Timeout=30 -o Acquire::Retries=3 -y && \
    apt-get install -y --no-install-recommends ca-certificates curl && \
    update-ca-certificates && \
    rm -rf /var/lib/apt/lists/*

# Copy NuGet.config, Directory.Build.props and csproj files to leverage Docker layer caching
COPY NuGet.config .
COPY TotalChainEcommerceApiNet.API/TotalChainEcommerceApiNet.API.csproj TotalChainEcommerceApiNet.API/
COPY TotalChainEcommerceApiNet.Application/TotalChainEcommerceApiNet.Application.csproj TotalChainEcommerceApiNet.Application/
COPY TotalChainEcommerceApiNet.Domain/TotalChainEcommerceApiNet.Domain.csproj TotalChainEcommerceApiNet.Domain/
COPY TotalChainEcommerceApiNet.Infrastructure/TotalChainEcommerceApiNet.Infrastructure.csproj TotalChainEcommerceApiNet.Infrastructure/
RUN dotnet restore TotalChainEcommerceApiNet.API/TotalChainEcommerceApiNet.API.csproj

# Copy all source code
COPY . .
WORKDIR /src/TotalChainEcommerceApiNet.API
RUN dotnet build TotalChainEcommerceApiNet.API.csproj -c Release -o /app/build

# Publication stage
FROM build AS publish
RUN dotnet publish TotalChainEcommerceApiNet.API.csproj -c Release -o /app/publish

# Final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Update packages to address vulnerabilities
USER root
RUN apt-get update -o Acquire::http::Timeout=30 -o Acquire::https::Timeout=30 -o Acquire::Retries=3 && apt-get upgrade -y && rm -rf /var/lib/apt/lists/*
USER app

COPY --from=publish /app/publish .

# Set environment variables
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 80
ENTRYPOINT ["dotnet", "TotalChainEcommerceApiNet.API.dll"]