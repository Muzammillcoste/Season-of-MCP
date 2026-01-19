namespace MyMonkeyApp;

/// <summary>
/// Represents a monkey species or individual with geographic and population data.
/// </summary>
public class Monkey
{
    /// <summary>
    /// Gets or sets the name of the monkey species or individual.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the geographic location or region where the monkey is found.
    /// </summary>
    public string Location { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the detailed description of the monkey species.
    /// </summary>
    public string Details { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the URL to an image of the monkey.
    /// </summary>
    public string Image { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the population count or estimate for the monkey species.
    /// </summary>
    public int Population { get; set; }

    /// <summary>
    /// Gets or sets the latitude coordinate for the monkey's location.
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// Gets or sets the longitude coordinate for the monkey's location.
    /// </summary>
    public double Longitude { get; set; }
}
