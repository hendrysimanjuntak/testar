# ======================
# Base Image: ASP.NET Runtime
# ======================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

# avoid tzdata prompts
ENV DEBIAN_FRONTEND=noninteractive

# Install timezone + PDF libs (with your package names)
RUN apt-get update \
 && apt-get install -y --no-install-recommends \
      tzdata \
      wget \
      ca-certificates \
      libgdiplus \
      libpng16-16 \
      libxrender1 \
      libfontconfig1 \
      libfreetype6 \
      libx11-6 \
      libssl3 \
      zlib1g \
 && ln -fs /usr/share/zoneinfo/$TZ /etc/localtime \
 && dpkg-reconfigure --frontend noninteractive tzdata \
 \
 # Ambil .deb libjpeg8-empty + libjpeg-turbo8
 && wget -q -O /tmp/libjpeg8-empty.deb \
      http://archive.ubuntu.com/ubuntu/pool/main/libj/libjpeg8-empty/libjpeg8_8c-2ubuntu11_amd64.deb \
 && wget -q -O /tmp/libjpeg-turbo8.deb \
      http://archive.ubuntu.com/ubuntu/pool/main/libj/libjpeg-turbo/libjpeg-turbo8_2.1.5-2ubuntu2_amd64.deb \
 \
 # Install dan bersihkan
 && dpkg -i /tmp/libjpeg-turbo8.deb /tmp/libjpeg8-empty.deb \
 && rm -rf /tmp/libjpeg*.deb /var/lib/apt/lists/*

ENV TZ=Asia/Jakarta

# Set default port for Kestrel
ARG PORT=8000
ENV ASPNETCORE_HTTP_PORTS=${PORT}

COPY src/ARSystem.Web/libwkhtmltox/linux /app/libwkhtmltox/linux
ENV LD_LIBRARY_PATH=/app/libwkhtmltox/linux

WORKDIR /app
EXPOSE ${PORT}

# ======================
# Build Image: .NET SDK
# ======================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ENV DEBIAN_FRONTEND=noninteractive

ARG PROJECT_PATH
ARG BUILD_CONFIGURATION=Release

WORKDIR /src
COPY . .

RUN dotnet restore "${PROJECT_PATH}"
RUN dotnet build "${PROJECT_PATH}" -c ${BUILD_CONFIGURATION} -o /app/build

# ======================
# Publish Stage
# ======================
FROM build AS publish
ARG PROJECT_PATH
ARG BUILD_CONFIGURATION=Release

# RUN dotnet publish "${PROJECT_PATH}" -c ${BUILD_CONFIGURATION} -o /app/publish /p:UseAppHost=false
RUN dotnet publish "$PROJECT_PATH" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false

# ======================
# Final Runtime Image
# ======================
FROM base AS final
ARG PROJECT_DLL
ARG ASPNETCORE_ENVIRONMENT=Development

ENV FINAL_PROJECT_DLL=${PROJECT_DLL}
ENV ASPNETCORE_ENVIRONMENT=$ASPNETCORE_ENVIRONMENT

WORKDIR /app
COPY --from=publish /app/publish .

# Copy folder libwkhtmltox/linux ke container
COPY src/ARSystem.Web/libwkhtmltox/linux /app/libwkhtmltox/linux

# Set LD_LIBRARY_PATH agar .so bisa ditemukan
ENV LD_LIBRARY_PATH=/app/libwkhtmltox/linux

# Debug step untuk memastikan file .so ada
RUN ls -l /app/libwkhtmltox/linux

# Debug step to verify correct DLL exists
RUN echo "DLL to be executed at runtime: ${FINAL_PROJECT_DLL}" && ls -lh

ENTRYPOINT ["sh", "-c", "dotnet $FINAL_PROJECT_DLL"]