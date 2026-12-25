using System.ComponentModel.DataAnnotations;

namespace RiversideGym.Web.Services;

/// <summary>Where the legacy Web Forms app runs, for links to modules that have not moved yet.</summary>
public sealed class LegacyAppOptions
{
    public const string Section = "LegacyApp";

    [Required]
    [Url]
    public string BaseUrl { get; set; } = "";

    public string PageUrl(string page) => $"{BaseUrl.TrimEnd('/')}/{page}";
}
