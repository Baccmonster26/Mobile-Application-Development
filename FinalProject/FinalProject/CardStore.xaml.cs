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
    public partial class CardStore : TabbedPage
    {
        MySqlConnection conn;
        public CardStore()
        {
            InitializeComponent();
            ToolbarItems.Clear();
            ToolbarItems.Add(new ToolbarItem
            {
                Text = "Cart",
                Order = ToolbarItemOrder.Secondary,
                Command = new Command(() => Navigation.PushAsync(new Cart()))
            });
            ToolbarItem Logout = new ToolbarItem
            {
                Text = "Logout",
                Order = ToolbarItemOrder.Secondary,
            };
            Logout.Clicked += OnLogoutClicked;
            this.ToolbarItems.Add(Logout);
            this.Title = "Graphics Card Store";

            this.Children.RemoveAt(0);
            this.Children.RemoveAt(0);
            this.Children.RemoveAt(0);
            this.Children.Add(new EVGA() { Title = "EVGA" });
            this.Children.Add(new MSI() { Title = "MSI" });
            this.Children.Add(new GIGABYTE() { Title = "GIGABYTE" });
            this.Children.Add(new PNY() { Title = "PNY" });
            this.CurrentPage = this.Children[0];
        }

        async void OnLogoutClicked(object sender, EventArgs e)
        {
            conn = DBUtils.CreateConnection();
            try
            {
                conn.Open();
                DBUtils.DelAllProductData(conn, "Cart");
            }
            catch (Exception excep)
            {
                await App.Current.MainPage.DisplayAlert("Error", "ERROR: Did not del from AWS DB sucessfully!" + "\n" + excep, "OK");
            }
            finally
            {
                conn.Close();
            }
            await Navigation.PushAsync(new MainPage());
        }
    }
}