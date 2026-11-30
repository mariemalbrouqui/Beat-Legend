using System;
using System.Collections.Generic;
using System.Text;

namespace Beat_Legend.Modeles
{
    public class Profil
    {
        #region Attributs
        int id;
        string nom;
        int argent;
        List<Carte> collCartes = new();
        #endregion

        #region Constructeurs
        public Profil(int id, string nom, int argent)
        {
            this.id = id;
            this.nom = nom;
            this.argent = argent;
        }

        #endregion
        #region Getters/Setters
        public int Id { get => id; set => id = value; }
        public string Nom { get => nom; set => nom = value; }
        public int Argent { get => argent; set => argent = value; }
        public List<Carte> CollCartes { get => collCartes; set => collCartes = value; }
        #endregion

        #region Méthodes
        public bool PossedeCarte(string idCarte)
        {
            foreach (Carte carte in collCartes)
            {
                if (carte.Id == idCarte)
                {
                    return true;
                }
            }
            return false;
        }

        public void AjouterCarte(Carte carte)
        {
            if (!PossedeCarte(carte.Id))
            {
                collCartes.Add(carte);
            }
        }
        #endregion

    }
}
