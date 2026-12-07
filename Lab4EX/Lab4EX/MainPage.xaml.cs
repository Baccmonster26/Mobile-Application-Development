using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Lab4EX
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            Order clothesOrder = new Order();

            Label OrderSummary = new Label
            {
                FontSize = 20
            };

            Picker picker = new Picker
            {
                Title = "Select Product from List"
            };
            picker.Items.Add("Shirt");
            picker.Items.Add("Shorts");
            picker.Items.Add("Pants");
            picker.Items.Add("Shoes");
            picker.SelectedIndexChanged += (sender, args) =>
            {
                clothesOrder.Product = picker.Items[picker.SelectedIndex];
                OrderSummary.Text = "The Product = " + clothesOrder.Product +
                    "\n" + "Qty = " + clothesOrder.Qty + 
                    "\n" + "Order Date = " + clothesOrder.OrderDate +
                    "\n" + "Order Time = " + clothesOrder.OrderTime;
            };

            Label qtyLabel = new Label
            {
                Text = "Enter Product Quantity"
            };

            Stepper stepper = new Stepper
            {
                Minimum = 0,
                Maximum = 1000,
                Increment = 1
            };
            stepper.ValueChanged += (sender, e) =>
            {
                clothesOrder.Qty = stepper.Value.ToString();
                OrderSummary.Text = "The Product = " + clothesOrder.Product +
                    "\n" + "Qty = " + clothesOrder.Qty +
                    "\n" + "Order Date = " + clothesOrder.OrderDate +
                    "\n" + "Order Time = " + clothesOrder.OrderTime;
            };

            StackLayout hstack = new StackLayout
            {
                Orientation = StackOrientation.Horizontal,
                Children =
                {
                    qtyLabel,
                    stepper
                }
            };

            DatePicker datePicker = new DatePicker
            {
                Format = "d"
            };

            datePicker.DateSelected += (object sender, DateChangedEventArgs e) =>
            {
                clothesOrder.OrderDate = datePicker.Date.ToString();
                OrderSummary.Text = "The Product = " + clothesOrder.Product +
                    "\n" + "Qty = " + clothesOrder.Qty +
                    "\n" + "Order Date = " + clothesOrder.OrderDate +
                    "\n" + "Order Time = " + clothesOrder.OrderTime;
            };

            TimePicker timePicker = new TimePicker
            {
                Format = "t"
            };

            timePicker.PropertyChanged += (sender, args) =>
            {
                clothesOrder.OrderTime = timePicker.Time.ToString();
                OrderSummary.Text = "The Product = " + clothesOrder.Product +
                    "\n" + "Qty = " + clothesOrder.Qty +
                    "\n" + "Order Date = " + clothesOrder.OrderDate +
                    "\n" + "Order Time = " + clothesOrder.OrderTime;
            };

            Label satisfactionSurvey = new Label
            {
                Text = "Use slider to pick a satisfaction level for this order: "
            };

            Slider slider = new Slider
            {
                Minimum = 0,
                Maximum = 10,
                Value = 5
            };

            slider.ValueChanged += (sender, e) =>
            {
                clothesOrder.Satisfaction = slider.Value.ToString();
                OrderSummary.Text = "The Product = " + clothesOrder.Product +
                    "\n" + "Qty = " + clothesOrder.Qty +
                    "\n" + "Order Date = " + clothesOrder.OrderDate +
                    "\n" + "Order Time = " + clothesOrder.OrderTime +
                    "\n" + "Satisfaction = " + clothesOrder.Satisfaction;
            };

            StackLayout stack = new StackLayout
            {
                Children =
                {
                    picker,
                    hstack,
                    datePicker,
                    timePicker,
                    satisfactionSurvey,
                    slider,
                    OrderSummary
                }
            };

            this.Content = stack;
        }
    }
}
