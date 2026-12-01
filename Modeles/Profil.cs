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
        string token;
        List<Carte> collCartes = new();
        #endregion

        #region Constructeurs
        public Profil()
        {
        }
        public Profil(int id, string nom, int argent, string token)
        {
            this.id = id;
            this.nom = nom;
            this.argent = argent;
            this.token = token;

        }

        #endregion
        #region Getters/Setters
        public int Id { get => id; set => id = value; }
        public string Nom { get => nom; set => nom = value; }
        public int Argent { get => argent; set => argent = value; }
        public string Token { get => token; set => token = value; }
        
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
        public static Profil? Actuel { get; private set; }

        public static void Definir(Profil profil)
        {
            Actuel = profil;
        }

        public static void Vider()
        {
            Actuel = null;
        }

        }
        #endregion
}
