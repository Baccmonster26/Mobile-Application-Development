using System;
using System.Collections.Generic;
using System.Text;

namespace MidTermExam
{
    public class Group : List<Trip>
    {
        public String Key { get; set; }

        public Group(String key, List<Trip> items)
        {
            Key = key;
            foreach (Trip item in items)
            {
                this.Add(item);
            }
        }
    }
}
