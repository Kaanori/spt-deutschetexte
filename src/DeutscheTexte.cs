using System.Reflection;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Common.Models.Logging;

namespace DeutscheTexte;

/// <summary>
/// Adds German texts for items, quests, menus and trader conversations.
///
/// Why as a mod and not directly in the database? The files under
/// SPT_Data/database are checksum-protected (checks.dat) - whoever changes them
/// can no longer start the server. The locale table is also
/// loaded lazily, so this mod hooks in with a transformer:
/// it only runs when SPT actually reads the German locale file.
///
/// Conversations are a separate case since SPT 5.0: their lines are not in the
/// locale files but inside templates/dialogue.json, with one table per language.
/// The German table there is a plain copy of the English one.
/// Quests carry their own texts in the same way (templates/quests.json).
/// </summary>
public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.kaan.deutschetexte";
    public string Name { get; init; } = "Deutsche Texte";
    public string Author { get; init; } = "Kaan";
    public List<string>? Contributors { get; init; }
    public bool HasPrepatcher { get; init; } = false;
    public SemanticVersioning.Version Version { get; init; } = new(2, 0, 0);
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public bool? IsBundleMod { get; init; } = false;
    public string? License { get; init; } = "MIT";
}

[Injectable]
public class DeutscheTexte(
    ISptLogger<DeutscheTexte> logger,
    ModHelper modHelper,
    LocaleTable localeTable,
    TemplateTable templateTable) : IOnLoad
{
    private const string Language = "ge";
    private const string TextFile = "texte-ge.json";
    private const string DialogueFile = "gespraeche-ge.json";
    private const string QuestFile = "aufgaben-ge.json";

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var folder = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        SetTexts(folder);
        SetDialogues(folder);
        SetQuests(folder);
        return Task.CompletedTask;
    }

    private void SetTexts(string folder)
    {
        var texts = modHelper.GetJsonDataFromFile<Dictionary<string, string>>(folder, TextFile);
        if (texts is null || texts.Count == 0)
        {
            logger.Warning($"[Deutsche Texte] {TextFile} is empty - texts stay unchanged.");
            return;
        }

        if (!localeTable.Global.TryGetValue(Language, out var localeFile))
        {
            logger.Warning($"[Deutsche Texte] Language '{Language}' does not exist - texts stay unchanged.");
            return;
        }

        localeFile.AddTransformer(loaded =>
        {
            if (loaded is null)
            {
                return loaded;
            }

            var dictionary = (Dictionary<string, string>)(object)loaded;
            foreach (var (key, text) in texts)
            {
                dictionary[key] = text;
            }

            return loaded;
        });

        logger.Success($"[Deutsche Texte] {texts.Count} texts set to German");
    }

    private void SetDialogues(string folder)
    {
        var lines = modHelper.GetJsonDataFromFile<Dictionary<string, string>>(folder, DialogueFile);
        if (lines is null || lines.Count == 0)
        {
            logger.Warning($"[Deutsche Texte] {DialogueFile} is empty - conversations stay unchanged.");
            return;
        }

        var count = 0;
        foreach (var element in templateTable.Dialogue?.Elements ?? [])
        {
            // A few conversations have no texts at all.
            if (element.LocalizationDictionary is null
                || !element.LocalizationDictionary.TryGetValue(Language, out var table))
            {
                continue;
            }

            foreach (var id in table.Keys.ToList())
            {
                if (lines.TryGetValue(id.ToString(), out var text))
                {
                    table[id] = text;
                    count++;
                }
            }
        }

        logger.Success($"[Deutsche Texte] {count} conversation lines set to German");
    }

    private void SetQuests(string folder)
    {
        var texts = modHelper.GetJsonDataFromFile<Dictionary<string, string>>(folder, QuestFile);
        if (texts is null || texts.Count == 0)
        {
            logger.Warning($"[Deutsche Texte] {QuestFile} is empty - quest texts stay unchanged.");
            return;
        }

        var count = 0;
        foreach (var quest in templateTable.Quests.Values)
        {
            if (quest.Localization is null || !quest.Localization.TryGetValue(Language, out var table))
            {
                continue;
            }

            foreach (var key in table.Keys.ToList())
            {
                if (texts.TryGetValue(key, out var text))
                {
                    table[key] = text;
                    count++;
                }
            }
        }

        logger.Success($"[Deutsche Texte] {count} quest texts set to German");
    }
}
