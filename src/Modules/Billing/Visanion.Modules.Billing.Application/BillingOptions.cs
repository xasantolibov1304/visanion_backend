namespace Visanion.Modules.Billing.Application;

public sealed class BillingOptions
{
    public const string SectionName = "Billing";

    public int TrialInterviews { get; init; } = 1;

    public Dictionary<string, ModelPrice> ModelPrices { get; init; } = [];
}

public sealed class ModelPrice
{
    public decimal InputPerMillion { get; init; }

    public decimal OutputPerMillion { get; init; }

    public decimal CacheReadPerMillion { get; init; }

    public decimal CacheWritePerMillion { get; init; }
}
