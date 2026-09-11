using System.Collections.Generic;

namespace PoeModDataLib.Api;

// Public, read-only projections returned by the query API. These are stable, clean shapes - consumers
// never see the raw generated DTOs in Model/.

/// <summary>One rolled stat of a mod: the stat id and its inclusive roll range for this tier.</summary>
public sealed record StatRange(string Id, int Min, int Max);

/// <summary>A tag/weight entry: this mod can roll at <paramref name="Weight"/> on items carrying the tag
/// (first-match-wins; weight 0 blocks). Order is significant.</summary>
public sealed record SpawnWeight(string Tag, int Weight);

/// <summary>Attribute/level requirements to use a base item (null fields are 0).</summary>
public sealed record ItemRequirements(int Strength, int Dexterity, int Intelligence, int Level);

/// <summary>A modifier from mods.json. <see cref="Text"/> has the PoE2 <c>[Term|Text]</c> markup stripped.</summary>
public sealed record ModInfo(
    string Id,
    string Name,
    string Domain,                         // "item", "flask", "misc" (jewels), "area" (waystones), "desecrated", …
    string GenerationType,                 // "prefix", "suffix", "unique", "corrupted", …
    IReadOnlyList<string> Groups,          // mutually-exclusive families (one per group at a time)
    string Type,
    bool IsEssenceOnly,
    int RequiredLevel,
    IReadOnlyList<string> AddsTags,
    IReadOnlyList<string> ImplicitTags,
    IReadOnlyList<SpawnWeight> SpawnWeights,
    IReadOnlyList<StatRange> Stats,
    string Text);

/// <summary>Selected fields from a base item's "properties" block (base_items.json). For currency the
/// <paramref name="Directions"/> text is the cleanest "what does this do" signal - e.g. "Right click this
/// item then left click a rare item to apply it." Null for bases with no properties block.</summary>
public sealed record ItemProperties(string Description, string Directions, int StackSize);

/// <summary>A base item type from base_items.json.</summary>
public sealed record BaseInfo(
    string Path,                           // metadata path (the id used across the API)
    string Name,
    string ItemClass,
    string Domain,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> Implicits,
    int DropLevel,
    ItemRequirements Requirements,         // null for items without requirements (e.g. currency)
    string ReleaseState,
    ItemProperties Properties,             // null for bases with no "properties" block
    IReadOnlyList<string> SkillsGranted);  // gem metadata paths the base grants a skill from (see below)

/// <summary>One skill a base can grant. Most bases grant none; wands and staves grant a fixed one; the
/// Absent, Portent and Lament Amulets roll ONE of several when the item is created (it is not a mod and
/// cannot be rerolled), so a list of several options means "variant base". <see cref="GemPath"/> is the
/// gem's metadata path, which is also what a live item's granted-skill entity reports as its path.</summary>
public sealed record GrantedSkillOption(string GemPath, string Name);

/// <summary>
/// A mod that can roll on a given base, with the spawn weight that applies to that base and its
/// probability within its generation type (weight / sum of weights of the same generation type in the
/// returned pool).
/// </summary>
public sealed record EligibleMod(
    string ModId,
    string GenerationType,
    string Group,
    int Weight,
    double Probability,
    ModInfo Mod);

/// <summary>Where a mod ranks among its family's tiers eligible on a base (Tier 1 = best/highest).</summary>
public sealed record ModTierInfo(int Tier, int OfTiers, ModInfo Mod);

// PoeDB-style "modifiers for this base" view: a base -> prefix/suffix sections -> mod families -> tiers.

/// <summary>One tier row in a mod family (Tier 1 = best). <see cref="Text"/> is RePoE's English range text
/// (e.g. "+(175-189) to maximum Life").</summary>
public sealed record ModTierRow(
    int Tier,
    string ModId,
    string Name,                  // affix name, e.g. "Prime", "of the Brute"
    int RequiredLevel,            // item level the tier needs
    int Weight,
    double Probability,
    string Text);

/// <summary>A mod family (one group = a mutually-exclusive ladder), with its tiers best-first.</summary>
public sealed record ModFamily(
    string Group,
    string Display,               // English label with rolls stripped, e.g. "+# to maximum Life"
    IReadOnlyList<ModTierRow> Tiers);

/// <summary>Every prefix and suffix mod family that can roll on a base, each a tier ladder.</summary>
public sealed record ModTable(
    string BasePath,
    IReadOnlyList<ModFamily> Prefixes,
    IReadOnlyList<ModFamily> Suffixes);

/// <summary>A rendered translation line and the stat ids it covers.</summary>
public sealed record StatLine(string Text, IReadOnlyList<string> StatIds);

/// <summary>A reverse match: the stat ids a rendered line maps to, the numbers parsed from it (in
/// placeholder order), and the trade-API stat id if any.</summary>
public sealed record StatTextMatch(IReadOnlyList<string> StatIds, IReadOnlyList<double> Values, string TradeId);

/// <summary>Runtime classification of a mod (for matching a live item's mod against a requirement):
/// its family, slot, domain, a local/global-aware stat signature, and the essence flag.</summary>
public sealed record ModClassification(
    string ModId,
    string Group,
    string GenerationType,
    string Domain,                        // "item" / "flask" / "misc" / "area" / "desecrated" / …
    string StatSig,                       // "statId:L|statId2:G" (L=local, G=global)
    bool IsEssenceOnly,
    IReadOnlyList<string> StatIds,
    bool IsLocal);
