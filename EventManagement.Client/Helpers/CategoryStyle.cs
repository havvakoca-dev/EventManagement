namespace EventManagement.Client.Helpers;

public static class CategoryStyle
{
    private static readonly Dictionary<string, (string Icon, string Gradient)> Styles = new()
    {
        ["Concert"] = ("bi-music-note-beamed", "linear-gradient(135deg, #7c3aed, #db2777)"),
        ["Conference"] = ("bi-mic", "linear-gradient(135deg, #2563eb, #0891b2)"),
        ["Workshop"] = ("bi-tools", "linear-gradient(135deg, #ea580c, #f59e0b)"),
        ["Sports"] = ("bi-trophy", "linear-gradient(135deg, #16a34a, #0d9488)"),
        ["Exhibition"] = ("bi-easel", "linear-gradient(135deg, #db2777, #f472b6)"),
        ["Networking"] = ("bi-people", "linear-gradient(135deg, #4f46e5, #7c3aed)"),
        ["Festival"] = ("bi-stars", "linear-gradient(135deg, #f59e0b, #ef4444)"),
        ["Charity"] = ("bi-heart", "linear-gradient(135deg, #e11d48, #fb7185)"),
        ["Theatre"] = ("bi-film", "linear-gradient(135deg, #1e1b4b, #4338ca)"),
        ["Other"] = ("bi-three-dots", "linear-gradient(135deg, #475569, #94a3b8)"),
    };

    private static readonly (string Icon, string Gradient) Fallback = Styles["Other"];

    public static IReadOnlyCollection<string> Names => Styles.Keys;
    public static (string Icon, string Gradient) GetStyle(string categoryName) =>
        Styles.TryGetValue(categoryName, out var style) ? style : Fallback;
}