using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject
{
    class Group : List<ListItem>
    {
        public String Key { get; set; }

        public Group(String key, List<ListItem> items)
        {
            Key = key;
            foreach (ListItem item in items)
            {
                this.Add(item);
            }
        }
    }
}
