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
    public partial class GIGABYTE : ContentPage
    {
        MySqlConnection conn;
        public GIGABYTE()
        {
            InitializeComponent();
            var listView = new ListView();
            string ITable = "GIGABYTE";
            string[] pictures = { "GIGABYTE1080.jpg", "GIGABYTE3060.jpg", "GIGABYTE3070.jpg", "GIGABYTE3080.jpg" };
            string buttonadd = "Add";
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
                        ID = (int)rows["GIGABYTEID"],
                        Source = pictures[i],
                        Title = (string)rows["Card"],
                        Quantity = (int)rows["Quantity"],
                        Price = (int)rows["Price"],
                        ButtonAdd = buttonadd,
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
            listView.ItemTemplate = new DataTemplate(typeof(HeaderCell));
            listView.ItemTapped += async (sender, e) =>
            {
                ListItem item = (ListItem)e.Item;
                await DisplayAlert("Tapped", item.Title.ToString() + " was selected." + "\n" + item.Quantity.ToString() + " is left in stock.", "OK");
                Application.Current.Properties["Title"] = item.Title.ToString();
                Application.Current.Properties["ID"] = item.ID.ToString();
                Application.Current.Properties["Quantity"] = item.Quantity.ToString();
                Application.Current.Properties["Price"] = item.Price.ToString();
                Application.Current.Properties["TableID"] = "GIGABYTEID";
                Application.Current.Properties["table"] = "GIGABYTE";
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
                            ID = (int)rows["GIGABYTEID"],
                            Source = pictures[i],
                            Title = (string)rows["Card"],
                            Quantity = (int)rows["Quantity"],
                            Price = (int)rows["Price"],
                            ButtonAdd = buttonadd,
                            ButtonEdit = buttonedit
                        };
                        items.Add(thing);
                        i++;
                    }
                }
                catch (Exception e)
                {
                    await DisplayAlert("Error", "ERROR: Did not query AWS DB sucessfulyy!" + "\n" + e, "OK");
                }
                finally
                {
                    conn.Close();
                }
            };
            StackLayout stack = new StackLayout
            {
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Orientation = StackOrientation.Vertical,
                Children =
                {
                    listView,
                    refreshButton
                }
            };
            this.Content = stack;
        }
    }
}