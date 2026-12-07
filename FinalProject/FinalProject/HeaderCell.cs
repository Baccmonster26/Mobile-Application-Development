using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
using MySqlConnector;
namespace FinalProject
{
    class HeaderCell : ViewCell
    {
        MySqlConnection conn;
        public HeaderCell()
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
                HeightRequest = 80,
                Aspect = Aspect.AspectFit

            };
            image.SetBinding(Image.SourceProperty, "Source");
            Button button = new Button()
            {
                HorizontalOptions = LayoutOptions.End,
                Text = "Add",
                WidthRequest = 60

            };
            button.Clicked += async (sender, args) =>
            {
                try
                {
                    if (Application.Current.Properties["Title"] == null || Application.Current.Properties["Quantity"] == null)
                    {
                        await App.Current.MainPage.DisplayAlert("Alert", "Please Tap an Item first before adding!", "Ok");
                    }
                    else
                    {
                        var Tappedtitle = Application.Current.Properties["Title"] as string;
                        var Tappedquantity2 = Application.Current.Properties["Quantity"] as string;
                        var Tappedprice2 = Application.Current.Properties["Price"] as string;
                        var Tappedtable = Application.Current.Properties["table"] as string;
                        int Tappedquantity = int.Parse(Tappedquantity2);
                        int Tappedprice = int.Parse(Tappedprice2);

                        conn.Open();
                        string answer2 = await App.Current.MainPage.DisplayPromptAsync("Quantity", "How many do you want?", "Ok");
                        int answer = int.Parse(answer2);
                        int Addquantity = answer;
                        int Addprice = Tappedprice;
                        int Addedprice = Addprice * Addquantity;
                        if (answer > Tappedquantity)
                        {
                            await App.Current.MainPage.DisplayAlert("ALERT!", "You have select more than we have. We only have " + Tappedquantity
                                + "Cards left. Please only enter in how many we have left or less.", "Ok");
                        }
                        else
                        {
                            DBUtils.InsertCardToCart(conn, Tappedtitle, answer, Addedprice, "Cart", Tappedtable);
                        }
                    }
                }
                catch (Exception e)
                {
                    await App.Current.MainPage.DisplayAlert("Alert", "Please Tap an Item first before adding!" + "\n", "Ok");
                }
                finally
                {
                    conn.Close();
                }
            };
            Button buttonEdit = new Button()
            {
                HorizontalOptions = LayoutOptions.End,
                Text = "Edit",
                WidthRequest = 60

            };
            buttonEdit.Clicked += async (sender, args) =>
            {
                try
                {
                    if (Application.Current.Properties["Title"] as string == null || Application.Current.Properties["Quantity"] as string == null)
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
                        var Tappedtableid = Application.Current.Properties["TableID"] as string;
                        int Tappedid = int.Parse(Tappedid2);
                        int Tappedquantity = int.Parse(Tappedquantity2);
                        int Tappedprice = int.Parse(Tappedprice2);
                        conn.Open();
                        string result = await App.Current.MainPage.DisplayPromptAsync("What do you want to edit? Card | Quantity | Price", "Choose");
                        if (result == "Card")
                        {
                            string input = await App.Current.MainPage.DisplayPromptAsync("What do you want the Name to be?", "Change Name");
                            DBUtils.EditProductData(conn, Tappedtable, result, input, Tappedtableid, Tappedid);
                        }
                        else if (result == "Quantity")
                        {
                            string input = await App.Current.MainPage.DisplayPromptAsync("What do you want the Quantity to be?", "Change Quantity");
                            int intInput = int.Parse(input);
                            DBUtils.EditProductDataInt(conn, Tappedtable, result, intInput, Tappedtableid, Tappedid);
                        }
                        else if (result == "Price")
                        {
                            string input = await App.Current.MainPage.DisplayPromptAsync("What do you want the Price to be?", "Change Price");
                            DBUtils.EditProductData(conn, Tappedtable, result, input, Tappedtableid, Tappedid);
                        }
                        else
                        {
                            await App.Current.MainPage.DisplayAlert("Error", "Please enter name, quantity, or price.", "Ok");
                        }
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
            StackLayout viewButton = new StackLayout()
            {
                HorizontalOptions = LayoutOptions.End,
                Orientation = StackOrientation.Horizontal,
                Children = { button }
            };
            StackLayout viewEditButton = new StackLayout()
            {
                HorizontalOptions = LayoutOptions.End,
                Orientation = StackOrientation.Horizontal,
                Children = { buttonEdit }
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
                Children = { viewLayoutImage, viewLayoutItem, Price, viewButton},
            };

            var loginName = Application.Current.Properties["LoggedIn"] as string;
            if (loginName == "Admin")
            {
                viewLayout.Children.Add(viewEditButton);
            }

            View = viewLayout;
        }
    }
}
