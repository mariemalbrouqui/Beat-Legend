using System;
using System.Collections.Generic;
using System.Text;

namespace Beat_Legend.Core.Services
{
    public interface IStockageJetons
    {
        Task SauverAsync(string cle, string valeur);
        Task<string?> LireAsync(string cle);
        Task SupprimerAsync(string cle);
    }
}
