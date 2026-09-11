using System.Text.RegularExpressions;

namespace PoeModDataLib.Api;

/// <summary>
/// PoE2 text helpers. The PoE2 game files wrap keyword references in markup - <c>[Armour|Armour]</c>,
/// <c>[ItemRarity|Rare]</c>, <c>[Evasion]</c> - which RePoE exports verbatim in mod text and stat
/// descriptions. The in-game item text shows only the display half, so everything the library hands out
/// (and everything it matches rendered lines against) goes through <see cref="StripMarkup"/>.
/// </summary>
public static class PoeText
{
    // "[Term|Shown]" -> "Shown";  "[Term]" -> "Term".
    private static readonly Regex Markup = new(@"\[([^\[\]|]*)\|([^\[\]]*)\]|\[([^\[\]|]*)\]", RegexOptions.Compiled);

    public static string StripMarkup(string s) =>
        string.IsNullOrEmpty(s) ? s : Markup.Replace(s, m => m.Groups[2].Success ? m.Groups[2].Value : m.Groups[3].Value);
}
