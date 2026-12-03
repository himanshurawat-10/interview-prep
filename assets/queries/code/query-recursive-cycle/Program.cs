using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

GraphEdge[] graph_edges =
[
    new(1, 2),
    new(2, 3),
    new(3, 1),
    new(2, 4)
];

var byParent = graph_edges.ToLookup(e => e.ParentId,e => e.ChildId);
var queue = new Queue<(int node,int depth)>(); queue.Enqueue((1,0));
var visited = new HashSet<int>(); var found = new List<(int node,int depth)>();
while (queue.TryDequeue(out var item)) {
    if (!visited.Add(item.node)) continue;
    found.Add(item);
    foreach (int child in byParent[item.node]) queue.Enqueue((child,item.depth+1));
}
var result = found.OrderBy(x => x.depth).ThenBy(x => x.node).Select(x => new { node_id = x.node, depth = x.depth }).ToArray();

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
