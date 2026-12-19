using Xunit;
using GestionBibliotheque.Models;
using GestionBibliotheque.Controllers;

namespace GestionBibliotheque.Tests
{
    public class BibliothequeTests
    {
        [Fact]
        public void Catalogue_InitialisationEtRecherche()
        {
            var controller = new BibliothequeController();

            Assert.Equal(4, controller.ObtenirTous().Count);
            Assert.Single(controller.Rechercher("python"));
            Assert.Equal(2, controller.Rechercher(
                categorie: Categorie.Informatique).Count);
        }

        [Fact]
        public void Catalogue_AjouterModifierSupprimer()
        {
            var controller = new BibliothequeController();

            var livre = new LivrePapier(
                "Java", "Ahmed", 2024,
                Categorie.Informatique, 200, EtatLivre.Neuf);

            // Ajouter
            Assert.Empty(controller.Ajouter(livre));
            Assert.Equal(5, controller.ObtenirTous().Count);

            // Refuser un doublon
            Assert.NotEmpty(controller.Ajouter(livre));

            // Modifier
            var modification = new LivrePapier(
                livre.Id, "Java avancé", "Ahmed", 2024,
                Categorie.Informatique, 300, EtatLivre.Neuf);

            Assert.Empty(controller.Modifier(modification));

            Assert.Equal("Java avancé",
                controller.ChercherParId(livre.Id)?.Titre);

            // Supprimer
            Assert.True(controller.Supprimer(livre.Id));
            Assert.Null(controller.ChercherParId(livre.Id));
            Assert.Equal(4, controller.ObtenirTous().Count);
        }

        [Fact]
        public void Catalogue_RefuserLivresInvalides()
        {
            var controller = new BibliothequeController();

            var papier = new LivrePapier(
                "Python", "Ahmed", 2024,
                Categorie.Informatique, -50, EtatLivre.Neuf);

            var numerique = new LivreNumerique(
                "C#", "Karim", 2024,
                Categorie.Informatique, "DOCX", 12.5m);

            Assert.NotEmpty(controller.Ajouter(papier));
            Assert.NotEmpty(controller.Ajouter(numerique));

            Assert.Equal(4, controller.ObtenirTous().Count);
        }
    }
}