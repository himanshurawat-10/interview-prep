# Full-stack interview scenario lab

36 lessons, 36 checked outcomes. Synthetic data only. These fixtures are separate
from the owner's application projects. Read each lesson's verification limits.
The offline hub itself needs none of these toolchains or network services.

## C# / ASP.NET Core / system-design models / incident models

Prerequisites: .NET SDK 10 and Python 3. From this bundle root:

```sh
python run_dotnet.py
```

This compiles the complete project, executes 24 fixtures and compares every
outcome with independent expected_dotnet.json. Local HTTP uses ephemeral
loopback ports. The network retry transport is a stub; it never calls the public
Internet. Helpers and imports are in dotnet/CoreCases.cs and dotnet/WebCases.cs.
Methods shown in the lessons belong to this project, not standalone scripts.
Only --serve exposes a small health app; fixture identity routes are excluded.

## Angular

Prerequisites: Node 22, npm, Python 3, Playwright for Python and installed Chrome.
The supplied app baseline is Angular 19.2.15 / TypeScript 5.8.3. It is deliberately
version-pinned to the owner's Angular 19 material; this is not a recommendation
that Angular 19 is the latest or actively supported release. Check the official
support policy and migrate real applications to a supported baseline.

```sh
cd angular
npm ci --ignore-scripts --no-audit --no-fund
npm run build
cd ..
python -m pip install playwright
python check_angular.py
```

Strict AOT builds the actual components; the browser runs TestBed HTTP/router/
forms/signal/sanitizer cases. Node renders the hydration fixture and Chrome
asserts reuse of the server button before clicking it. API calls are mocked.
Set CHROME_PATH if Chrome is not in its standard installation. These build/test
commands are authoring tools; generated interview HTML remains offline.

## DevOps

Prerequisites: actionlint 1.7.7, kubeconform 0.7.0, Terraform 1.14.0, Python 3.
These commands validate examples without applying resources:

```sh
actionlint -shellcheck= -pyflakes= devops/ci.yml
kubeconform -strict -summary -kubernetes-version 1.33.0 devops/deployment.yaml
python check_devops.py
cd devops
terraform init -backend=false
terraform fmt -check
terraform validate
terraform plan -out=fixture.plan
terraform show -json fixture.plan
```

Terraform uses its built-in terraform_data resource only; no AWS provider or
terraform apply. Do not treat the minimal JSON plan policy as complete enterprise
policy coverage. Kubernetes schema validity does not prove a live rollout works.
The Dockerfile input was published with .NET and checked statically; the image
was not built because no Docker daemon was available. To build yourself, copy
devops/.dockerignore to .dockerignore at this bundle root, then:

```sh
docker build -f devops/Dockerfile -t kh-fullstack-labs:local .
docker run --rm -p 8080:8080 kh-fullstack-labs:local
```

The manifest refers to that LOCAL image. A remote cluster requires a reachable
registry and an actual reviewed image digest. No kubectl apply is needed to
study this resource. The workflow is an example under devops/, not an installed
repository workflow. AWS role/region, exact OIDC subject and protected environment
rules must be configured for a real repository. It authorizes a promotion job;
it does not implement deployment, artifact retrieval or an AWS service rollout.

## PostgreSQL restore drill

Prerequisites: native PostgreSQL tools compatible with the server. Only use an
isolated test server. Set PG_BIN, PGHOST, PGPORT, PGUSER and PGPASSWORD securely in
the environment, then run `python restore_drill.py`. It creates two NEW random
databases (requires createdb permission), dumps synthetic payments, restores into
the empty target and reports the result. It never overwrites/drops an existing
database. Remove the disposable databases yourself after reviewing the outcome.
Do not paste passwords into source, logs or command arguments. The authoring
server was private/loopback-only and was stopped after verification.

Expected: restored_rows=3, restored_total=600, source_rows_after_backup=4,
restored_contents="1:100,2:200,3:300", post_backup_row_present=false.
This tiny logical backup test does not establish production RPO/RTO or test PITR.

## Evidence

reports/ contains actual verification reports and expected outcome files.
The hub audit distinguishes real HTTP/browser/database execution, local
state-machine models and static/schema/policy checks. No production, AWS or live
Kubernetes environment was accessed. Timing/performance figures are examples.
