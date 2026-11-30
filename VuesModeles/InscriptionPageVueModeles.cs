using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Beat_Legend.Services;

namespace Beat_Legend.VuesModeles;

public partial class InscriptionPageVueModeles : ObservableObject
{
    private static readonly Regex FormatIdentifiant = new("^[A-Za-z0-9_.-]{3,16}$");
    private readonly ServiceApi serviceApi = ServiceApi.Instance;

    [ObservableProperty] private string username = string.Empty;
    [ObservableProperty] private string password = string.Empty;
    [ObservableProperty] private string confirmationMotDePasse = string.Empty;
    [ObservableProperty] private string? messageErreur;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EstDisponible))]
    private bool estOccupe;

    public bool EstDisponible => !EstOccupe;

    [RelayCommand(CanExecute = nameof(PeutSInscrire))]
    private async Task InscrireAsync()
    {
        MessageErreur = string.Empty;

        if (!FormatIdentifiant.IsMatch(Username.Trim()))
        {
            MessageErreur = "Identifiant : 3 à 16 caractères (lettres, chiffres, _ . -)";
            return;
        }

        if (Password.Length < 12)
        {
            MessageErreur = "Mot de passe : 12 caractères minimum";
            return;
        }

        if (!Password.Any(char.IsUpper))
        {
            MessageErreur = "Le mot de passe doit contenir une majuscule";
            return;
        }

        if (!Password.Any(char.IsLower))
        {
            MessageErreur = "Le mot de passe doit contenir une minuscule";
            return;
        }

        if (!Password.Any(char.IsDigit))
        {
            MessageErreur = "Le mot de passe doit contenir un chiffre";
            return;
        }

        if (Password.All(char.IsLetterOrDigit))
        {
            MessageErreur = "Le mot de passe doit contenir un caractère spécial";
            return;
        }

        if (Password != ConfirmationMotDePasse)
        {
            MessageErreur = "Les mots de passe ne correspondent pas";
            return;
        }

        try
        {
            EstOccupe = true;
            string? erreur = await serviceApi.InscrireAsync(Username.Trim(), Password);

            MessageErreur = erreur ?? "Inscription réussie ! Vous pouvez maintenant vous connecter.";
        }
        finally
        {
            EstOccupe = false;
        }
    }

    private bool PeutSInscrire() => !EstOccupe;

    [RelayCommand]
    private Task AllerVersConnexionAsync() => Shell.Current.GoToAsync("..");
}
