namespace GestionBibliotheque.Models
{
    public class LivreNumerique : Livre
    {
        public string Format { get; set; }
        public decimal TailleMo { get; set; }

        public override TypeLivre Type
        {
            get { return TypeLivre.Numerique; }
        }

        public LivreNumerique(string titre, string auteur,
            int annee, Categorie categorie,
            string format, decimal tailleMo)
            : base(titre, auteur, annee, categorie)
        {
            Format = format;
            TailleMo = tailleMo;
        }

        public LivreNumerique(int id, string titre, string auteur,
            int annee, Categorie categorie,
            string format, decimal tailleMo)
            : base(id, titre, auteur, annee, categorie)
        {
            Format = format;
            TailleMo = tailleMo;
        }

        public override string Verifier()
        {
            if (TailleMo <= 0)
                return "Taille invalide.";

            if (Format != "PDF" && Format != "EPUB")
                return "Format invalide.";

            return base.Verifier();
        }

        public override string ObtenirInformations()
        {
            return $"Format : {Format}, Taille : {TailleMo} Mo";
        }
    }
}