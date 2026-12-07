using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace FullBindingExample
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            ItemBinding item = new ItemBinding();
            item.Title = "First";
            this.BindingContext = item;

            Entry titleEntry = new Entry()
            {
                Placeholder = "Enter Title",
                HorizontalOptions = LayoutOptions.FillAndExpand
            };
            titleEntry.SetBinding(Entry.TextProperty, new Binding("Title"));
            Button buttonDisplay = new Button()
            {
                Text = "Display Item Object Value",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.FillAndExpand,
                FontSize = 20
            };
            buttonDisplay.Clicked += async(sender, args) =>
            {
                await DisplayAlert("Item Object", "Title=" + item.Title.ToString(), "OK");
            };
            Button objUpdateButton = new Button()
            {
                Text = "Update Item Title Value",
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.FillAndExpand,
                FontSize = 20
            };
            objUpdateButton.Clicked += async(sender, args) =>
            {
                item.Title = "Updating Title in Item Obj";
            };
            StackLayout stack = new StackLayout()
            {
                Children =
                {
                    titleEntry,
                    buttonDisplay,
                    objUpdateButton
                }
            };
            this.Content = stack;
        }
    }
}
