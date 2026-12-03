SQL, LINQ, EF Core and PostgreSQL execution labs

31 original labs: 10 LINQ behavior, 8 actual EF provider, 9 write/concurrency,
4 execution-plan exercises. The paired 70-query set is a separate download.

Requirements: .NET 10 SDK, PostgreSQL 18.x (tested18.7), network for first NuGet
restore. Npgsql.EntityFrameworkCore.PostgreSQL is pinned at10.0.0. Do not use
an existing application database: create a fresh disposable database named
kh_interview_lab or kh_interview_lab_<suffix>. The program refuses other names
and creates fixture tables without deleting existing data. A rerun needs a
new empty database because tables already exist. No real credentials ship here.

Run all lab checks with coordinated real sessions:
  Set environment variable KH_LAB_CONNECTION to your disposable database.
  dotnet run --project live/LiveLabs.csproj -- setup.sql
  The program prints JSON containing results, captured SQL and observed plans.
  Compare against expected.json. verification.json records the authoring checks.

Program.cs includes every exact displayed lab method, shared setup/helpers,
models, interceptor and runner. No per-method snippet is a standalone program.
The first 10 labs are LINQ to Objects; their SQL references illustrate relational
concepts, not C# enumerable lifetime/exception equivalence. Provider-specific
write/locking features use parameterized SQL/Npgsql where standard LINQ has
no corresponding operator. Internal integer IDs in controlled test schedules
are not templates for interpolating arbitrary user input into SQL.

For SQL-only exploration IN A SEPARATE FRESH DATABASE:
  psql -d your_disposable_database -f setup-all.sql
  Then run a sql-references/*.sql exercise. Four concurrency references need
  two sessions with the explicit commented schedule. They are not one batch;
  use the C# runner for automated coordination and verified expected outcomes.
  Single-session references include temporary-table write demonstrations with
  rollback. EXPLAIN ANALYZE executes its query. Planner controls in the join
  lab are teaching-only SET LOCAL options, never global tuning advice.

The harness verified independent expected metrics for all31 labs;27 SQL
reference scripts also executed independently. The four multi-session schedules
were reproduced using actual separate PostgreSQL connections. Deadlock victim
identity is intentionally unspecified; plan shapes/timings are observed for
the fixture and are not general performance guarantees. No AWS services are
provisioned by this bundle. The browser pages only replay offline worked states.
