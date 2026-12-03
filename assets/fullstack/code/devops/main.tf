terraform {
  required_version = "= 1.14.0"
}
variable "environment" {
  type    = string
  default = "test"
  validation {
    condition     = contains(["test", "production"], var.environment)
    error_message = "Use test or production."
  }
}
variable "artifact_digest" {
  type    = string
  default = "sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"
  validation {
    condition     = can(regex("^sha256:[0-9a-f]{64}$", var.artifact_digest))
    error_message = "Supply a SHA256 artifact digest."
  }
}
resource "terraform_data" "release" {
  input = { environment = var.environment, digest = var.artifact_digest }
  lifecycle {
    prevent_destroy = true
  }
}
