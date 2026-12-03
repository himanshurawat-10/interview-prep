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

Product[] products =
[
    new(1, "Keyboard", "Tech", 30m),
    new(2, "Book", "Books", 40m),
    new(3, "Monitor", "Tech", 100m),
    new(4, "Bag", "Other", 50m),
    new(5, "Pen", "Books", 5m)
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

int[] required = [1, 2];
var purchases = (from o in orders where o.Status == "paid"
                 join l in orderLines on o.Id equals l.OrderId
                 select new { o.CustomerId, l.ProductId }).ToArray();
var result = customers.Where(c => required.All(productId => purchases.Any(p => p.CustomerId == c.Id && p.ProductId == productId)))
    .OrderBy(c => c.Id).Select(c => new { id = c.Id, name = c.Name }).ToArray();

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
