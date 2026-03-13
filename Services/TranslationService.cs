namespace TicketResolverBase.Services;

public class TranslationService
{
    private static readonly string[] FrenchWords =
    {
        "le ", "la ", "les ", "de ", "du ", "des ", "un ", "une ",
        "je ", "mon ", "ma ", "est ", "pas ", "avec ", "pour ", "dans ",
        "problème", "erreur", "aide", "réseau", "ordinateur", "accès",
        "logiciel", "matériel", "mot de passe", "fonctionne"
    };

    public string DetectLanguage(string text)
    {
        var lower = text.ToLower();
        int score = FrenchWords.Count(w => lower.Contains(w));
        return score >= 2 ? "fr" : "en";
    }

    public Task<string> TranslateAsync(string text, string targetLang)
    {
        // Swap in Azure Translator or DeepL API here for production.
        // MVP: common IT term dictionary to demonstrate bilingual architecture.
        var enFr = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["password"] = "mot de passe", ["network"] = "réseau",
            ["printer"]  = "imprimante",   ["computer"] = "ordinateur",
            ["error"]    = "erreur",       ["access"]   = "accès",
            ["software"] = "logiciel",     ["hardware"] = "matériel",
            ["not working"] = "ne fonctionne pas",
            ["help"]     = "aide",         ["problem"]  = "problème",
            ["slow"]     = "lent",         ["update"]   = "mise à jour",
            ["install"]  = "installer",    ["login"]    = "connexion"
        };
        var frEn = enFr.ToDictionary(kv => kv.Value, kv => kv.Key, StringComparer.OrdinalIgnoreCase);
        var dict = targetLang == "fr" ? enFr : frEn;
        string result = text;
        foreach (var (k, v) in dict)
            result = result.Replace(k, v, StringComparison.OrdinalIgnoreCase);
        string prefix = targetLang == "fr" ? "[FR] " : "[EN] ";
        return Task.FromResult(prefix + result);
    }
}
