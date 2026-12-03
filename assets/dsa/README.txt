NeetCode 150 Java and C# study implementations

Reference algorithms and implementations: Copyright 2022 neetcode-gh, MIT.
Full license: LICENSE.txt. Pinned source and verification: verification.json.
Original problem briefs/visual traces are in the offline Knowledge Hub.

Every approach is isolated in its own Java package / C# namespace to avoid
collisions between Solution classes and judge support types. Imports and
judge-provided ListNode/TreeNode/Node/Interval types are included when needed.
Java helper visibility is normalized to allow one public entry per file.
This bundle contains library/judge solution classes, not 1,038 Main programs.

Run all representative checks (Java 21 and .NET 10 SDK required):
  Java (from the extracted directory):
    python make_java_args.py
    javac -encoding UTF-8 -proc:none -d java-out @java-sources.txt
    java -cp java-out Runner records.json cases.json
  C#:
    dotnet run --project csharp/Solutions.csproj -- records.json cases.json

For one implementation, download its file from a problem page or locate the
numbered approach directory. Compile the file and call its entry method from
a driver in the same package/namespace. For an online judge, paste the shown
algorithm class and use that judge's supplied node types; omit the package and
duplicate support definitions as appropriate. Do not combine several approaches
into a single judge submission.

The 171 independent fixtures cover all 150 problems / 519 approaches with
595 checks per language. They are regression examples, not exhaustive proofs
or stress/performance tests. Brute-force algorithms may time out on large inputs.
