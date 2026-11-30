using System;
using System.Collections.Generic;
using System.Text;


namespace Beat_Legend.Modeles;



public class Profil
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public int Argent { get; set; }
    public string Token { get; set; } = "";

    public List<Carte> CollCartes { get; set; } = new();

    public Profil()
    {
    }

    public Profil(int id, string nom, int argent, string token)
    {
        Id = id;
        Nom = nom;
        Argent = argent;
        Token = token;
    }

    public bool PossedeCarte(string idCarte)
    {
        return CollCartes.Any(carte => carte.Id == idCarte);
    }

    public void AjouterCarte(Carte carte)
    {
        if (!PossedeCarte(carte.Id))
            CollCartes.Add(carte);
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

