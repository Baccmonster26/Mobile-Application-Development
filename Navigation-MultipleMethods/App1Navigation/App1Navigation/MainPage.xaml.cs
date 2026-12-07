using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace App1Navigation
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            // Button Navigation
            Button page2Button = new Button 
            { Text = "Got to Page 2"
            };
            page2Button.Clicked += async (sender, args) =>
            {
                await Navigation.PushAsync(new Page2());
            };

            // Action Sheet Navigation
            Label showPageSelection = new Label
            {
                FontSize = 25
            };
            Button ActionSheetButton = new Button
            {
                Text = "Show the Action Sheet"
            };
            ActionSheetButton.Clicked += async (sender, args) =>
            {
                string action = await DisplayActionSheet("Options",
                    "Cancel", null, "Page2", "Page3", "Page4");
                showPageSelection.Text = action;
                if (action == "Page2")
                {
                    await Navigation.PushAsync(new Page2());
                }
                else if (action == "Page3")
                {
                    await Navigation.PushAsync(new Page3());
                }
            };

            // Toolbar Navigation
            ToolbarItems.Clear();
            ToolbarItems.Add(new ToolbarItem
            {
                Text = "Page2",
                Order = ToolbarItemOrder.Primary,
                Priority = 2,
                Command = new Command(() => Navigation.PushAsync(new Page2()))
            });
            ToolbarItems.Add(new ToolbarItem
            {
                Text = "Page3",
                Order = ToolbarItemOrder.Primary,
                Priority = 1,
                Command = new Command(() => Navigation.PushAsync(new Page3()))
            });

            // ListView Navigation
            var listView = new ListView();
            listView.ItemsSource = new ListItem []
            {
                new ListItem {Title = "Page2", Description = "Second Page" },
                new ListItem {Title = "Page3", Description = "Third Page"},
                new ListItem {Title = "Page4", Description = "Fourth Page"}
            };
            listView.ItemTemplate = new DataTemplate(typeof(TextCell));
            listView.ItemTemplate.SetBinding(TextCell.TextProperty, "Title");
            listView.ItemTapped += async (sender, args) =>
            {
                var item = args.Item as ListItem;
                if (item == null) return;

                //var item2 = (ListItem)args.Item;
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

            };
            StackLayout stack = new StackLayout
            {
                Children =
                {
                    page2Button,
                    showPageSelection,
                    ActionSheetButton,
                    listView

                }
            };
            this.Content = stack;
        }
    }
}
