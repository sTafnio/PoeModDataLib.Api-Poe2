using System.Collections.Generic;

namespace PoeModDataLib.Api;

/// <summary>
/// Public, read-only query surface over the RePoE-fork PoE2 dataset.
///
/// Other plugins reference <c>PoeModDataLib.Api.dll</c> and reach this through
/// <see cref="PoeModData.Instance"/> - a single shared instance per HUD process (one download, one
/// parse, shared by every consumer).
///
/// PoE2 has no influences, essences-as-forced-mods, fossils, crafting bench or cluster jewels, so those
/// PoE1 query families are gone. What it does have is a second explicit pool per base - the "desecrated"
/// (abyssal) mod domain - which the eligibility queries expose through their <c>domain</c> parameter.
/// </summary>
public interface IPoeModData
{
    /// <summary>Game build of the loaded dataset (RePoE-fork <c>version.txt</c>), or null if not loaded yet.</summary>
    string DataVersion { get; }

    /// <summary>True once the dataset is downloaded, parsed and ready to query.</summary>
    bool IsReady { get; }

    /// <summary>Human-readable one-line status for the settings panel and diagnostics.</summary>
    string Status { get; }

    // ---- Bases ----

    /// <summary>The base item at <paramref name="metadataPath"/>, or null if unknown / not ready.</summary>
    BaseInfo GetBase(string metadataPath);

    /// <summary>First base with this display name (case-insensitive), or null.</summary>
    BaseInfo FindBaseByName(string name);

    /// <summary>All bases of an item class (e.g. "Body Armour", "Ring"); empty if none / not ready.</summary>
    IReadOnlyList<BaseInfo> BasesOfClass(string itemClass);

    /// <summary>All item classes that have bases, sorted.</summary>
    IReadOnlyList<string> ItemClasses();

    /// <summary>The skills a base can grant, resolved to display names, in the data's order. Empty for the
    /// usual base; one entry for wands/staves; several for the variant amulets (Absent/Portent/Lament), of
    /// which a live item carries exactly one. Empty if unknown / not ready.</summary>
    IReadOnlyList<GrantedSkillOption> GrantedSkillOptions(string basePath);

    /// <summary>Display name of a skill gem by its metadata path (case-insensitive), or null.</summary>
    string SkillName(string gemPath);

    // ---- Mods ----

    /// <summary>The mod with this id (e.g. "Strength1"), or null if unknown / not ready.</summary>
    ModInfo GetMod(string id);

    /// <summary>All mods of a generation type ("prefix", "suffix", "corrupted", …), optionally restricted to
    /// one mod domain ("item", "flask", "desecrated", …). For building mod ladders.</summary>
    IReadOnlyList<ModInfo> ModsOfGenerationType(string generationType, string domain = null);

    /// <summary>The resolved spawn weight of a mod on an item with the given tag set (0 = cannot roll). The
    /// single source of truth for spawn-weight eligibility - consumers delegate here instead of reimplementing it.</summary>
    int SpawnWeight(string modId, IReadOnlyCollection<string> tags);

    // ---- Eligibility ----

    /// <summary>
    /// The mods that can roll on a base, with each mod's spawn weight and its probability within its
    /// generation type. Optionally restrict to one generation type ("prefix"/"suffix"/"corrupted"/…), drop
    /// mods above <paramref name="itemLevel"/>, or pass a mod <paramref name="domain"/> to resolve a pool
    /// other than the base's own (e.g. "desecrated" for the abyssal mods a base can receive). Spawn-weight
    /// engine over the base's tags. Empty if not ready.
    /// </summary>
    IReadOnlyList<EligibleMod> EligibleMods(string basePath, string generationType = null, int? itemLevel = null, string domain = null);

    /// <summary>The base's implicit modifiers, resolved to mods. Empty if none / not ready.</summary>
    IReadOnlyList<ModInfo> ImplicitMods(string basePath);

    /// <summary>True if the mod is flagged essence-only in the data (never rolls normally).</summary>
    bool IsEssenceMod(string modId);

    /// <summary>Runtime classification of a mod for matching a live item's mod against a requirement.</summary>
    ModClassification ClassifyMod(string modId);

    // ---- Stat translation ----

    /// <summary>Renders a set of stat id -> value into item text lines (multi-id lines are rendered once,
    /// hidden stats omitted, PoE2 <c>[Term|Text]</c> markup stripped). Empty if not ready.</summary>
    IReadOnlyList<StatLine> TranslateStats(IReadOnlyDictionary<string, double> statValues);

    /// <summary>Convenience: the line a single stat renders to at <paramref name="value"/>, or null.</summary>
    string TranslateStat(string statId, double value);

    /// <summary>Reverse: the stat ids (and parsed numbers) a rendered item line maps to; empty if none.</summary>
    IReadOnlyList<StatTextMatch> MatchStatText(string renderedLine);

    /// <summary>The official trade-API stat id for a stat id (e.g. "explicit.stat_…"), or null.</summary>
    string TradeStatId(string statId);

    // ---- Tier ladders ----

    /// <summary>Every mod sharing a group (a mutually-exclusive family), ordered low -> high required level
    /// (i.e. worst -> best tier). Empty if unknown / not ready.</summary>
    IReadOnlyList<ModInfo> ModGroup(string group);

    /// <summary>The tier a mod occupies among its family's tiers eligible on a base (Tier 1 = best), or null
    /// if the mod can't roll there. Ranks within the mod's own domain pool (a desecrated mod ranks among the
    /// desecrated ladder). The join from a live item: pass the item's base path and the mod's id (which
    /// equals ExileCore2's mod Key).</summary>
    ModTierInfo TierOf(string basePath, string modId);

    /// <summary>The full PoeDB-style modifier table for a base: every eligible prefix and suffix mod family,
    /// each as a tier ladder (Tier 1 = best) in English with ilvl, weight and probability. Optionally gated
    /// to an item level, or resolved in another mod <paramref name="domain"/> ("desecrated"). Null if not
    /// ready; empty sections if the base is uncraftable.</summary>
    ModTable GetModTable(string basePath, int? itemLevel = null, string domain = null);

    /// <summary>The eligible mod families on a base for one generation type ("prefix"/"suffix"/…), optionally
    /// resolved in another mod <paramref name="domain"/> ("desecrated"). Each family is a tier ladder. The
    /// building block behind the picker's sections.</summary>
    IReadOnlyList<ModFamily> ModFamiliesFor(string basePath, string generationType, string domain = null);
}
