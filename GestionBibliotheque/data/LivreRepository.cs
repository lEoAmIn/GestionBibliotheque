using GestionBibliotheque.data;
using GestionBibliotheque.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GestionBibliotheque.Data
{
    public class LivreRepository
    {
        public List<Livre> ObtenirTous()
        {
            List<Livre> livres = new();

            using SqlConnection connexion = ConnexionBD.CreerConnexion();

            connexion.Open();

            string sql = @"SELECT Id, Titre, Auteur, Annee,
                           Categorie, TypeLivre, NombrePages,
                           Etat, Format, TailleMo
                           FROM dbo.Livres
                           ORDER BY Id";

            using SqlCommand commande = new SqlCommand(sql, connexion);

            using SqlDataReader reader = commande.ExecuteReader();

            while (reader.Read())
            {
                livres.Add(LireLivre(reader));
            }

            return livres;
        }

        private Livre LireLivre(SqlDataReader reader)
        {
            int id = reader.GetInt32(0);
            string titre = reader.GetString(1);
            string auteur = reader.GetString(2);
            int annee = reader.GetInt32(3);

            Categorie categorie = (Categorie)reader.GetInt32(4);
            TypeLivre type = (TypeLivre)reader.GetInt32(5);

            if (type == TypeLivre.Papier)
            {
                int pages = reader.GetInt32(6);
                EtatLivre etat = (EtatLivre)reader.GetInt32(7);

                return new LivrePapier(
                    id, titre, auteur, annee, categorie, pages, etat);
            }

            string format = reader.GetString(8);
            decimal taille = reader.GetDecimal(9);

            return new LivreNumerique(
                id, titre, auteur, annee, categorie, format, taille);
        }
        public int Ajouter(Livre livre)
        {
            using SqlConnection connexion = ConnexionBD.CreerConnexion();

            connexion.Open();

            string sql = @"INSERT INTO dbo.Livres
                   (Titre, Auteur, Annee, Categorie, TypeLivre,
                    NombrePages, Etat, Format, TailleMo)

                   OUTPUT INSERTED.Id

                   VALUES
                   (@Titre, @Auteur, @Annee, @Categorie, @TypeLivre,
                    @NombrePages, @Etat, @Format, @TailleMo)";

            using SqlCommand commande = new SqlCommand(sql, connexion);

            AjouterParametres(commande, livre);

            return Convert.ToInt32(commande.ExecuteScalar());
        }
        private void AjouterParametres(SqlCommand commande, Livre livre)
        {
            commande.Parameters.Add("@Titre", SqlDbType.NVarChar, 200)
                .Value = livre.Titre;

            commande.Parameters.Add("@Auteur", SqlDbType.NVarChar, 150)
                .Value = livre.Auteur;

            commande.Parameters.Add("@Annee", SqlDbType.Int)
                .Value = livre.Annee;

            commande.Parameters.Add("@Categorie", SqlDbType.Int)
                .Value = (int)livre.Categorie;

            commande.Parameters.Add("@TypeLivre", SqlDbType.Int)
                .Value = (int)livre.Type;

            LivrePapier? papier = livre as LivrePapier;
            LivreNumerique? numerique = livre as LivreNumerique;

            commande.Parameters.Add("@NombrePages", SqlDbType.Int)
                .Value = papier != null
                ? (object)papier.NombrePages : DBNull.Value;

            commande.Parameters.Add("@Etat", SqlDbType.Int)
                .Value = papier != null
                ? (object)(int)papier.Etat : DBNull.Value;

            commande.Parameters.Add("@Format", SqlDbType.NVarChar, 4)
                .Value = numerique != null
                ? (object)numerique.Format : DBNull.Value;

            SqlParameter taille = commande.Parameters.Add(
                "@TailleMo", SqlDbType.Decimal);

            taille.Precision = 18;
            taille.Scale = 2;

            taille.Value = numerique != null
                ? (object)numerique.TailleMo : DBNull.Value;
        }
        public bool Modifier(Livre livre)
        {
            using SqlConnection connexion = ConnexionBD.CreerConnexion();
            connexion.Open();

            string sql = @"UPDATE dbo.Livres
                   SET Titre = @Titre,
                       Auteur = @Auteur,
                       Annee = @Annee,
                       Categorie = @Categorie,
                       NombrePages = @NombrePages,
                       Etat = @Etat,
                       Format = @Format,
                       TailleMo = @TailleMo
                   WHERE Id = @Id AND TypeLivre = @TypeLivre";

            using SqlCommand commande = new SqlCommand(sql, connexion);

            AjouterParametres(commande, livre);

            commande.Parameters.Add("@Id", SqlDbType.Int).Value = livre.Id;

            return commande.ExecuteNonQuery() > 0;
        }
        public bool Supprimer(int id)
        {
            using SqlConnection connexion = ConnexionBD.CreerConnexion();
            connexion.Open();

            string sql = "DELETE FROM dbo.Livres WHERE Id = @Id";

            using SqlCommand commande = new SqlCommand(sql, connexion);

            commande.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            return commande.ExecuteNonQuery() > 0;
        }
    }
}