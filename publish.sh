#!/usr/bin/env bash

set -euo pipefail

PROJECT="BB Fog Gate Randomizer.csproj"
APP_NAME="BB Fog Gate Randomizer"

# Read version 
VERSION=$(dotnet msbuild "$PROJECT" -getProperty:Version -nologo)

if [[ -z "$VERSION" ]]; then
    echo "Could not determine application version!"
    exit 1
fi

echo "Publishing $APP_NAME version $VERSION"

# Output directories
RELEASE_DIR="releases"
PUBLISH_DIR="build"

# Clean previous builds
rm -rf "$PUBLISH_DIR"
mkdir -p "$PUBLISH_DIR" "$RELEASE_DIR" "$RELEASE_DIR/${VERSION}"

# Publish Windows x64
dotnet publish "$PROJECT" \
    -c Release \
    -r win-x64 \
    --self-contained true \
    -p:PublishSingleFile=true \
    -p:IncludeNativeLibrariesForSelfExtract=true \
    -p:DebugType=None \
    -p:DebugSymbols=false \
    -o "$PUBLISH_DIR/windows"

# Publish Linux x64
dotnet publish "$PROJECT" \
    -c Release \
    -r linux-x64 \
    --self-contained true \
    -p:PublishSingleFile=true \
    -p:IncludeNativeLibrariesForSelfExtract=true \
    -p:DebugType=None \
    -p:DebugSymbols=false \
    -o "$PUBLISH_DIR/linux"
    
mkdir "$PUBLISH_DIR/linux/binarys"
mkdir "$PUBLISH_DIR/windows/binarys"

# Create ZIP archives
echo "Creating ZIP archives..."

(
    cd "$PUBLISH_DIR/windows"
    zip -qr "../../$RELEASE_DIR/${VERSION}/${APP_NAME}-${VERSION}-windows-x64.zip" .
)

(
    cd "$PUBLISH_DIR/linux"
    zip -qr "../../$RELEASE_DIR/${VERSION}/${APP_NAME}-${VERSION}-linux-x64.zip" .
)

echo "Published!"
echo "Version: $VERSION"
echo "Output: $RELEASE_DIR/${VERSION}"