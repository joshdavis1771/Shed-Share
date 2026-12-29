# Who gets told. With no email set, the alerts still show in the portal.
resource "azurerm_monitor_action_group" "main" {
  name                = "ag-${local.name}"
  resource_group_name = azurerm_resource_group.main.name
  short_name          = "shedshare" # 12 characters at most; shown in the email
  tags                = local.tags

  dynamic "email_receiver" {
    for_each = var.alert_email == null ? [] : [var.alert_email]
    content {
      name                    = "owner"
      email_address           = email_receiver.value
      use_common_alert_schema = true
    }
  }
}

# Any server error in the last 15 minutes. 4xx answers like 409 "already booked" are normal, so they don't count.
resource "azurerm_monitor_scheduled_query_rules_alert_v2" "server_errors" {
  name                 = "alert-${local.name}-server-errors"
  resource_group_name  = azurerm_resource_group.main.name
  location             = azurerm_resource_group.main.location
  description          = "The API returned a 5xx. Open Application Insights > Failures to see the exception."
  severity             = 1
  scopes               = [azurerm_application_insights.main.id]
  evaluation_frequency = "PT5M"
  window_duration      = "PT15M"

  criteria {
    query                   = <<-KQL
      requests
      | where toint(resultCode) >= 500
    KQL
    time_aggregation_method = "Count"
    operator                = "GreaterThan"
    threshold               = 0

    failing_periods {
      minimum_failing_periods_to_trigger_alert = 1
      number_of_evaluation_periods             = 1
    }
  }

  auto_mitigation_enabled = true

  action {
    action_groups = [azurerm_monitor_action_group.main.id]
  }

  tags = local.tags
}

# App Service pings /health every minute; 100 means every ping passed
resource "azurerm_monitor_metric_alert" "api_unhealthy" {
  name                = "alert-${local.name}-unhealthy"
  resource_group_name = azurerm_resource_group.main.name
  scopes              = [azurerm_linux_web_app.api.id]
  description         = "The API's health check is failing. Check Log stream on the App Service."
  severity            = 1
  frequency           = "PT5M"
  window_size         = "PT15M"

  criteria {
    metric_namespace = "Microsoft.Web/sites"
    metric_name      = "HealthCheckStatus"
    aggregation      = "Average"
    operator         = "LessThan"
    threshold        = 100
  }

  action {
    action_group_id = azurerm_monitor_action_group.main.id
  }

  tags = local.tags
}
