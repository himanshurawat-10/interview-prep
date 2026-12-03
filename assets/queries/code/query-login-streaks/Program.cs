using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Login[] logins =
[
    new(1, DateOnly.Parse("2026-01-01")),
    new(1, DateOnly.Parse("2026-01-02")),
    new(1, DateOnly.Parse("2026-01-03")),
    new(1, DateOnly.Parse("2026-01-05")),
    new(2, DateOnly.Parse("2026-01-01")),
    new(2, DateOnly.Parse("2026-01-03")),
    new(2, DateOnly.Parse("2026-01-04")),
    new(3, DateOnly.Parse("2026-02-01")),
    new(3, DateOnly.Parse("2026-02-02")),
    new(3, DateOnly.Parse("2026-02-03")),
    new(3, DateOnly.Parse("2026-02-03"))
];

var result = logins.Select(l => new { l.UserId, l.LoginOn }).Distinct().GroupBy(l => l.UserId)
    .SelectMany(g => g.OrderBy(l => l.LoginOn).Select((l, i) => new { l.UserId, l.LoginOn, island = l.LoginOn.DayNumber - i })
        .GroupBy(x => new { x.UserId, x.island }).Where(island => island.Count() >= 3)
        .Select(island => new { user_id = island.Key.UserId, starts_on = island.Min(x => x.LoginOn),
            ends_on = island.Max(x => x.LoginOn), days = island.Count() }))
    .OrderBy(x => x.user_id).ThenBy(x => x.starts_on).ToArray();

Console.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));

public record Department(int Id, string Name);
public record Employee(int Id, string Name, int? DepartmentId, decimal Salary, int? ManagerId, string? Email, DateOnly HiredOn);
public record Customer(int Id, string Name, string City);
public record Order(int Id, int CustomerId, DateOnly OrderedOn, decimal Total, string Status);
public record Product(int Id, string Name, string Category, decimal Price);
public record OrderLine(int Id, int OrderId, int ProductId, int Quantity, decimal UnitPrice);
public record Payment(int Id, int OrderId, decimal Amount);
public record Login(int UserId, DateOnly LoginOn);
public record Subscription(int Id, int CustomerId, DateOnly StartsOn, DateOnly EndsOn);
public record Prospect(int Id, string Name);
public record Score(int Id, decimal? Value);
public record Profile(int Id, string Payload);
public record Assignment(string Label, int? DepartmentId, int? ManagerId);
public record Label(int Id, string? Text);
public record GraphEdge(int ParentId, int ChildId);
public record TimestampEvent(int Id, DateTimeOffset OccurredAt);
