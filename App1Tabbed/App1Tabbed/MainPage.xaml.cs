using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace App1Tabbed
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            Button TabButton = new Button()
            {
                Text = "Go to Tabbed Form"
            };
            TabButton.Clicked += async (sender, args) =>
            {
                await Navigation.PushAsync(new TabbedPage1());
            };

            StackLayout stack = new StackLayout
            {
                Children =
                {
                    TabButton
                }
            };
            this.Content = stack;
        }
    }
}
