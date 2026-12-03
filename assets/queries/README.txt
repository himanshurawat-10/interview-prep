SQL + LINQ query practice: 70 paired exercises

Original questions, fixtures, solutions and explanations authored for this hub.
All expected ordered rows were verified in PostgreSQL 19.0 via PGlite 0.6.1 and
in .NET 10 LINQ to Objects. No EF Core provider translation test is claimed.

PostgreSQL:
  Use a fresh, disposable database. Run setup.sql ONCE. It creates query_lab
  and inserts the complete fixture without dropping or changing existing tables.
  Each sql/*.sql file sets search_path to query_lab before running its SELECT.
  Example: psql -d your_disposable_database -f setup.sql
           psql -d your_disposable_database -f sql/query-filter-project.sql
  Rerunning setup in a populated schema fails rather than deleting existing data.

C# (.NET 10 SDK):
  dotnet run --project csharp/Queries.csproj
  This executes all 70 exact LINQ solutions and prints a JSON object keyed by ID.
  For a single exercise, create a console project and replace its Program.cs with
  the matching file from individual-csharp/. Each includes models and fixtures.
  The solution snippets on the HTML page use those same named fixture arrays.

expected.json contains independently authored expected columns and ordered rows.
compare_outputs.py accepts the aggregate C# JSON file and checks every answer:
  dotnet run --project csharp/Queries.csproj > linq-results.json
  python compare_outputs.py linq-results.json
  (Keep build messages out of the JSON file; build first and use --no-build if needed.)

The fixtures intentionally contain ties, nulls, empty groups, duplicate logins,
multiple child rows, cancelled orders and interval boundaries. They are small
teaching examples, not exhaustive proofs, production benchmarks or index tests.
SQL/LINQ collation, null, precision and execution differences are discussed in
the offline pages. Query syntax and method syntax both implement LINQ operations.
Window, recursion, dictionary and JSON parsing examples explicitly execute locally
in C#; inspect generated SQL and provider support before adapting them to EF Core.
