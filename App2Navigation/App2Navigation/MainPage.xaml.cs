using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace App2Navigation
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            Label homeLabel = new Label
            {
                Text = "Home Page",
                FontSize = 25
            };

            // Navigate to another page using a button click.
            Button button1 = new Button
            {
                Text = "Go to Page 2"
            };
            button1.Clicked += async (sender, args) =>
            {
                await Navigation.PushAsync(new Page2());
            };

            // Navigate to page using an Action Sheet.
            Button ActionSheetButton = new Button
            {
                Text = "Show Action Sheet"
            };
            ActionSheetButton.Clicked += async (sender, args) =>
            {
                string action = await DisplayActionSheet("Options", "Cancel", null,
                    "Page2", "Page3");
                if(action == "Page2")
                {
                    await Navigation.PushAsync(new Page2());
                }
                else if (action == "Page3")
                {
                    await Navigation.PushAsync(new Page3());
                }

            };

            //Navigate to page using toolbar.
            ToolbarItems.Clear();
            ToolbarItems.Add(new ToolbarItem
            {
                Text = "Page2",
                Order = ToolbarItemOrder.Primary,
                Command = new Command(() => Navigation.PushAsync(new Page2())) 
            });
            ToolbarItems.Add(new ToolbarItem
            {
                Text = "Page3",
                Order = ToolbarItemOrder.Primary,
                Command = new Command(() => Navigation.PushAsync(new Page3()))
            });

            // Navigate to pages using listView and pass data to new page.
            ListView listView = new ListView();
            listView.ItemsSource = new listItem[]
            {
                new listItem{Title = "Page2", Description ="1st Item"},
                new listItem{Title = "Page3", Description = "2nd Item"},
                new listItem{Title = "Page4", Description = "3rd Item"}
            };
            listView.ItemTemplate = new DataTemplate(typeof(TextCell));
            listView.ItemTemplate.SetBinding(TextCell.TextProperty, "Title");
            listView.ItemTapped += async (sender, args) =>
            {
                //listItem item = (listItem)args.Item;
                var item = args.Item as listItem;
                if (item == null) return;
                if (item.Title == "Page2")
                {
                    await Navigation.PushAsync(new Page2());
                }
                else if (item.Title == "Page3")
                {
                    await Navigation.PushAsync(new Page3());
                }
                else if (item.Title == "Page4")
                {
                    await Navigation.PushAsync(new Page4(item));
                }
                listView.SelectedItem = null;
            };

            StackLayout stack = new StackLayout
            {
                Children =
                {
                    homeLabel,
                    button1,
                    ActionSheetButton,
                    listView
                }
            };
            this.Content = stack;
        }
    }
}
