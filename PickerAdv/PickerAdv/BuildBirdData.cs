using System;
using System.Collections.Generic;
using System.Text;

namespace PickerAdv
{
    class BuildBirdData
    {

        public List<Bird> Birds;
        public BuildBirdData()
        {
            Birds = new List<Bird>();

            Birds.Add(new Bird
            {
                Name = "Blue Bird",
                Location = "North America",
                Details = "The blue bird is a blue colored bird.",
                ImageUrl = "Bird.jpg"
                // ImageUrl = "https://www.mywebsite.com/images/BlueBird1.jpg"
            });
            //Bird b1 = new Bird();
            //b1.Name = "BlueBird";
            //b1.Location = "NA";
            //b1.Details = "asdfasdfas";
            //b1.ImageUrl = "asdfasdfsa";

            Birds.Add(new Bird
            {
                Name = "Cardinal",
                Location = "North America",
                Details = "The red bird is a red colored bird.",
                ImageUrl = "Bird.jpg"
                // ImageUrl = "https://www.mywebsite.com/images/RedBird1.jpg"
            });

            Birds.Add(new Bird
            {
                Name = "Parrot",
                Location = "Tropical Places",
                Details = "The yellow bird is a yellow colored bird.",
                ImageUrl = "Bird.jpg"
                // ImageUrl = "https://www.mywebsite.com/images/RedBird1.jpg"
            });

            Birds.Add(new Bird
            {
                Name = "Bald Eagle",
                Location = "North America",
                Details = "The black/white/yellow bird is a black/white/yellow colored bird.",
                ImageUrl = "Bird.jpg"
                // ImageUrl = "https://www.mywebsite.com/images/RedBird1.jpg"
            });
        }

    }
}
