"""Small deterministic policy fixtures; no cluster, AWS or production calls."""
import hmac

# BEGIN devops-pipeline
def valid_oidc(claims, expected_subject):
    # Match the actual subject format configured for your repository/environment.
    # New/opted-in repositories may use immutable repository/owner IDs.
    return (claims.get('aud') == 'sts.amazonaws.com'
            and hmac.compare_digest(claims.get('sub', ''), expected_subject))


def trust_policy(provider_arn, issuer, expected_subject):
    return {'Version': '2012-10-17', 'Statement': [{
        'Effect': 'Allow', 'Principal': {'Federated': provider_arn},
        'Action': 'sts:AssumeRoleWithWebIdentity',
        'Condition': {'StringEquals': {
            issuer + ':aud': 'sts.amazonaws.com', issuer + ':sub': expected_subject}}}]}
# END devops-pipeline

# BEGIN devops-iac
def allow_plan(plan, environment, approved=False, reason=''):
    destructive = any('delete' in r['change']['actions']
                      for r in plan.get('resource_changes', []))
    return not (environment == 'production' and destructive
                and not (approved and reason.strip()))
# END devops-iac

# BEGIN devops-diagnostics
def diagnose(pod):
    findings = []
    for status in pod.get('status', {}).get('containerStatuses', []):
        previous = status.get('lastState', {}).get('terminated', {})
        waiting = status.get('state', {}).get('waiting', {})
        if previous.get('reason') == 'OOMKilled':
            findings.append('Inspect memory limit, working set and allocation/leak profile')
        if waiting.get('reason') == 'ImagePullBackOff':
            findings.append('Inspect image reference, registry credentials and network events')
        if waiting.get('reason') == 'CrashLoopBackOff':
            findings.append('Inspect previous logs, exit code and startup configuration')
        if not status.get('ready', False):
            findings.append('Inspect readiness response and dependency health before restarting')
    return findings
# END devops-diagnostics

# BEGIN devops-rollout
def promotion_gate(baseline, candidate, digest, expected_digest,
                   old_binary_accepts_schema):
    # Example operational guardrails, not a statistical significance test.
    enough_data = candidate['requests'] >= 1000
    healthy = (candidate['errors'] / max(candidate['requests'], 1) <= .01
               and candidate['p95_ms'] <= 2 * baseline['p95_ms'])
    return (enough_data and healthy and digest == expected_digest
            and old_binary_accepts_schema)
# END devops-rollout
