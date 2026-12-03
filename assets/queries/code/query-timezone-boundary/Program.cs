using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

TimestampEvent[] timestamp_events =
[
    new(1, DateTimeOffset.Parse("2026-11-01T05:30:00Z")),
    new(2, DateTimeOffset.Parse("2026-11-01T06:30:00Z")),
    new(3, DateTimeOffset.Parse("2026-11-02T04:30:00Z")),
    new(4, DateTimeOffset.Parse("2026-11-02T05:30:00Z"))
];

var start = DateTimeOffset.Parse("2026-11-01T04:00:00Z");
var end = DateTimeOffset.Parse("2026-11-02T05:00:00Z");
var result = timestamp_events.Where(e => e.OccurredAt >= start && e.OccurredAt < end)
    .OrderBy(e => e.OccurredAt).ThenBy(e => e.Id).Select(e => new { id = e.Id }).ToArray();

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
