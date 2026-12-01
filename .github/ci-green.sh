#!/usr/bin/env bash
# Waits for the ci.yml run of one commit: exit 0 when it is green, 1 when it failed or never came.
# Usage: ci-green.sh <owner/repo> <sha> [tries] [seconds between tries]
set -euo pipefail
repo="$1"
sha="$2"
tries="${3:-28}"
pause="${4:-60}"

for _ in $(seq 1 "$tries"); do
  # One call gives three counts: green, still running, finished but not green.
  read -r green running failed < <(gh run list -R "$repo" --workflow ci.yml --commit "$sha" --json status,conclusion --jq \
    '"\([.[] | select(.conclusion == "success")] | length) \([.[] | select(.status != "completed")] | length) \([.[] | select(.status == "completed" and .conclusion != "success")] | length)"')
  if [ "$green" != "0" ]; then
    echo "ci is green for $sha"
    exit 0
  fi
  if [ "$failed" != "0" ] && [ "$running" = "0" ]; then
    echo "ci failed for $sha" >&2
    exit 1
  fi
  sleep "$pause"
done

echo "no green ci run for $sha: push master and let ci pass before tagging" >&2
exit 1
