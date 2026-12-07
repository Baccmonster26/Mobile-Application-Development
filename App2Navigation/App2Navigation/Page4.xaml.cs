using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace App2Navigation
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Page4 : ContentPage
    {
        public Page4(listItem item)
        {
            InitializeComponent();

            Label label1 = new Label
            {
                Text = "We are on page4!",
                FontSize = 25
            };
            Label titleLabel = new Label
            {
                Text = item.Title
            };
            Label descLabel = new Label
            {
                Text = item.Description
            };

            StackLayout stack = new StackLayout
            {
                Children =
                {
                    label1,
                    titleLabel,
                    descLabel
                }
            };

            this.Content = stack;
        }
    }
}