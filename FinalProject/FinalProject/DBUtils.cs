using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;
namespace FinalProject
{
    public static class DBUtils
    {
        public static MySqlConnection CreateConnection()
        {
            String connStr = "server=database-1.c7ywiempubqr.us-east-1.rds.amazonaws.com;" +
                "port=3306;" +
                "database=sys;" +
                "UserID=admin;" +
                "password=Passw0rd;";
            MySqlConnection conn = new MySqlConnection(connStr);
            return conn;
        }

        public static MySqlDataReader GetAllProducts(MySqlConnection conn, string table)
        {
            MySqlCommand cmd = new MySqlCommand();
            cmd.CommandText = "SELECT * FROM " + table;
            cmd.Connection = conn;
            MySqlDataReader rows = cmd.ExecuteReader();
            return rows;
        }

        public static int InsertAccountData(MySqlConnection conn,
            string Username, string Password, string table)
        {
            MySqlCommand cmd = new MySqlCommand();
            cmd.CommandText = "INSERT INTO " + table +
                " (Username, Password) " +
                "VALUES(@Username, @Password)";
            cmd.Parameters.AddWithValue("@Username", Username);
            cmd.Parameters.AddWithValue("@Password", Password);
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

        public static int InsertCardToCart(MySqlConnection conn,
            string card, int quantity, int price, string table, string brand)
        {
            MySqlCommand cmd = new MySqlCommand();
            cmd.CommandText = "INSERT INTO " + table +
                " (Card, Quantity, Price, Brand) " +
                "VALUES(@CardName, @CardQuantity, @CardPrice, @CardBrand)";
            cmd.Parameters.AddWithValue("@CardName", card);
            cmd.Parameters.AddWithValue("@CardQuantity", quantity);
            cmd.Parameters.AddWithValue("@CardPrice", price);
            cmd.Parameters.AddWithValue("@CardBrand", brand);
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

        public static int EditProductData(MySqlConnection conn,
             string table, string answer, string input, string idName, int id)
        {
            MySqlCommand cmd = new MySqlCommand();
            cmd.CommandText = "UPDATE " + table +
                " SET " + answer + " = '" + input + "' WHERE " + idName + " = " + "'" + id + "'";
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

        public static int EditBoughtProductData(MySqlConnection conn,
             string table, string card, int quantity)
        {
            MySqlCommand cmd = new MySqlCommand();
            cmd.CommandText = "UPDATE " + table +
                " SET Quantity = Quantity - '" + quantity + "' WHERE Card = " + "'" + card + "'";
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

        public static int EditProductDataInt(MySqlConnection conn,
             string table, string answer, int input, string idName, int id)
        {
            MySqlCommand cmd = new MySqlCommand();
            cmd.CommandText = "UPDATE " + table +
                " SET " + answer + " = '" + input + "' WHERE " + idName + " = " + "'" + id + "'";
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

        public static int DelProductData(MySqlConnection conn,
             string table, string idName, int id)
        {
            MySqlCommand cmd = new MySqlCommand();
            cmd.CommandText = "DELETE FROM " + table + " WHERE " + idName + " = '" + id + "'";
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
        public static int DelAllProductData(MySqlConnection conn,
             string table)
        {
            MySqlCommand cmd = new MySqlCommand();
            cmd.CommandText = "DELETE FROM " + table;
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
