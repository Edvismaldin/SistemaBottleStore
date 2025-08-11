using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MySql.Data.MySqlClient;

namespace BottleStoreCaixa.Conexao
{
    public static class MySqlConnectionFactory
    {
        private static string connectionString = "Server=localhost;Database=bottledb;Uid=root;Pwd=edvis0203;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

    }
}
