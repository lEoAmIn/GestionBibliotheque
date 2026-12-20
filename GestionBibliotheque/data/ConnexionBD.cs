using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace GestionBibliotheque.data
{
    internal class ConnexionBD
    {
        private const string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;
              Database=GestionBibliotheque;
              Integrated Security=True;
              TrustServerCertificate=True;";

        public static SqlConnection CreerConnexion()
        {
            return new SqlConnection(connectionString);
        }   
    }
}
