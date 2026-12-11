using Beat_Legend.Core.Services;
using Microsoft.Maui.Storage;

public class StockageJetonsPreferences : IStockageJetons
{
    public Task SauverAsync(string cle, string valeur)
    {
        Preferences.Set(cle, valeur);
        return Task.CompletedTask;
    }

    public Task<string?> LireAsync(string cle)
        => Task.FromResult(Preferences.ContainsKey(cle) ? Preferences.Get(cle, "") : null);

    public Task SupprimerAsync(string cle)
    {
        Preferences.Remove(cle);
        return Task.CompletedTask;
    }
}