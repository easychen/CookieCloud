/// <summary>The site context that isolates a partitioned cookie.</summary>
/// <param name="TopLevelSite">The top-level site associated with this partition.</param>
/// <param name="HasCrossSiteAncestor">Whether an ancestor frame is cross-site.</param>
public sealed record CookiePartitionKey(string? TopLevelSite, bool? HasCrossSiteAncestor);
