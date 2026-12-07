using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace PickerAdv
{
    public partial class MainPage : ContentPage
    {
        Label BirdNameLabel = new Label
        {
            HorizontalOptions = LayoutOptions.Center
        };
        Label BirdLocationLabel = new Label
        {
            FontAttributes = FontAttributes.Italic,
            HorizontalOptions = LayoutOptions.Center
        };
        Label detailLabel = new Label
        {

        };
        Label BirdImage = new Label
        {
            HeightRequest = 200,
            WidthRequest = 200,
            HorizontalOptions = LayoutOptions.CenterAndExpand
        };
        public MainPage()
        {
            InitializeComponent();

            // Create an object that builds the list of bird objects.
            BuildBirdData bd = new BuildBirdData();

            Picker picker = new Picker
            {
                Title = "Select a Bird",
                TitleColor = Color.Red
            };
            picker.ItemsSource = bd.Birds;
            picker.ItemDisplayBinding = new Binding("Name");
            picker.SelectedIndexChanged += OnPickerSelectedIndexChanged;

            StackLayout stack = new StackLayout
            {
                Margin = new Thickness(20, 35, 20, 20),
                Children =
                {
                    picker,
                    BirdNameLabel,
                    BirdImage,
                    BirdLocationLabel,
                    detailLabel
                }

            };
            
            this.Content = stack;

        }

        // Event handler for the picker control.
        void OnPickerSelectedIndexChanged(object sender, EventArgs e)
        {

            Picker picker = (Picker)sender;
            int selectedIndex = picker.SelectedIndex;
            Bird b = new Bird();

            if (selectedIndex != -1)
            {
                b = (Bird)picker.ItemsSource[selectedIndex];
                BirdNameLabel.Text = b.Name;
                BirdLocationLabel.Text = b.Location;
                detailLabel.Text = b.Details;
                BirdImage.Source = b.ImageUrl;
            }

        }

    }
}
