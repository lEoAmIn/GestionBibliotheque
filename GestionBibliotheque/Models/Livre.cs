using System;
using System.Collections.Generic;
using System.Text;


namespace GestionBibliotheque.Models
{
    public abstract class Livre
    {
        private static int compteur=0;
        public int Id { get; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public int Annee { get; set; }
        public Categorie Categorie { get; set; }
        public abstract TypeLivre Type { get; }

        protected Livre (string titre , string auteur, int annee ,Categorie categorie)
        {
            Id = ++compteur;
            Titre = titre;
            Auteur = auteur;
            Annee = annee;
            Categorie = categorie;
        }
        protected Livre(int id, string titre,
                string auteur, int annee,
                Categorie categorie)
        {
            // Initialiser Id avec l'identifiant reçu
            Id = id;
            // Initialiser Titre
            Titre= titre;
            // Initialiser Auteur
            Auteur= auteur;
            // Initialiser Annee
             Annee = annee;
            // Initialiser Categorie
            Categorie= categorie;
        }
        public virtual string Verifier()
        {
            if (Id <= 0)
                return "Identifiant invalide.";

            if (string.IsNullOrWhiteSpace(Titre))
                return "Le titre est obligatoire.";

            if (string.IsNullOrWhiteSpace(Auteur))
                return "L'auteur est obligatoire.";

            if (Annee < 1450 || Annee > DateTime.Now.Year)
                return "Année de publication invalide.";

            return "";
        }
        public abstract string ObtenirInformations();
    }
}
