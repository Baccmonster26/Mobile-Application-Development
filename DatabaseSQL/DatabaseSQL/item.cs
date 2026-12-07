using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
namespace DatabaseSQL
{
    public class item
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        
        [MaxLength(75)]
        public string Title { get; set; }

        [MaxLength(120)]
        public string Description { get; set; }
    }
}
