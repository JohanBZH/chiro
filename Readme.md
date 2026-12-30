# Chiro

Desktop application (Photino + Vue) producing ecological diagnostics from a study
perimeter: finds the ZNIEFF / Natura 2000 / protected areas around it and the
species they host.

## Architecture

The app ships as a single executable plus a `chiro.sqlite` data file next to it.
There is nothing to install on the client machine — no database server, no Docker,
no native GIS library.

Geometries are stored as WKB blobs alongside their bounding box. A spatial search
filters on bounding boxes in SQL, then runs the exact `Intersects` / `Distance`
predicates in-process with NetTopologySuite. On a 20 km search this narrows
32 000 zones to roughly 120 candidates before any geometry is deserialised.

All geometries use EPSG:2154 (Lambert 93), so distances are plain metres.

## Running in development

    dotnet run --project ./Chiro.App/Chiro.App.csproj

The frontend is built automatically by the `.csproj` (`npm install` + `npm run build`
into `wwwroot`), so `Chiro.Client` needs no separate command. The app serves it on
`http://127.0.0.1:5174/` and loads that URL in the Photino window.

The database file is resolved relative to the executable, and its location can be
overridden in `appsettings.json` (`ConnectionStrings:DefaultConnection`).

## Regenerating the dataset

`chiro.sqlite` is not in source control (~500 MB) and is not produced by the build.
It is rebuilt from the source datasets in `database/` (TAXREF, BDC, ZNIEFF,
NATURA2000, EP). On startup, a database that is empty, or whose import never ran
to the end, is rebuilt from scratch. A finished import is marked in the file itself
(`PRAGMA user_version = 1`), so an interrupted one is never mistaken for a dataset.

    rm -f ./data/chiro.sqlite
    DataDirectory=$PWD/database \
    ConnectionStrings__DefaultConnection="Data Source=$PWD/data/chiro.sqlite" \
    dotnet run --project ./Chiro.App/Chiro.App.csproj

The window opens straight away and shows a progress dialog while the import runs
in the background (two to three minutes). Closing the window before the dialog
goes away interrupts the import; the next launch then starts it over.
`publish.sh` picks the file up from `./data/chiro.sqlite`.

## Publishing

Windows:

    ./publish.sh

Linux:

    dotnet publish ./Chiro.App/Chiro.App.csproj -c Release -r linux-x64 \
        --self-contained true -p:PublishSingleFile=true \
        -p:IncludeNativeLibrariesForSelfExtract=true -o ./publish_output_linux
    cp ./data/chiro.sqlite ./publish_output_linux/

`appsettings.json` is copied to the output automatically; the dataset is not, which
is why `publish.sh` copies it explicitly.

If the Photino window fails to open on Linux with a `GLIBC_PRIVATE` symbol error,
the launching terminal is leaking a snap `LD_LIBRARY_PATH`. Run
`env -u LD_LIBRARY_PATH dotnet run`, or launch from a non-snap terminal.

## Spatial file nomenclature

| Extension | Purpose | Type |
| --- | --- | --- |
| `.shp` | Geometry (coordinates) | Mandatory |
| `.shx` | Geometric index | Mandatory |
| `.dbf` | Attributes (the table) | Mandatory |
| `.prj` | Map projection (WGS84, etc.) | Recommended |
| `.qml` | Visual styling (colors/icons) | QGIS only |
| `.qix` | Rendering speedup | QGIS/GDAL |
