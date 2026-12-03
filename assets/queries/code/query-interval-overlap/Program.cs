using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Subscription[] subscriptions =
[
    new(1, 1, DateOnly.Parse("2026-01-01"), DateOnly.Parse("2026-01-05")),
    new(2, 1, DateOnly.Parse("2026-01-04"), DateOnly.Parse("2026-01-08")),
    new(3, 2, DateOnly.Parse("2026-01-01"), DateOnly.Parse("2026-01-04")),
    new(4, 2, DateOnly.Parse("2026-01-04"), DateOnly.Parse("2026-01-06"))
];

var result = (from a in subscriptions from b in subscriptions
              where a.CustomerId == b.CustomerId && a.Id < b.Id
                 && a.StartsOn < b.EndsOn && b.StartsOn < a.EndsOn
              orderby a.Id, b.Id
              select new { first_id = a.Id, second_id = b.Id }).ToArray();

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
