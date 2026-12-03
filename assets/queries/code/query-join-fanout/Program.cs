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

OrderLine[] orderLines =
[
    new(1, 101, 1, 2, 30m),
    new(2, 101, 2, 1, 40m),
    new(3, 102, 1, 2, 30m),
    new(4, 103, 3, 2, 100m),
    new(5, 104, 2, 2, 40m),
    new(6, 105, 2, 3, 40m),
    new(7, 106, 1, 4, 30m),
    new(8, 107, 2, 1, 40m),
    new(9, 108, 4, 1, 50m)
];

Payment[] payments =
[
    new(1, 101, 60m),
    new(2, 101, 40m),
    new(3, 102, 60m),
    new(4, 103, 200m),
    new(5, 105, 120m),
    new(6, 106, 100m)
];

var linesByOrder = orderLines.GroupBy(l => l.OrderId).ToDictionary(g => g.Key, g => g.Sum(l => l.Quantity * l.UnitPrice));
var paymentsByOrder = payments.GroupBy(p => p.OrderId).ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));
var result = orders.OrderBy(o => o.Id).Select(o => new {
    id = o.Id, line_total = linesByOrder.GetValueOrDefault(o.Id), paid_total = paymentsByOrder.GetValueOrDefault(o.Id)
}).ToArray();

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
