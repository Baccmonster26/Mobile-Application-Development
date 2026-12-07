using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Lab2P1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            Label labelLarge = new Label
            {
                Text = "User Contact Information",
                FontSize = 40,
                HorizontalOptions = LayoutOptions.Center
            };
            Label labelSmall = new Label
            {
                Text = "Enter your first name, last name, " +
                        "phone number, email, and address.",
                FontSize = 20,
                HorizontalOptions = LayoutOptions.CenterAndExpand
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
            Button button = new Button
            {
                Text = "Save",
                FontSize = Device.GetNamedSize(NamedSize.Large, typeof(Button)),
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Fill
            };
            button.Clicked += (sender, args) =>
            {
                button.Text = "Data has been saved";
                entry.Text = "";
                entry1.Text = "";
                entry2.Text = "";
                entry3.Text = "";
                entry4.Text = "";
            };
            Image image = new Image
            {
                Source = "Banner.jpg",
                Aspect = Aspect.AspectFit,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Start
            };
            var tapGestureRecognizer = new TapGestureRecognizer();
            tapGestureRecognizer.Tapped += async (sender, e) =>
            {
                image.Opacity = .5;
                await Task.Delay(200);
                image.Opacity = 1;
            };
            image.GestureRecognizers.Add(tapGestureRecognizer);
            StackLayout stackLayout = new StackLayout
            {
                VerticalOptions = LayoutOptions.StartAndExpand,
                Children =
                {
                    image,
                    labelLarge,
                    labelSmall,
                    button,
                    entry,
                    entry1,
                    entry2,
                    entry3,
                    entry4
                },
                HeightRequest = 1500
            };
            ScrollView scrollView = new ScrollView
            {
                VerticalOptions = LayoutOptions.FillAndExpand,
                Content = stackLayout
            };
            // Accomodate iPhone status bar.
            this.BackgroundColor = Color.GreenYellow;
            this.Padding = new Thickness(10, Device.OnPlatform(20, 0, 0), 10, 5);
            this.Content = scrollView;
        }
    }
}
