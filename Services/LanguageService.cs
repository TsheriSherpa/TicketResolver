namespace TicketResolverBase.Services;

public class LanguageService
{
    public string CurrentLang { get; private set; } = "en";
    public event Action? OnChange;

    public void SetLanguage(string lang)
    {
        CurrentLang = lang;
        OnChange?.Invoke();
    }

    public string Get(string key) =>
        CurrentLang == "fr" ? _fr.GetValueOrDefault(key, key) : _en.GetValueOrDefault(key, key);

    private static readonly Dictionary<string, string> _en = new()
    {
        ["AppTitle"] = "TicketResolver",
        ["AppSubtitle"] = "IT Support Ticket Management",
        ["Home"] = "Home",
        ["NewTicket"] = "New Ticket",
        ["AllTickets"] = "All Tickets",
        ["MyTickets"] = "My Tickets",
        ["Logout"] = "Logout",
        ["Login"] = "Login",
        ["Signup"] = "Sign Up",
        ["Dashboard"] = "Dashboard",
        ["Title"] = "Title",
        ["Description"] = "Description",
        ["Category"] = "Category",
        ["Priority"] = "Priority",
        ["Status"] = "Status",
        ["Submitted"] = "Submitted",
        ["Translation"] = "Translation",
        ["Original"] = "Original",
        ["ResolutionNotes"] = "Resolution Notes",
        ["Submit"] = "Submit Ticket",
        ["Update"] = "Update Status",
        ["Delete"] = "Delete",
        ["ViewDetails"] = "View Details",
        ["Back"] = "Back",
        ["Open"] = "Open",
        ["InProgress"] = "In Progress",
        ["Complete"] = "Complete",
        ["Low"] = "Low",
        ["Medium"] = "Medium",
        ["High"] = "High",
        ["Critical"] = "Critical",
        ["Hardware"] = "Hardware",
        ["Software"] = "Software",
        ["Network"] = "Network",
        ["Access"] = "Access / Permissions",
        ["Other"] = "Other",
        ["Total"] = "Total",
        ["NoTickets"] = "No tickets found.",
        ["SubmitSuccess"] = "Ticket submitted successfully.",
        ["TitlePlaceholder"] = "Brief description of the issue",
        ["DescriptionPlaceholder"] = "Describe the problem in detail...",
        ["TicketNumber"] = "Ticket #",
        ["SubmittedBy"] = "Submitted by",
        ["Filter"] = "Filter",
        ["AllStatuses"] = "All Statuses",
        ["ResolutionNotes"] = "Resolution Notes",
        ["FullName"] = "Full Name",
        ["Email"] = "Email",
        ["Password"] = "Password",
    };

    private static readonly Dictionary<string, string> _fr = new()
    {
        ["AppTitle"] = "TicketResolver",
        ["AppSubtitle"] = "Gestion des billets de soutien informatique",
        ["Home"] = "Accueil",
        ["NewTicket"] = "Nouveau billet",
        ["AllTickets"] = "Tous les billets",
        ["MyTickets"] = "Mes billets",
        ["Logout"] = "Déconnexion",
        ["Login"] = "Connexion",
        ["Signup"] = "S'inscrire",
        ["Dashboard"] = "Tableau de bord",
        ["Title"] = "Titre",
        ["Description"] = "Description",
        ["Category"] = "Catégorie",
        ["Priority"] = "Priorité",
        ["Status"] = "Statut",
        ["Submitted"] = "Soumis le",
        ["Translation"] = "Traduction",
        ["Original"] = "Original",
        ["ResolutionNotes"] = "Notes de résolution",
        ["Submit"] = "Soumettre le billet",
        ["Update"] = "Mettre à jour",
        ["Delete"] = "Supprimer",
        ["ViewDetails"] = "Voir les détails",
        ["Back"] = "Retour",
        ["Open"] = "Ouvert",
        ["InProgress"] = "En cours",
        ["Complete"] = "Terminé",
        ["Low"] = "Faible",
        ["Medium"] = "Moyen",
        ["High"] = "Élevé",
        ["Critical"] = "Critique",
        ["Hardware"] = "Matériel",
        ["Software"] = "Logiciel",
        ["Network"] = "Réseau",
        ["Access"] = "Accès / Permissions",
        ["Other"] = "Autre",
        ["Total"] = "Total",
        ["NoTickets"] = "Aucun billet trouvé.",
        ["SubmitSuccess"] = "Billet soumis avec succès.",
        ["TitlePlaceholder"] = "Brève description du problème",
        ["DescriptionPlaceholder"] = "Décrivez le problème en détail...",
        ["TicketNumber"] = "Billet #",
        ["SubmittedBy"] = "Soumis par",
        ["Filter"] = "Filtrer",
        ["AllStatuses"] = "Tous les statuts",
        ["FullName"] = "Nom complet",
        ["Email"] = "Courriel",
        ["Password"] = "Mot de passe",
    };
}