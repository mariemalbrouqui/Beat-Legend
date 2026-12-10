using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Beat_Legend.Core.Modeles
{
    public partial class Vitrine : ObservableObject
    {
        #region Attributs
        public int Index { get; init; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(EstVide))]
        private Carte? carte;

        public bool EstVide => Carte == null;
        #endregion

        #region Constructeurs
        #endregion

        #region Getters et Setters
        #endregion

        #region Méthodes
        #endregion

    }
}
