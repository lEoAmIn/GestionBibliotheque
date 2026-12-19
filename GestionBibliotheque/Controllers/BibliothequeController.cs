using GestionBibliotheque.Models;
using System.Collections.Generic;
using System.Linq;


namespace GestionBibliotheque.Controllers
{
    public class BibliothequeController
    {
        private readonly List<Livre> catalogue;
        public BibliothequeController()
        {
            catalogue = new();
            Initialiser();
        }
        private void Initialiser()
        {
            // Ajouter deux livres papier
            catalogue.Add(new LivrePapier("Programmation C#", "Ahmed", 2024, Categorie.Informatique, 350,
                EtatLivre.Neuf));
            catalogue.Add(new LivrePapier("Algèbre linéaire", "Karim", 2020, Categorie.Mathematiques, 420,
                EtatLivre.BonEtat));
            // Ajouter deux livres numériques
            catalogue.Add(new LivreNumerique("Introduction à Python", "Sara", 2025, Categorie.Informatique,"PDF",12.5m));
            catalogue.Add(new LivreNumerique("Physique générale", "Ali", 2022, Categorie.Physique, "EPUB",8.5m));
        }
        public string Ajouter(Livre livre)
        {
            string result = livre.Verifier();
            if(result != "") return result;
            if (ChercherParId(livre.Id) != null)
                return "livre existant deja";
            catalogue.Add(livre);
            return "";
        }
        public Livre? ChercherParId(int id)
        {
            return catalogue.Find(livre => livre.Id == id);
        }
        public string Modifier(Livre livre)
        {
            // Vérifier les informations du livre
            string result = livre.Verifier();
            if (result != "") return result;
            // Rechercher son indice avec FindIndex()
            int index = catalogue.FindIndex(l => l.Id == livre.Id);
            // Vérifier que le livre existe
            if (index == -1) return " Livre introuvable";
            // Vérifier que son type n'a pas changé
            if (catalogue[index].Type != livre.Type)
                return "Le type du livre ne peut pas être modifié.";
            // Remplacer l'ancien livre
            catalogue[index] = livre;
            // Retourner une chaîne vide
            return "";
        }
        public bool Supprimer(int id)
        {
            // Rechercher l'indice du livre
            int indice = catalogue.FindIndex(l => l.Id == id);
            // Vérifier son existence
            if (indice == -1) return false;
            // Supprimer le livre
            catalogue.RemoveAt(indice);
            // Retourner true
            return true;
        }
        public List<Livre> ObtenirTous()
        {
            return new List<Livre>(catalogue);
        }
        public List<Livre> Rechercher(
            string titre = "",
            Categorie? categorie = null,
            TypeLivre? type = null)
            {
            IEnumerable<Livre> resultat = catalogue;

            // Filtrer par titre s'il n'est pas vide
            if(!string.IsNullOrWhiteSpace(titre))
                resultat = resultat.Where(l => l.Titre.Contains(titre,StringComparison.OrdinalIgnoreCase));
            // Filtrer par catégorie si elle possède une valeur
            if(categorie != null)
                resultat = resultat.Where(l => l.Categorie == categorie );
            // Filtrer par type s'il possède une valeur
            if(type != null)
                resultat = resultat.Where(l => l.Type == type );
            return resultat.ToList();
        }
    }
    }