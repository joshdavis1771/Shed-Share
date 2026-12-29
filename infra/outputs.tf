output "resource_group_name" {
  value = azurerm_resource_group.main.name
}

output "web_app_name" {
  value = azurerm_linux_web_app.api.name
}

output "api_host" {
  value = azurerm_linux_web_app.api.default_hostname
}

output "api_url" {
  value = "https://${azurerm_linux_web_app.api.default_hostname}"
}

output "static_web_app_name" {
  value = azurerm_static_web_app.web.name
}

output "web_url" {
  value = "https://${azurerm_static_web_app.web.default_host_name}"
}

output "key_vault_name" {
  value = azurerm_key_vault.main.name
}
