# Hands the pipeline's Azure sign-in (workload identity federation, no secret) to Terraform.
# Run inside an AzureCLI@2 task with addSpnToEnvironment: true.
export ARM_CLIENT_ID="$servicePrincipalId"
export ARM_TENANT_ID="$tenantId"
export ARM_OIDC_TOKEN="$idToken"
export ARM_USE_OIDC=true
export ARM_SUBSCRIPTION_ID="$(az account show --query id -o tsv)"
