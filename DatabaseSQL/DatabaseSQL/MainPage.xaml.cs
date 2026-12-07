using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using System.IO;
using SQLite;
namespace DatabaseSQL
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            Label label1 = new Label
            {
                FontSize = 20
            };
            // Establish connection to local SQLite DB.
            var db = CreateConnection();
            label1.Text = "Connection to DB established";
            // Create tables in database.
            int status = CreateTables(db);
            if (status == 1)
            {
                label1.Text = label1.Text + "\n" + "Tables created.";
            }

            // Insert data into Item Table.
            status = InsertDataItem(db);

            // Query data using SQL.
            Button GetItemDataButton = new Button()
            {
                Text = "Retrieve data from DB using SQL",
                HorizontalOptions = LayoutOptions.Center
            };
            GetItemDataButton.Clicked += async (sender, args) =>
            {
                var firstRow = db.Query<item>("SELECT * FROM item " +
                    "WHERE Title='Dune' ");
                label1.Text = "Row1 = " + "\n" + "Title: " + firstRow.First().Title 
                + "\n" + "Description: " + firstRow.First().Description;
            };
            StackLayout stack = new StackLayout
            {
                Children =
                {
                    label1,
                    GetItemDataButton
                }
            };
            Content = stack;
        }

        public static SQLiteConnection CreateConnection()
        {
            string dbPath = "";
#if __ANDROID__
            string dbPath = Path.combine
            (System.Environment.GetFolderPath(
            System.Environment.SpecialFolder.Personal), "MyDB.db3"); 
#else

#if __IOS__
            string folder = Environment.GetFolderPath(
            Environment.SpecialFolder.Personal);
            folder = Path.Combine(folder, "..", "Library");
            var dbPath = Path.Combine(folder, dbName);
#endif
#endif
            SQLiteConnection db = new SQLiteConnection(dbPath);
            return db;
        }

        public static int CreateTables(SQLiteConnection conn)
        {
            // Create tables using class definitions.
            try
            {
                conn.CreateTable<item>();
                return 1;
            }
            catch (Exception e)
            {
                return 0;
            }
        }

        public static int InsertDataItem(SQLiteConnection conn)
        {
            // Insert data using an object into the Item table.
            try
            {
                var item = new item { Title = "Dune", Description = "Book about a planet" };
                conn.Insert(item);
                item = new item { Title = "I Robot", Description = "Book about a robot" };
                conn.Insert(item);
                return 1;
            }
            catch (Exception e)
            {
                return 0;
            }
        }
    }
}
