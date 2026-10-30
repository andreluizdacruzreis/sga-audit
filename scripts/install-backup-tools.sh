#!/usr/bin/env bash
set -euo pipefail
# No credentials or database connection are needed to install the client tools.
ready_file=/tmp/sga-backup-tools.ready
rm -f "$ready_file"
exec 9>/tmp/sga-backup-tools.lock
flock 9
check_tools() {
  test -x /usr/lib/postgresql/16/bin/pg_dump &&
  test -x /usr/lib/postgresql/16/bin/pg_restore &&
  /usr/lib/postgresql/16/bin/pg_dump --version | grep -qE 'PostgreSQL\) 16\.' &&
  /usr/lib/postgresql/16/bin/pg_restore --version | grep -qE 'PostgreSQL\) 16\.' &&
  test -s /etc/ssl/certs/ca-certificates.crt
}
if ! check_tools; then
  if [[ "$(id -u)" != 0 ]]; then
    echo 'SGA: PostgreSQL client provisioning requires root. Executor remains unavailable.' >&2
    exit 1
  fi
  . /etc/os-release
  if [[ "${ID:-}" != ubuntu || "${VERSION_ID:-}" != 24.04 ]]; then
    echo 'SGA: this PostgreSQL client installer targets Ubuntu 24.04. Executor remains unavailable.' >&2
    exit 1
  fi
  export DEBIAN_FRONTEND=noninteractive
  apt-get -o Acquire::Retries=2 -o Acquire::http::Timeout=30 -o Acquire::https::Timeout=30 update
  apt-get -o DPkg::Lock::Timeout=120 -o Acquire::Retries=2 -o Acquire::http::Timeout=30 -o Acquire::https::Timeout=30 install -y --no-install-recommends postgresql-client-16 ca-certificates
fi
if ! check_tools; then
  echo 'SGA: PostgreSQL tools unavailable. Executor remains unavailable.' >&2
  exit 1
fi
umask 077
: > "$ready_file"
echo 'SGA: PostgreSQL 16 client tools ready for temporary backup delivery.'
