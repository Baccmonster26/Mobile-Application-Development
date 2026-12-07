using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using MySqlConnector;
namespace FinalProject
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CreateAccount : ContentPage
    {
        MySqlConnection conn;
        public CreateAccount()
        {
            InitializeComponent();
        }

        async void OnCreateClicked(object sender, EventArgs args)
        {
            conn = DBUtils.CreateConnection();
            string table = "Accounts";
            try
            {
                conn.Open();
                DBUtils.InsertAccountData(conn, Username.Text, Password.Text, table);
            }
            catch (Exception e)
            {
                await DisplayAlert("ALERT", "Unable to query account database!" + "\n" + e, "OK");
            }
            finally
            {
                conn.Close();
                await DisplayAlert("ALERT", "Sucessfully Made the Account", "OK");
                await Navigation.PushAsync(new MainPage());
            }

        }
    }
}