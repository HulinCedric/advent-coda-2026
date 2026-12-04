#!/usr/bin/env bash
# Runs backup.sh every day at 6 AM UTC as the registry's owner, logging to backup.log next to it.
# Usage: sudo ./install-backup.sh (running it again just rewrites the same job)
set -euo pipefail

registry=$(cd "$(dirname "$0")" && pwd)
owner=$(stat -c %U "$registry")
job=/etc/cron.d/santa-registry-backup

printf 'CRON_TZ=UTC\n0 6 * * * %s cd %q && ./backup.sh >> backup.log 2>&1\n' "$owner" "$registry" > "$job"
echo "Backup scheduled every day at 6 AM UTC: $job"