using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using Dalamud.Plugin;

namespace Artisan;

internal static class Loc
{
    private static IDalamudPluginInterface? pluginInterface;
    private static IReadOnlyDictionary<string, string>? catalog;
    private static volatile bool active;

    public static bool IsTraditionalChinese => active;

    public static void Init(IDalamudPluginInterface pluginInterface)
    {
        Dispose();
        var assembly = typeof(Loc).Assembly;
        var resource = assembly.GetManifestResourceNames()
            .SingleOrDefault(name => name.EndsWith("Localization.zh-TW.json", StringComparison.Ordinal));
        if (resource is not null)
        {
            using var stream = assembly.GetManifestResourceStream(resource)!;
            catalog = JsonSerializer.Deserialize<Dictionary<string, string>>(stream);
        }

        Loc.pluginInterface = pluginInterface;
        pluginInterface.LanguageChanged += OnLanguageChanged;
        OnLanguageChanged(pluginInterface.UiLanguage);
    }

    public static void Dispose()
    {
        if (pluginInterface is not null)
            pluginInterface.LanguageChanged -= OnLanguageChanged;
        pluginInterface = null;
        active = false;
        catalog = null;
    }

    public static string T(string english)
    {
        var translations = catalog;
        if (!active || translations is null)
            return english;

        var suffix = english.IndexOf("##", StringComparison.Ordinal);
        var key = suffix < 0 ? english : english[..suffix];
        if (key.Contains('\r'))
            key = key.Replace("\r\n", "\n").Replace('\r', '\n');
        if (key.Length == 0 || !translations.TryGetValue(key, out var translated))
            return english;

        return suffix < 0 ? translated : translated + english[suffix..];
    }

    // For a label that is also an ImGui ID (window, tab, popup, combo item, header): the English stays
    // exactly as it was, so English IDs and saved window state do not change; the translation keeps the
    // English as its ID, so it stays stable while the language is tw.
    public static string Label(string english)
    {
        var translated = T(english);
        return ReferenceEquals(translated, english) || translated == english ? english : translated + "###" + english;
    }

    public static string F(string englishTemplate, params object?[] args) =>
        string.Format(CultureInfo.CurrentCulture, T(englishTemplate), args);

    // A solver's Name stays English because the Artisan.ChangeSolver IPC matches it (ICE sends "Macro: <name>").
    // Macro and script names carry the user's own name after the prefix, so only the prefix is translated.
    public static string SolverName(string name)
    {
        if (name.StartsWith("Macro: ", StringComparison.Ordinal))
            return F("Macro: {0}", name["Macro: ".Length..]);
        if (name.StartsWith("Script: ", StringComparison.Ordinal))
            return F("Script: {0}", name["Script: ".Length..]);
        return T(name);
    }

    public static string SolverLabel(string name)
    {
        var translated = SolverName(name);
        return translated == name ? name : translated + "###" + name;
    }

    private static void OnLanguageChanged(string language) => active = language == "tw";
}
