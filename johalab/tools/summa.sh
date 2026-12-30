#!/usr/bin/env bash
# Topshiriladigan fayllar va dastur fayllarining SHA-256 nazorat summasi: dist/SHA256SUMS.txt
set -euo pipefail; cd "$(dirname "$0")/../dist"; VER=$(sed -n 's/.*<Version>\(.*\)<.*/\1/p' ../Directory.Build.props)
{ sha256sum JohaLAB*"$VER"*; [ -d app ] && find app -maxdepth 1 -name 'JohaLAB*' -type f | sort | xargs -d '\n' sha256sum; } > SHA256SUMS.txt; cat SHA256SUMS.txt
