using Beat_Legend.Core.Services;

namespace Beat_Legend.Tests;

public class StockageJetonsFaux : IStockageJetons
{
    private readonly Dictionary<string, string> _donnees = new();

    public Task SauverAsync(string cle, string valeur)
    {
        _donnees[cle] = valeur;
        return Task.CompletedTask;
    }

    public Task<string?> LireAsync(string cle)
    {
        _donnees.TryGetValue(cle, out var valeur);
        return Task.FromResult<string?>(valeur);
    }

    public Task SupprimerAsync(string cle)
    {
        _donnees.Remove(cle);
        return Task.CompletedTask;
    }
}