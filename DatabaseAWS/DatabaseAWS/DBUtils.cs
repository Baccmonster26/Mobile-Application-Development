using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;
namespace DatabaseAWS
{
    public static class DBUtils
    {
        public static MySqlConnection CreateConnection()
        {
            String connStr = "server=database-1.c7ywiempubqr.us-east-1.rds.amazonaws.com;" +
                "port=3306;" +
                "database=aws;" +
                "UserID=admin;" +
                "password=Passw0rd;";
            MySqlConnection conn = new MySqlConnection(connStr);
            return conn;
        }

        public static MySqlDataReader GetAllProducts(MySqlConnection conn)
        {
            MySqlCommand cmd = new MySqlCommand();
            cmd.CommandText = "SELECT * FROM Product";
            cmd.Connection = conn;
            MySqlDataReader rows = cmd.ExecuteReader();
            return rows;
        }

        public static int InsertProductData(MySqlConnection conn,
            string prod, string desc, string price)
        {
            MySqlCommand cmd = new MySqlCommand();
            cmd.CommandText = "INSERT INTO Product " +
                "(Name, Description, Price) " +
                "VALUES(@ProdName, @Desc, @Price)";
            cmd.Parameters.AddWithValue("@ProdName", prod);
            cmd.Parameters.AddWithValue("@Desc", desc);
            cmd.Parameters.AddWithValue("@Price", price);
            cmd.Connection = conn;
            int rowCnt = cmd.ExecuteNonQuery();
            if (rowCnt > 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }

        public static int DeleteProductData(MySqlConnection conn,
            string prod)
        {
            MySqlCommand cmd = new MySqlCommand();
            cmd.CommandText = "DELETE FROM Product "
                + "WHERE Name = @ProdName";
            cmd.Parameters.AddWithValue("@ProdName", prod);
            cmd.Connection = conn;
            int rowCnt = cmd.ExecuteNonQuery();
            if (rowCnt > 0)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }
}
