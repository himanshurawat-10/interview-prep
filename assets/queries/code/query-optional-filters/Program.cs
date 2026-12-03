using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Customer[] customers =
[
    new(1, "Ada", "London"),
    new(2, "Bo", "London"),
    new(3, "Cy", "Paris"),
    new(4, "Di", "Berlin"),
    new(5, "Eli", "Paris")
];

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

string? city = null; decimal minimum = 100m;
var totals = customers.GroupJoin(orders.Where(o => o.Status == "paid"), c => c.Id, o => o.CustomerId,
    (c, g) => new { c.Id, c.Name, c.City, Revenue = g.Sum(o => o.Total) });
if (city is not null) totals = totals.Where(c => c.City == city);
var result = totals.Where(c => c.Revenue >= minimum).OrderBy(c => c.Id)
    .Select(c => new { id = c.Id, name = c.Name, revenue = c.Revenue }).ToArray();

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
