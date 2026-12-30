#!/usr/bin/env bash
# Linux server paketi: dist/JohaLAB-Server-<versiya>-linux-x64.tar.gz
set -euo pipefail; cd "$(dirname "$0")/.."; VER=$(sed -n 's/.*<Version>\(.*\)<.*/\1/p' Directory.Build.props); T=dist/linux/johalab-server; rm -rf dist/linux; mkdir -p $T
dotnet publish src/JohaLab.Server -c Release -r linux-x64 --self-contained true -p:DebugType=none -p:PublishReadyToRun=true -p:SatelliteResourceLanguages=en --nologo -v q -o $T/dastur
rm -f $T/dastur/web.config $T/dastur/*.xml $T/dastur/createdump; cp installer/linux/{ornat.sh,Dockerfile,OQI.txt} $T/; tar czf dist/JohaLAB-Server-$VER-linux-x64.tar.gz -C dist/linux johalab-server; rm -rf dist/linux; ls -la dist/*.tar.gz
