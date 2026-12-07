using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace MidTermExam
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            ListViewGroupingTemplate();
        }

        public static void AddToList(String Name, String Purpose, String Start, String End, String City, String State, String Airline, String Cost)
        {
            List < Trip > = new Trip { Name = Name, Purpose = Purpose, Start = Start, End = End, City = City, State = State, Airline = Airline, Cost = Cost };
        }

        public void ListViewGroupingTemplate()
        {
            this.Title = "Main Page";
            Label label1 = new Label
            {
                Text = "This is the main page!"
            };
            ListView listView = new ListView()
            {
                VerticalOptions = LayoutOptions.Start,
                HorizontalOptions = LayoutOptions.Fill,
                IsGroupingEnabled = true,
                GroupDisplayBinding = new Binding("Key"),
                GroupHeaderTemplate = new DataTemplate(typeof(HeaderCell)),
                HasUnevenRows = true,
                ItemTemplate = new DataTemplate(typeof(TextCell))
                {
                    Bindings =
                    {
                        {TextCell.TextProperty, new Binding("Name") },
                        {TextCell.DetailProperty, new Binding("Purpose") }
                    }
                }
            };
            listView.ItemTapped += (sender, args) =>
            {
                Trip item = (Trip)args.Item;
                DisplayAlert("Data in Row", item.Name + "\n" + item.Purpose + "\n" + item.Start +
                    "\n" + item.End + "\n" + item.City + "\n" + item.State + "\n" + item.Airline +
                    "\n" + item.Cost, "OK");
            };

            List<Group> itemsGrouped = new List<Group>
            {
                new Group("Trips", new List<Trip>
                {
                    new Trip{Name="Indiana Trip", Purpose="Vacation", Start="1/1/2023", End="1/30/2023", City="Lowell", State="Indiana", Airline="Delta", Cost="$300" },
                }),
            };

            Button TabButton = new Button()
            {
                Text = "Create new Trip"
            };
            TabButton.Clicked += async (sender, args) =>
            {
                await Navigation.PushAsync(new NewTrip());
            };

            listView.ItemsSource = itemsGrouped;
            StackLayout stack = new StackLayout
            {
                HorizontalOptions = LayoutOptions.FillAndExpand,
                Orientation = StackOrientation.Horizontal,
                Children =
                {
                    listView,
                    TabButton
                }
            };
            ScrollView scrollView = new ScrollView
            {
                VerticalOptions = LayoutOptions.FillAndExpand,
                Content = stack
            };
            this.Content = scrollView;
            this.Padding = new Thickness(15, 20, 15, 20);
        }
    }
}
