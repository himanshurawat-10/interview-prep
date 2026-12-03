import json
from policies import valid_oidc,trust_policy,allow_plan,diagnose,promotion_gate


def run():
    subject='repo:EXAMPLE_OWNER/EXAMPLE_REPO:environment:production'
    claims={'aud':'sts.amazonaws.com','sub':subject}
    create={'resource_changes':[{'change':{'actions':['create']}}]}
    replace={'resource_changes':[{'change':{'actions':['delete','create']}}]}
    baseline={'p95_ms':150};good={'requests':10000,'errors':50,'p95_ms':180};bad={'requests':10000,'errors':500,'p95_ms':600}
    def pod(**status):return {'status':{'containerStatuses':[status]}}
    result={
      'devops-pipeline':{'correct_subject':valid_oidc(claims,subject),'wrong_repository':valid_oidc({**claims,'sub':'repo:FORK/OTHER:environment:production'},subject),'wrong_audience':valid_oidc({**claims,'aud':'other'},subject),'trust_scoped':len(trust_policy('EXAMPLE_PROVIDER_ARN','token.actions.githubusercontent.com',subject)['Statement'][0]['Condition']['StringEquals'])==2},
      'devops-iac':{'create':allow_plan(create,'production'),'replacement':allow_plan(replace,'production'),'approval_without_reason':allow_plan(replace,'production',True),'approved_replacement':allow_plan(replace,'production',True,'Reviewed restore and change plan')},
      'devops-diagnostics':{'oom':len(diagnose(pod(lastState={'terminated':{'reason':'OOMKilled'}},ready=True))),'pull':len(diagnose(pod(state={'waiting':{'reason':'ImagePullBackOff'}},ready=True))),'crash':len(diagnose(pod(state={'waiting':{'reason':'CrashLoopBackOff'}},ready=True))),'unready':len(diagnose(pod(ready=False)))},
      'devops-rollout':{'good':promotion_gate(baseline,good,'sha256:a','sha256:a',True),'bad':promotion_gate(baseline,bad,'sha256:a','sha256:a',True),'wrong_digest':promotion_gate(baseline,good,'sha256:b','sha256:a',True),'incompatible_rollback':promotion_gate(baseline,good,'sha256:a','sha256:a',False),'small_sample':promotion_gate(baseline,{'requests':10,'errors':0,'p95_ms':100},'sha256:a','sha256:a',True)}
    }
    return result


if __name__=='__main__':print(json.dumps(run(),indent=2))
