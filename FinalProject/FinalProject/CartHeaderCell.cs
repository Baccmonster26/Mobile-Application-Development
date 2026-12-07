using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;
using Xamarin.Forms;

namespace FinalProject
{
    class CartHeaderCell : ViewCell
    {
        MySqlConnection conn;
        public CartHeaderCell()
        {
            conn = DBUtils.CreateConnection();
            this.Height = 30;
            Label title = new Label
            {
                FontSize = 18,
                TextColor = Color.Black,
                VerticalOptions = LayoutOptions.Center
            };
            title.SetBinding(Label.TextProperty, "Title");

            Label quantity = new Label
            {
                FontSize = 18,
                TextColor = Color.Black,
                VerticalOptions = LayoutOptions.Center,
            };
            quantity.SetBinding(Label.TextProperty, "Quantity");
            Label brand = new Label
            {
                FontSize = 18,
                TextColor = Color.Black,
                VerticalOptions = LayoutOptions.Center,
            };
            brand.SetBinding(Label.TextProperty, "Brand");
            Label Price = new Label
            {
                FontSize = 18,
                TextColor = Color.Black,
                VerticalOptions = LayoutOptions.Center,
            };
            Price.SetBinding(Label.TextProperty, "Price");
            Image image = new Image
            {
                HorizontalOptions = LayoutOptions.Start,
                WidthRequest = 100,
                Aspect = Aspect.AspectFit

            };
            image.SetBinding(Image.SourceProperty, "Source");
            Button buttondel = new Button()
            {
                HorizontalOptions = LayoutOptions.End,
                Text = "Delete",
                WidthRequest = 80

            };
            buttondel.Clicked += async (sender, args) =>
            {
                try
                {
                    if (Application.Current.Properties["Title"] == null || Application.Current.Properties["Quantity"] == null)
                    {
                        await App.Current.MainPage.DisplayAlert("Alert", "Please Tap an Item first before adding!", "Ok");
                    }
                    else
                    {
                        var Tappedid2 = Application.Current.Properties["ID"] as string;
                        var Tappedtitle = Application.Current.Properties["Title"] as string;
                        var Tappedquantity2 = Application.Current.Properties["Quantity"] as string;
                        var Tappedprice2 = Application.Current.Properties["Price"] as string;
                        var Tappedtable = Application.Current.Properties["table"] as string;
                        int Tappedid = int.Parse(Tappedid2);
                        int Tappedquantity = int.Parse(Tappedquantity2);
                        int Tappedprice = int.Parse(Tappedprice2);
                        conn.Open();
                        DBUtils.DelProductData(conn, Tappedtable, "CartID", Tappedid);
                    }
                }
                catch (Exception e)
                {
                    await App.Current.MainPage.DisplayAlert("Alert", "Please Tap an Item first before adding!" + "\n" + e, "Ok");
                }
                finally
                {
                    conn.Close();
                }
            };
            StackLayout viewLayoutImage = new StackLayout()
            {
                HorizontalOptions = LayoutOptions.Start,
                Orientation = StackOrientation.Vertical,
                Padding = 3,
                Children = { image }
            };

            StackLayout viewLayoutItem = new StackLayout()
            {
                HorizontalOptions = LayoutOptions.StartAndExpand,
                Orientation = StackOrientation.Vertical,
                Padding = 15,
                Children = { title, quantity }
            };

            StackLayout viewLayout = new StackLayout()
            {
                Orientation = StackOrientation.Horizontal,
                BackgroundColor = Color.White,
                Children = { brand, viewLayoutItem, Price, buttondel },
            };

            View = viewLayout;
        }
    }
}
