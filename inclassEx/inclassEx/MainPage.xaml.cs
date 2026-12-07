using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace inclassEx
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            ListViewGroupingTemplate();
        }

        public void ListViewGroupingTemplate()
        {
            ListView listView = new ListView()
            {
                IsGroupingEnabled = true,
                GroupDisplayBinding = new Binding("Key"),
                GroupHeaderTemplate = new DataTemplate(typeof(HeaderCell)),
                HasUnevenRows = true,
                ItemTemplate = new DataTemplate(typeof(TextCell))
                {
                    Bindings =
                    {
                        {TextCell.TextProperty, new Binding("Title")},
                        {TextCell.DetailProperty, new Binding("Description")}
                    }
                }
            };
            listView.ItemTapped += (sender, args) =>
            {
                ListItem item = (ListItem)args.Item;
                DisplayAlert("Data in Row", item.Title + "\n" + item.Description, "Ok");
            };
            List<Group> itemsGrouped = new List<Group>
            {
                new Group("Important", new List<ListItem>
                {
                    new ListItem{Title="First", Description="1st Item"},
                    new ListItem{Title="Second", Description="2nd Item"}
                }),
                new Group("Less Important", new List<ListItem>
                {
                    new ListItem{Title="Third", Description="3rd Item"}
                })
            };

            listView.ItemsSource = itemsGrouped;
            StackLayout stack = new StackLayout
            {
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Orientation=StackOrientation.Horizontal,
                Children =
                {
                    listView
                }
            };
            this.Content = stack;
            this.Padding = new Thickness(15, 15, 15, 15);
        }
    }
}
