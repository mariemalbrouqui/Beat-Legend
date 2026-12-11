using Beat_Legend.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Beat_Legend.Services
{
    public class StockageJetonsSecurise : IStockageJetons
    {
        public Task SauverAsync(string cle, string valeur) => SecureStorage.Default.SetAsync(cle, valeur);
        public Task<string?> LireAsync(string cle) => SecureStorage.Default.GetAsync(cle);
        public Task SupprimerAsync(string cle) { SecureStorage.Default.Remove(cle); return Task.CompletedTask; }
    }
}
