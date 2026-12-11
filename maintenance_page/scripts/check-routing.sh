#!/usr/bin/env bash
set -euo pipefail

config_file="${TERRAFORM_BASE}/config/${DEPLOY_ENV}.tfvars.json"
namespace="$(jq -er '.namespace | strings | select(length > 0)' "${config_file}")"
service_name="compare-connect-similar-schools"

active="$(
  kubectl -n "${namespace}" get ingress -o json |
    jq -r --arg generic "${service_name}-maintenance" \
      --arg environment "${service_name}-${DEPLOY_ENV}-maintenance" '
        any(.items[];
          any(
            (.spec.defaultBackend.service.name, .spec.rules[]?.http.paths[]?.backend.service.name);
            . == $generic or . == $environment
          )
        )
      '
)"

echo "Maintenance routing active in ${namespace}: ${active}"
{
  echo "namespace=${namespace}"
  echo "active=${active}"
} >> "${GITHUB_OUTPUT}"
