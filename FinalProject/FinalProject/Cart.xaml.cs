using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using MySqlConnector;
using System.Collections.ObjectModel;

namespace FinalProject
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Cart : ContentPage
    {
        MySqlConnection conn;
        public Cart()
        {
            InitializeComponent();
            this.Title = "Cart";
            Application.Current.Properties["table"] = "Cart";
            var listView = new ListView();
            string ITable = "Cart";
            string buttondel = "Delete";
            string buttonedit = "Edit";
            var items = new ObservableCollection<ListItem> { };
            listView.ItemsSource = items;
            conn = DBUtils.CreateConnection();
            try
            {
                conn.Open();
                MySqlDataReader rows = DBUtils.GetAllProducts(conn, ITable);
                int i = 0;
                while (rows.Read())
                {
                    var thing = new ListItem()
                    {
                        Brand = (string)rows["Brand"],
                        ID = (int)rows["CartID"],
                        Title = (string)rows["Card"],
                        Quantity = (int)rows["Quantity"],
                        Price = (int)rows["Price"],
                        ButtonDelete = buttondel,
                        ButtonEdit = buttonedit
                    };
                    items.Add(thing);
                    i++;
                }
            }
            catch (Exception e)
            {
                DisplayAlert("Error", "ERROR: Did not query AWS DB sucessfulyy!" + "\n" + e, "OK");
            }
            finally
            {
                conn.Close();
            }
            listView.RowHeight = 85;
            listView.BackgroundColor = Color.White;
            listView.ItemTemplate = new DataTemplate(typeof(CartHeaderCell));
            listView.ItemTapped += async (sender, e) =>
            {
                ListItem item = (ListItem)e.Item;
                await DisplayAlert("Tapped", item.Title.ToString() + " was selected." + "\n" + item.Quantity.ToString() + " is left in stock.", "OK");
                Application.Current.Properties["Title"] = item.Title.ToString();
                Application.Current.Properties["ID"] = item.ID.ToString();
                Application.Current.Properties["Quantity"] = item.Quantity.ToString();
                Application.Current.Properties["Price"] = item.Price.ToString();
                Application.Current.Properties["TableID"] = "CartID";
                Application.Current.Properties["table"] = "Cart";
                ((ListView)sender).SelectedItem = null;
            };
            Button refreshButton = new Button()
            {
                HorizontalOptions = LayoutOptions.StartAndExpand,
                VerticalOptions = LayoutOptions.End,
                HeightRequest = 100,
                WidthRequest = 100,
                Text = "Refresh"

            };
            refreshButton.Clicked += async (sender, args) =>
            {
                try
                {
                    conn.Open();
                    items.Clear();
                    MySqlDataReader rows = DBUtils.GetAllProducts(conn, ITable);
                    int i = 0;
                    while (rows.Read())
                    {
                        var thing = new ListItem()
                        {
                            Brand = (string)rows["Brand"],
                            ID = (int)rows["CartID"],
                            Title = (string)rows["Card"],
                            Quantity = (int)rows["Quantity"],
                            Price = (int)rows["Price"],
                            ButtonDelete = buttondel,
                            ButtonEdit = buttonedit
                        };
                        items.Add(thing);
                        i++;
                    }
                }
                catch (Exception e)
                {
                    await DisplayAlert("Error", "ERROR: Did not query AWS DB sucessfully!" + "\n" + e, "OK");
                }
                finally
                {
                    conn.Close();
                }
            };
            Button buttonbuy = new Button()
            {
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.End,
                HeightRequest = 100,
                WidthRequest = 100,
                Text = "Buy"

            };
            buttonbuy.Clicked += async (sender, args) =>
            {
                try
                {
                    conn.Open();

                    MySqlDataReader rows = DBUtils.GetAllProducts(conn, "Cart");
                    int i = 0;
                    var itemsBought = new List<string>();
                    var brandsBought = new List<string>();
                    var cardsBought = new List<string>();
                    var quantityBought = new List<int>();
                    int totalPrice = 0;
                    string BoughtThings = "";
                    while (rows.Read())
                    {
                        itemsBought.Add((string)rows["Brand"] + " | " + (string)rows["Card"] + " | " +
                            (int)rows["Quantity"] + " | " + "$" + (int)rows["Price"] + "\n");
                        totalPrice = totalPrice + (int)rows["Price"];
                        brandsBought.Add((string)rows["Brand"]);
                        cardsBought.Add((string)rows["Card"]);
                        quantityBought.Add((int)rows["Quantity"]);
                    }
                    conn.Close();
                    conn.Open();
                    DBUtils.DelAllProductData(conn, "Cart");
                    conn.Close();
                    conn.Open();
                    int j = 0;
                    foreach (var item in brandsBought)
                    {
                        DBUtils.EditBoughtProductData(conn, item.ToString(), cardsBought[j].ToString(), quantityBought[j]);
                        j++;
                    }
                    foreach (var item in itemsBought)
                    {
                        BoughtThings += item.ToString();
                    }
                    await App.Current.MainPage.DisplayAlert("Alert", "You've bought: \n" + BoughtThings + "Totaling: $" + totalPrice, "Ok");
                }
                catch (Exception e)
                {
                    await App.Current.MainPage.DisplayAlert("Alert", "Error deleting items from cart" + "\n" + e, "Ok");
                }
                finally
                {
                    conn.Close();
                }
            };
            StackLayout viewLayoutButton = new StackLayout()
            {
                HorizontalOptions = LayoutOptions.StartAndExpand,
                Orientation = StackOrientation.Horizontal,
                Padding = 15,
                Children = { refreshButton, buttonbuy }
            };
            StackLayout stack = new StackLayout
            {
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Orientation = StackOrientation.Vertical,
                Children =
                {
                    listView,
                    viewLayoutButton
                }
            };
            this.Content = stack;
        }
    }
}