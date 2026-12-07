using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using MySqlConnector;
namespace DatabaseAWS
{
    public partial class MainPage : ContentPage
    {
        MySqlConnection conn;
        public MainPage()
        {
            InitializeComponent();
            Label status = new Label();
            Label dataLabel = new Label();
            Entry enterName = new Entry
            {
                Placeholder = "Enter Product Name"
            };
            Entry enterDesc = new Entry 
            { 
                Placeholder = "Enter Description" 
            };
            Entry enterPrice = new Entry
            {
                Placeholder = "Enter Price"
            };
            Entry deleteProd = new Entry
            {
                Placeholder = "Enter in the prod name you want to delete"
            };
            Button insertRec = new Button
            {
                Text = "Insert Data into Product table",
                HorizontalOptions = LayoutOptions.Center
            };
            insertRec.Clicked += (sender, args) =>
            {
                try
                {
                    conn.Open();
                    status.Text = status.Text + "\nOpen conn sucessfully for insert";
                    int insertStatus = DBUtils.InsertProductData(
                        conn, enterName.Text, enterDesc.Text, enterPrice.Text);
                    if (insertStatus > 0)
                    {
                        status.Text = status.Text +
                        "\nInserted Record!";
                    }
                    else
                    {
                        status.Text = status.Text +
                        "\nNo records inserted!";
                    }
                }
                catch (Exception e)
                {
                    status.Text = status.Text = "\nERROR: Failed to either opne conn or insert rec!";
                }
                finally
                {
                    conn.Close();
                }
            };
            Button refreshRecs = new Button
            {
                Text = "Get All Products",
                HorizontalOptions = LayoutOptions.Center
            };
            refreshRecs.Clicked += (sender, args) =>
            {
                try
                {
                    dataLabel.Text = "";
                    conn.Open();
                    status.Text = status.Text + "\nOpened Conn to AWS DB";

                    MySqlDataReader rows = DBUtils.GetAllProducts(conn);
                    status.Text = status.Text + "\nSucessfully retrieved all prducts.";

                    while (rows.Read())
                    {
                        dataLabel.Text = dataLabel.Text + "\n" +
                        rows["idProduct"] + ", " + 
                        rows["Name"] + ", " + 
                        rows["Description"] + ", " +
                        rows["Price"];
                    }
                }
                catch (Exception e)
                {
                    status.Text = status.Text + "\nERROR: Did not query AWS DB sucessfulyy!";
                }
                finally
                {
                    conn.Close();
                }
            };

            Button deleteRec = new Button
            {
                Text = "Delete Product",
                HorizontalOptions = LayoutOptions.Center
            };
            deleteRec.Clicked += (sender, args) =>
            {
                try
                {
                    conn.Open();
                    status.Text = status.Text + "\nOpen conn sucessfully for deletion";
                    int deleteStatus = DBUtils.DeleteProductData(
                        conn, deleteProd.Text);
                    if (deleteStatus > 0)
                    {
                        status.Text = status.Text +
                        "\nDeleted Record!";
                    }
                    else
                    {
                        status.Text = status.Text +
                        "\nNo records Deleted!";
                    }
                }
                catch (Exception e)
                {
                    status.Text = status.Text = "\nERROR: Failed to either opne conn or delete rec!";
                }
                finally
                {
                    conn.Close();
                }
            };
            try
            {
                conn = DBUtils.CreateConnection();
                conn.Open();
                status.Text = "Opened connection to AWS DB";
            }
            catch(Exception e)
            {
                status.Text = "Did NOT open connection to AWS DB";
            }
            finally 
            {
                conn.Close();
            }
            StackLayout stack = new StackLayout
            {
                Children =
                {
                    enterName,
                    enterDesc,
                    enterPrice,
                    deleteProd,
                    status,
                    dataLabel,
                    refreshRecs,
                    insertRec,
                    deleteRec
                }
            };
            this.Content = stack;
        }
    }
}
