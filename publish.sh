#!/bin/bash
# Script to build and publish the standalone executable for Windows
set -euo pipefail

cd "$(dirname "$0")"

export DOTNET_CLI_HOME=/tmp
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1

DB_FILE="./data/chiro.sqlite"

echo "Building and publishing Chiro.App for win-x64..."

dotnet publish ./Chiro.App/Chiro.App.csproj \
    -c Release \
    -r win-x64 \
    --self-contained true \
    -p:PublishSingleFile=true \
    -p:IncludeNativeLibrariesForSelfExtract=true \
    -o ./publish_output

# The dataset is not in source control (too large) and is not produced by the
# build: see the Readme for how to regenerate it. Without it the app would
# create an empty database on first run and find no zones.
if [ -f "$DB_FILE" ]; then
    echo "Copying dataset into the publish output..."
    cp "$DB_FILE" ./publish_output/chiro.sqlite
    echo "Publish complete. Output is in the ./publish_output directory."
else
    echo
    echo "WARNING: $DB_FILE not found — the published app has NO dataset."
    echo "Regenerate it (see Readme.md), then copy it to ./publish_output/chiro.sqlite."
    exit 1
fi
