using GestionBibliotheque.data;
using GestionBibliotheque.Views;
using Microsoft.Data.SqlClient;

namespace GestionBibliotheque
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // connexion to data base 
            try
            {
                using SqlConnection connexion = ConnexionBD.CreerConnexion();

                connexion.Open();

                using SqlCommand commande = new SqlCommand(
                    "SELECT COUNT(*) FROM Livres", connexion);

                int nombre = Convert.ToInt32(commande.ExecuteScalar());

                MessageBox.Show($"Connexion réussie ! Nombre de livres : {nombre}");
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Erreur de connexion");
            }
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmBibliotheque());
            
        }
    }
}