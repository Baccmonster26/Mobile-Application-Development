using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using MySqlConnector;
namespace FinalProject
{
    public partial class MainPage : ContentPage
    {
        MySqlConnection conn;
        public MainPage()
        {
            InitializeComponent();
            conn = DBUtils.CreateConnection();
            NavigationPage.SetHasNavigationBar(this, false);
            try
            {
                conn.Open();
                DBUtils.DelAllProductData(conn, "Cart");
            }
            catch (Exception e)
            {
                DisplayAlert("ALERT", "Unable to delete cart database!" + "\n" + e, "OK");
            }
            finally
            {
                conn.Close();
            }
        }
        async void OnLoginClicked(object sender, EventArgs args)
        {
            conn = DBUtils.CreateConnection();
            int i = 0;
            try
            {
                conn.Open();
                MySqlDataReader rows = DBUtils.GetAllProducts(conn, "Accounts");
                while (rows.Read())
                {
                    if (Username.Text == (string)rows["Username"] && Password.Text == (string)rows["Password"])
                    {
                        await DisplayAlert("ALERT", "Sucessfully logged in", "OK");

                        Application.Current.Properties["LoggedIn"] = Username.Text;
                        var loginName = Application.Current.Properties["LoggedIn"] as string;
                        i++;
                        await Navigation.PushAsync(new CardStore());
                    }
                }
            }
            catch (Exception e)
            {
                await DisplayAlert("ALERT", "Unable to query account database!" + "\n" + e, "OK");
            }
            finally
            {
                conn.Close();
            }
            if (i == 0)
            {
                await DisplayAlert("ALERT", "Incorrect Password or Account Doesn't Exist", "OK");
            }
        }
        async void OnGuestClicked(object sender, EventArgs args)
        {
            Application.Current.Properties["LoggedIn"] = Username.Text;
            await Navigation.PushAsync(new CardStore());
        }
        async void OnCreateClicked(object sender, EventArgs args)
        {
            await Navigation.PushAsync(new CreateAccount());
        }
    }
}
