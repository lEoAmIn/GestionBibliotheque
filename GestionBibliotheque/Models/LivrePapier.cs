namespace GestionBibliotheque.Models
{
    public class LivrePapier : Livre
    {
        public int NombrePages { get; set; }

        public EtatLivre Etat { get; set; }

        public override TypeLivre Type
        {
            get { return TypeLivre.Papier; }
        }
        public LivrePapier(string titre, string auteur,
                   int annee, Categorie categorie,
                   int nombrePages, EtatLivre etat)
        : base(titre ,auteur,annee,categorie)
        {
            // Initialiser NombrePages
            NombrePages = nombrePages;
            // Initialiser Etat
            Etat = etat;
        }
        public LivrePapier(int id , string titre, string auteur,
                   int annee, Categorie categorie,
                   int nombrePages, EtatLivre etat) 
        : base(id,titre , auteur, annee, categorie){
            NombrePages = nombrePages;
            Etat = etat;
        }
        public override string Verifier()
        {
            if (NombrePages <= 0)
                return "nombre pages invalide.";
            return base.Verifier();
        }
        public override string ObtenirInformations()
        {
            return $"nombre de pages :{NombrePages}, Etat : {Etat}";
        }
    }

}