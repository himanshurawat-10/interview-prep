using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Employee[] employees =
[
    new(1, "Asha", 1, 120m, null, "asha@example.com", DateOnly.Parse("2020-01-01")),
    new(2, "Ben", 1, 100m, 1, "ben@example.com", DateOnly.Parse("2021-02-01")),
    new(3, "Cara", 1, 100m, 1, "cara@example.com", DateOnly.Parse("2022-03-01")),
    new(4, "Dan", 2, 90m, null, "dup@example.com", DateOnly.Parse("2020-01-01")),
    new(5, "Eva", 2, 110m, 4, "dup@example.com", DateOnly.Parse("2023-01-01")),
    new(6, "Finn", 3, 70m, null, null, DateOnly.Parse("2022-01-01")),
    new(7, "Gia", null, 80m, 1, null, DateOnly.Parse("2024-01-01")),
    new(8, "Hari", 1, 90m, 2, "hari@example.com", DateOnly.Parse("2024-06-01"))
];

var result = employees.Where(e => e.DepartmentId.HasValue).GroupBy(e => e.DepartmentId!.Value)
    .OrderBy(g => g.Key).Select(g => { var a = g.Select(e => e.Salary).OrderBy(s => s).ToArray();
        decimal median = a.Length % 2 == 1 ? a[a.Length/2] : (a[a.Length/2-1] + a[a.Length/2]) / 2m;
        return new { department_id = g.Key, median_salary = Math.Round(median, 2, MidpointRounding.AwayFromZero) };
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
