using GestionBibliotheque.Models;
using System.Collections.Generic;
using System.Linq;
using GestionBibliotheque.Data;

namespace GestionBibliotheque.Controllers
{
    public class BibliothequeController
    {
        private readonly LivreRepository repository;
        public BibliothequeController()
        {
            repository = new LivreRepository();
        }
        
        public string Ajouter(Livre livre)
        {
            string result = livre.Verifier();
            if(result != "") return result;
            
            repository.Ajouter(livre);
            return "";
        }
        public Livre? ChercherParId(int id)
        {
            return repository.ObtenirTous().Find(livre => livre.Id == id);
        }
        public string Modifier(Livre livre)
        {
            string erreur = livre.Verifier();

            if (erreur != "")
                return erreur;

            Livre? ancien = ChercherParId(livre.Id);

            if (ancien == null)
                return "Livre introuvable.";

            if (ancien.Type != livre.Type)
                return "Le changement du type est interdit.";

            if (!repository.Modifier(livre))
                return "Échec de la modification.";

            return "";
        }
        public bool Supprimer(int id)
        {
            return repository.Supprimer(id);
        }
        public List<Livre> ObtenirTous()
        {
            return repository.ObtenirTous();
        }
        public List<Livre> Rechercher(
            string titre = "",
            Categorie? categorie = null,
            TypeLivre? type = null)
            {
            IEnumerable<Livre> resultat = repository.ObtenirTous();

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