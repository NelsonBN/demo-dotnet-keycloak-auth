FROM mcr.microsoft.com/dotnet/aspnet:10.0.5 AS base-env

WORKDIR /app
EXPOSE 8080
USER app


FROM mcr.microsoft.com/dotnet/sdk:10.0.201 AS build-env

WORKDIR /src

COPY ./src/Demo.Api/*.csproj ./

# Restore nuget packages
RUN dotnet restore ./*.csproj --runtime linux-musl-x64

# Copy all the source code and build
COPY ./src/Demo.Api/ ./

# Build and publish the application. Used the "--no-restore" and "--no-build" to benefit the layer caches
RUN dotnet build -c Release ./*.csproj --runtime linux-musl-x64

# We can use `--runtime linux-musl-x64` or `-r $(dotnet --info | grep RID | cut -b 7- | tr -d ' ')` to get the runtime identifier
RUN dotnet publish ./*.csproj \
    -c Release \
    --runtime linux-musl-x64 \
    --no-build \
    --no-restore \
    -o /publish


FROM base-env AS run-env

COPY --from=build-env /publish .

ENTRYPOINT ["dotnet", "Demo.Api.dll"]
