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
    public partial class Page4 : ContentPage
    {
        public Page4(ListItem item)
        {
            InitializeComponent();
            Label label1 = new Label
            {
                Text = "We are on Page 4"
            };
            Label displayTitle = new Label
            {
                Text = item.Title
            };
            Label displayDescription = new Label
            {
                Text = item.Description
            };
            StackLayout stack = new StackLayout
            {
                Children =
                {
                    label1,
                    displayTitle,
                    displayDescription
                }
            };
            this.Content = stack;
        }
    }
}