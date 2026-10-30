#!/usr/bin/env bash
set -euo pipefail
cd /home/site/wwwroot
# Keep the web API available while the optional PostgreSQL tools are provisioned.
if [[ "${DatabaseBackups__StorageMode:-}" =~ ^[Tt][Ee][Mm][Pp][Oo][Rr][Aa][Rr][Yy]$ ]]; then
  bash /home/site/wwwroot/install-backup-tools.sh &
fi
exec dotnet /home/site/wwwroot/SGA.Api.dll
