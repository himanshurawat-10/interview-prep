using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Order[] orders =
[
    new(101, 1, DateOnly.Parse("2026-01-01"), 100m, "paid"),
    new(102, 1, DateOnly.Parse("2026-01-03"), 60m, "paid"),
    new(103, 2, DateOnly.Parse("2026-01-03"), 200m, "paid"),
    new(104, 2, DateOnly.Parse("2026-01-04"), 80m, "cancelled"),
    new(105, 3, DateOnly.Parse("2026-02-01"), 120m, "paid"),
    new(106, 3, DateOnly.Parse("2026-02-03"), 120m, "paid"),
    new(107, 1, DateOnly.Parse("2026-02-03"), 40m, "pending"),
    new(108, 5, DateOnly.Parse("2026-02-04"), 50m, "cancelled")
];

var paid = orders.Where(o => o.Status == "paid").ToArray();
var rows = paid.GroupBy(o => o.OrderedOn.ToString("yyyy-MM")).OrderBy(g => g.Key).SelectMany(g =>
    g.GroupBy(o => o.CustomerId).OrderBy(c => c.Key).Select(c => new { month = (string?)g.Key, customer_id = (int?)c.Key, level = "customer", revenue = c.Sum(o => o.Total) })
    .Concat(new[] { new { month = (string?)g.Key, customer_id = (int?)null, level = "month", revenue = g.Sum(o => o.Total) } }));
var result = rows.Concat(new[] { new { month = (string?)null, customer_id = (int?)null, level = "total", revenue = paid.Sum(o => o.Total) } }).ToArray();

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
