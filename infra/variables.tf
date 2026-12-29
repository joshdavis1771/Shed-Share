variable "environment" {
  description = "Short environment name, used in resource names."
  type        = string
}

variable "location" {
  description = "Azure region for most resources."
  type        = string
  default     = "australiaeast"
}

variable "web_location" {
  description = "Static Web Apps only runs in a few regions; East Asia is the closest to New Zealand."
  type        = string
  default     = "eastasia"
}

variable "name_suffix" {
  description = "A few letters and numbers that make the globally unique names yours, e.g. abc1."
  type        = string

  validation {
    condition     = can(regex("^[a-z0-9]{2,6}$", var.name_suffix))
    error_message = "Use 2-6 lower-case letters or numbers."
  }
}

variable "sql_sku" {
  description = "Basic is about US$5 a month and never pauses. See the README for why not serverless."
  type        = string
  default     = "Basic"
}

variable "admin_ip" {
  description = "Your public IP, only while running migrations from your own machine."
  type        = string
  default     = null
}

variable "seed_demo_data" {
  description = "Fill an empty database with the demo street, so the live demo has something to show."
  type        = bool
  default     = true
}

variable "alert_email" {
  description = "Where alerts are emailed. Set it as TF_VAR_alert_email so your address stays out of the public repo."
  type        = string
  default     = null
}
