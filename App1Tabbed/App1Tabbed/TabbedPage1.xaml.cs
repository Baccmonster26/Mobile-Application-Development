using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace App1Tabbed
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TabbedPage1 : TabbedPage
    {
        public TabbedPage1()
        {
            InitializeComponent();
            this.Title = "This is a Tabbed Page";
            
            this.Children.RemoveAt(0);
            this.Children.RemoveAt(0);
            this.Children.RemoveAt(0);
            this.Children.Add(new FirstPage() { Title = "P1" });
            this.Children.Add(new SecondPage() { Title = "P2" });
            this.Children.Add(new ThirdPage() { Title = "P3" });
            this.CurrentPage = this.Children[1];
        }
    }
}