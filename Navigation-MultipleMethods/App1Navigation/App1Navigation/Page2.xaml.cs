using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace App1Navigation
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Page2 : ContentPage
    {
        public Page2()
        {
            InitializeComponent();

            Label page2Label = new Label
            {
                Text = "We are on Page 2",
                FontSize = 25
            };

            StackLayout stack = new StackLayout
            {
                Children =
                {
                    page2Label

                }

            };
            this.Content = stack;
        }
    }
}