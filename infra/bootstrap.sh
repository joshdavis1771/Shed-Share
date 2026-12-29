#!/usr/bin/env bash
# One-off: a storage account to hold Terraform state, so your laptop and the pipeline share it.
# Usage: ./infra/bootstrap.sh <globally-unique-storage-account-name>
set -euo pipefail

STATE_ACCOUNT="${1:?Pass a storage account name: 3-24 lower-case letters and numbers, e.g. stshedsharetfabc1}"
LOCATION="${LOCATION:-australiaeast}"
RESOURCE_GROUP="rg-shedshare-tfstate"

az group create --name "$RESOURCE_GROUP" --location "$LOCATION" --output none
az storage account create \
  --name "$STATE_ACCOUNT" \
  --resource-group "$RESOURCE_GROUP" \
  --location "$LOCATION" \
  --sku Standard_LRS \
  --min-tls-version TLS1_2 \
  --allow-blob-public-access false \
  --output none
az storage container create --name tfstate --account-name "$STATE_ACCOUNT" --auth-mode key --output none

echo "Done. Put '$STATE_ACCOUNT' in infra/envs/dev.backend.hcl"
