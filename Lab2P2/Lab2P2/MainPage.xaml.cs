using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Lab2P2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            Label label1 = new Label
            {
                Text = "ITS440 Lab 2 P.2",
                HorizontalOptions = LayoutOptions.Start
            };
            Label label2 = new Label
            {
                Text = "User Contact Information",
                FontSize = 40,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            Image image = new Image
            {
                Source = "Banner.jpg",
                Aspect = Aspect.AspectFit,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Start
            };
            Grid grid1 = new Grid
            {
                VerticalOptions = LayoutOptions.FillAndExpand,
                RowDefinitions =
                {
                    new RowDefinition {Height = GridLength.Auto},
                    new RowDefinition {Height = GridLength.Auto},
                    new RowDefinition {Height= GridLength.Auto},
                    new RowDefinition {Height= GridLength.Auto}
                },
                ColumnDefinitions =
                {
                    new ColumnDefinition {Width = GridLength.Auto},
                    new ColumnDefinition {Width = GridLength.Auto},
                    new ColumnDefinition {Width = GridLength.Auto}
                }
            };
            Entry entry = new Entry
            {
                Placeholder = "First Name",
                VerticalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Text
            };
            Entry entry1 = new Entry
            {
                Placeholder = "Last Name",
                VerticalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Text
            };
            Entry entry2 = new Entry
            {
                Placeholder = "Phone Number",
                VerticalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Text
            };
            Entry entry3 = new Entry
            {
                Placeholder = "Email",
                VerticalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Text
            };
            Entry entry4 = new Entry
            {
                Placeholder = "Address",
                VerticalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Text
            };
            Button button1 = new Button
            {
                Text = "Save",
                FontSize = Device.GetNamedSize(NamedSize.Large, typeof(Button)),
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Fill
            };
            button1.Clicked += (sender, args) =>
            {
                button1.Text = "Data has been saved";
                entry.Text = "";
                entry1.Text = "";
                entry2.Text = "";
                entry3.Text = "";
                entry4.Text = "";
            };
            grid1.Children.Add(
                new Label
                {
                    Text = "Enter your first name, last name, " +
                        "phone number, email, and address.",
                    FontSize = 20,
                    FontAttributes = FontAttributes.Italic,
                }, 0, 0);
            grid1.Children.Add(entry, 0, 1);
            grid1.Children.Add(entry1, 0, 2);

            Grid grid2 = new Grid
            {
                RowSpacing = 50,
                VerticalOptions = LayoutOptions.End
            };
            grid2.Children.Add(entry2, 0, 0);
            grid2.Children.Add(entry3, 1, 0);
            grid2.Children.Add(entry4, 2, 0);

            

            StackLayout stackLayoutHorizontal = new StackLayout
            {
                Padding = new Thickness(20, 0, 20, 0),
                VerticalOptions = LayoutOptions.StartAndExpand,
                Children =
                {
                    image,
                    label1,
                    label2,
                    grid1,
                    grid2,
                    button1
                }
            };
            ScrollView scrollView = new ScrollView
            {
                VerticalOptions = LayoutOptions.FillAndExpand,
                Content = stackLayoutHorizontal
            };
            this.BackgroundColor = Color.GreenYellow;
            this.Padding = new Thickness(10, Device.OnPlatform(20, 0, 0), 10, 5);
            this.Content = scrollView;
        }
    }
}
