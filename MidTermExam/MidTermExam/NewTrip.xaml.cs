using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MidTermExam
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class NewTrip : ContentPage
    {
        public NewTrip()
        {
            InitializeComponent();

            Entry entry = new Entry
            {
                Text = "Name",
                VerticalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Text
            };

            Picker picker1 = new Picker
            {
                Title = "Trip Purpose",
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.CenterAndExpand
            };

            picker1.Items.Add("Business Trip");
            picker1.Items.Add("Conference Trip");
            picker1.Items.Add("Vacation");
            picker1.Items.Add("Family Visit");

            picker1.SelectedIndexChanged += (sender, args) =>
            {
                Trip trip = new Trip();
                trip.Purpose = picker1.Items[picker1.SelectedIndex];
            };

            Entry entry2 = new Entry
            {
                Text = "Start Date",
                VerticalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Text
            };
            Entry entry3 = new Entry
            {
                Text = "End Date",
                VerticalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Text
            };
            Entry entry4 = new Entry
            {
                Text = "Destination City",
                VerticalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Text
            };
            Entry entry5 = new Entry
            {
                Text = "Destination State",
                VerticalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Text
            };
            Entry entry6 = new Entry
            {
                Text = "Airline",
                VerticalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Text
            };
            Entry entry7 = new Entry
            {
                Text = "Flight Cost",
                VerticalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Text
            };
            Button save = new Button
            {
                Text = "Save",
                HorizontalOptions = LayoutOptions.Center
            };
            save.Clicked += (sender, args) =>
            {
                String Name = entry.Text;
                String Purpose = Convert.ToString(picker1.SelectedIndex);
                String Start = entry2.Text;
                String End = entry3.Text;
                String City = entry4.Text;
                String State = entry5.Text;
                String Airline = entry6.Text;
                String Cost = entry7.Text;

                MainPage.AddToList(Name, Purpose, Start, End, City, State, Airline, Cost);

            };

            StackLayout stackLayout = new StackLayout
            {
                Children =
                {
                    entry,
                    picker1,
                    entry2,
                    entry3,
                    entry4,
                    entry5,
                    entry6,
                    entry7,
                    save
                },
                HeightRequest = 1500
            };
            ScrollView scrollView = new ScrollView
            {
                VerticalOptions = LayoutOptions.FillAndExpand,
                Content = stackLayout
            };
            // Accomodate iPhone status bar.
            this.Padding = new Thickness(10, Device.OnPlatform(20, 0, 0), 10, 5);
            this.Content = scrollView;

        }
        
    }
}