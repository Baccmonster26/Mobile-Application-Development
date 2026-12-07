using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;
namespace inclassEx
{
    public class HeaderCell : ViewCell
    {
        public HeaderCell()
        {
            this.Height = 40;
            Label title = new Label
            {
                FontSize = 20,
                TextColor = Color.Black,
                BackgroundColor = Color.Aquamarine,
                VerticalOptions = LayoutOptions.Center
            };
            title.SetBinding(Label.TextProperty, "Key");

            StackLayout stack = new StackLayout
            {
                HorizontalOptions = LayoutOptions.FillAndExpand,
                HeightRequest = 40,
                BackgroundColor = Color.Aquamarine,
                Padding = 5,
                Orientation = StackOrientation.Horizontal,
                Children =
                {
                    title
                }
            };
            View = stack;
        }
    }
}
