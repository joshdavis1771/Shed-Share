terraform {
  required_version = ">= 1.9"

  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 4.0"
    }
    random = {
      source  = "hashicorp/random"
      version = "~> 3.6"
    }
  }

  # Filled in by -backend-config=envs/dev.backend.hcl
  backend "azurerm" {}
}

provider "azurerm" {
  features {
    key_vault {
      # So "destroy then apply" can reuse the same vault name
      purge_soft_delete_on_destroy = true
    }
  }
}

data "azurerm_client_config" "current" {}

locals {
  name = "shedshare-${var.environment}"
  tags = {
    app         = "shed-share"
    environment = var.environment
  }
}

# ---------- Resource group: everything for one environment, removable in one go

resource "azurerm_resource_group" "main" {
  name     = "rg-${local.name}"
  location = var.location
  tags     = local.tags
}

# ---------- Monitoring

resource "azurerm_log_analytics_workspace" "main" {
  name                = "log-${local.name}"
  resource_group_name = azurerm_resource_group.main.name
  location            = azurerm_resource_group.main.location
  sku                 = "PerGB2018"
  retention_in_days   = 30
  tags                = local.tags
}

resource "azurerm_application_insights" "main" {
  name                = "appi-${local.name}"
  resource_group_name = azurerm_resource_group.main.name
  location            = azurerm_resource_group.main.location
  workspace_id        = azurerm_log_analytics_workspace.main.id
  application_type    = "web"
  tags                = local.tags
}

# ---------- Database

resource "random_password" "sql" {
  length           = 32
  special          = true
  override_special = "!#%*-_=+" # nothing that breaks a connection string
}

resource "azurerm_mssql_server" "main" {
  name                         = "sql-${local.name}-${var.name_suffix}"
  resource_group_name          = azurerm_resource_group.main.name
  location                     = azurerm_resource_group.main.location
  version                      = "12.0"
  administrator_login          = "shedshareadmin"
  administrator_login_password = random_password.sql.result
  minimum_tls_version          = "1.2"
  tags                         = local.tags
}

# 0.0.0.0 means "Azure services", which covers App Service and the hosted pipeline agents
resource "azurerm_mssql_firewall_rule" "azure_services" {
  name             = "AllowAzureServices"
  server_id        = azurerm_mssql_server.main.id
  start_ip_address = "0.0.0.0"
  end_ip_address   = "0.0.0.0"
}

resource "azurerm_mssql_firewall_rule" "admin" {
  count            = var.admin_ip == null ? 0 : 1
  name             = "AdminMachine"
  server_id        = azurerm_mssql_server.main.id
  start_ip_address = var.admin_ip
  end_ip_address   = var.admin_ip
}

resource "azurerm_mssql_database" "main" {
  name                 = "sqldb-${local.name}"
  server_id            = azurerm_mssql_server.main.id
  sku_name             = var.sql_sku
  max_size_gb          = 2
  storage_account_type = "Local"
  tags                 = local.tags
}

# ---------- Key Vault: the connection string never sits in app settings or code

resource "azurerm_key_vault" "main" {
  name                       = "kv-${local.name}-${var.name_suffix}"
  resource_group_name        = azurerm_resource_group.main.name
  location                   = azurerm_resource_group.main.location
  tenant_id                  = data.azurerm_client_config.current.tenant_id
  sku_name                   = "standard"
  rbac_authorization_enabled = true
  soft_delete_retention_days = 7
  purge_protection_enabled   = false
  tags                       = local.tags
}

# Whoever runs Terraform (you, then the pipeline) needs to write the secret
resource "azurerm_role_assignment" "deployer_secrets" {
  scope                = azurerm_key_vault.main.id
  role_definition_name = "Key Vault Secrets Officer"
  principal_id         = data.azurerm_client_config.current.object_id
}

resource "azurerm_key_vault_secret" "db_connection" {
  name         = "db-connection"
  key_vault_id = azurerm_key_vault.main.id
  value = join(";", [
    "Server=tcp:${azurerm_mssql_server.main.fully_qualified_domain_name},1433",
    "Database=${azurerm_mssql_database.main.name}",
    "User ID=${azurerm_mssql_server.main.administrator_login}",
    "Password=${random_password.sql.result}",
    "Encrypt=True",
    "TrustServerCertificate=False",
    "Connection Timeout=60",
  ])

  depends_on = [azurerm_role_assignment.deployer_secrets]
}

# ---------- Front end

resource "azurerm_static_web_app" "web" {
  name                = "swa-${local.name}"
  resource_group_name = azurerm_resource_group.main.name
  location            = var.web_location
  sku_tier            = "Free"
  sku_size            = "Free"
  tags                = local.tags
}

# ---------- Photos

resource "azurerm_storage_account" "photos" {
  name                            = "stshedshare${var.environment}${var.name_suffix}"
  resource_group_name             = azurerm_resource_group.main.name
  location                        = azurerm_resource_group.main.location
  account_tier                    = "Standard"
  account_replication_type        = "LRS"
  min_tls_version                 = "TLS1_2"
  allow_nested_items_to_be_public = false

  # The browser uploads straight here from the React app
  blob_properties {
    cors_rule {
      allowed_origins    = ["https://${azurerm_static_web_app.web.default_host_name}"]
      allowed_methods    = ["GET", "PUT", "HEAD", "OPTIONS"]
      allowed_headers    = ["*"]
      exposed_headers    = ["*"]
      max_age_in_seconds = 3600
    }
  }

  tags = local.tags
}

resource "azurerm_storage_container" "photos" {
  name                  = "photos"
  storage_account_id    = azurerm_storage_account.photos.id
  container_access_type = "private"
}

# ---------- API

resource "azurerm_service_plan" "main" {
  name                = "asp-${local.name}"
  resource_group_name = azurerm_resource_group.main.name
  location            = azurerm_resource_group.main.location
  os_type             = "Linux"
  sku_name            = "B1"
  tags                = local.tags
}

resource "azurerm_linux_web_app" "api" {
  name                = "app-${local.name}-${var.name_suffix}"
  resource_group_name = azurerm_resource_group.main.name
  location            = azurerm_resource_group.main.location
  service_plan_id     = azurerm_service_plan.main.id
  https_only          = true

  identity {
    type = "SystemAssigned"
  }

  site_config {
    always_on                         = true # keeps the hourly BackgroundService running
    health_check_path                 = "/health"
    health_check_eviction_time_in_min = 10
    app_command_line                  = "dotnet ShedShare.Api.dll"
    ftps_state                        = "Disabled"
    minimum_tls_version               = "1.2"

    application_stack {
      dotnet_version = "10.0"
    }
  }

  app_settings = {
    # Read from Key Vault by the app's managed identity
    "ConnectionStrings__Default" = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.db_connection.versionless_id})"
    # An https URL, so the app signs in to storage with its managed identity: no key anywhere
    "ConnectionStrings__Blobs"              = azurerm_storage_account.photos.primary_blob_endpoint
    "Cors__AllowedOrigins"                  = "https://${azurerm_static_web_app.web.default_host_name}"
    "APPLICATIONINSIGHTS_CONNECTION_STRING" = azurerm_application_insights.main.connection_string
    "Seed__DemoData"                        = tostring(var.seed_demo_data)
    "TZ"                                    = "Pacific/Auckland" # so "today" and overdue match NZ days
  }

  tags = local.tags
}

resource "azurerm_role_assignment" "api_secrets" {
  scope                = azurerm_key_vault.main.id
  role_definition_name = "Key Vault Secrets User"
  principal_id         = azurerm_linux_web_app.api.identity[0].principal_id
}

# Includes the right to get user delegation keys, which sign the photo links
resource "azurerm_role_assignment" "api_photos" {
  scope                = azurerm_storage_account.photos.id
  role_definition_name = "Storage Blob Data Contributor"
  principal_id         = azurerm_linux_web_app.api.identity[0].principal_id
}
