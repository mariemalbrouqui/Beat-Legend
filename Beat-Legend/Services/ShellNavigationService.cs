using Microsoft.Maui.Controls;

namespace Beat_Legend.Services;

public sealed class ShellNavigationService : INavigationService
{
    public Task AllerVersAsync(string route) => Shell.Current.GoToAsync(route);

    public Task<bool> ConfirmerAsync(string titre, string message, string oui, string non) =>
        Shell.Current.DisplayAlertAsync(titre, message, oui, non);
}
