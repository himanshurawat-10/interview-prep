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

Prospect[] prospects =
[
    new(2, "Bo"),
    new(3, "Cy"),
    new(6, "Fay")
];

var customerById = customers.ToDictionary(c => c.Id);
var prospectById = prospects.ToDictionary(p => p.Id);
var result = customers.Select(c => c.Id).Union(prospects.Select(p => p.Id)).OrderBy(id => id)
    .Select(id => new { id, customer = customerById.GetValueOrDefault(id)?.Name,
                            prospect = prospectById.GetValueOrDefault(id)?.Name }).ToArray();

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
