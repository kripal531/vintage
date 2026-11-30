using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Vintage.Application.Common;

public class NotFoundException(string message) : Exception(message);

public class ConflictException(string message) : Exception(message);

/// <summary>Business-rule validation failure; mapped to HTTP 400 with field errors.</summary>
public class AppValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public AppValidationException(string field, string message) : base(message)
        => Errors = new Dictionary<string, string[]> { [field] = [message] };

    public AppValidationException(IDictionary<string, string[]> errors) : base("One or more validation errors occurred.")
        => Errors = errors;
}

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public class PageQuery
{
    private int _page = 1;
    private int _pageSize = 20;
    public int Page { get => _page; set => _page = Math.Max(1, value); }
    public int PageSize { get => _pageSize; set => _pageSize = Math.Clamp(value, 1, 100); }
    public string? Search { get; set; }
    public int Skip => (Page - 1) * PageSize;
}

public static partial class Text
{
    [GeneratedRegex("[^a-z0-9]+")] private static partial Regex NonAlnum();

    public static string Slugify(string input)
    {
        var normalized = input.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in normalized)
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
        var slug = NonAlnum().Replace(sb.ToString().ToLowerInvariant(), "-").Trim('-');
        return slug.Length > 120 ? slug[..120].Trim('-') : slug;
    }

    /// <summary>Uses the supplied slug if present, otherwise derives one from the fallback text.</summary>
    public static string ResolveSlug(string? slug, string fallback)
    {
        var s = Slugify(string.IsNullOrWhiteSpace(slug) ? fallback : slug);
        if (s.Length == 0) throw new AppValidationException("slug", "A URL slug could not be generated. Please provide one.");
        return s;
    }

    public static List<string> CleanList(IEnumerable<string>? items) =>
        (items ?? []).Select(i => i.Trim()).Where(i => i.Length > 0).Distinct().ToList();

    public static string? NullIfEmpty(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private const string RefAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string RandomCode(int length)
    {
        Span<char> chars = stackalloc char[length];
        for (var i = 0; i < length; i++) chars[i] = RefAlphabet[RandomNumberGenerator.GetInt32(RefAlphabet.Length)];
        return new string(chars);
    }
}
