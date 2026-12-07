using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FullBindingExample
{
    class ItemBinding : INotifyPropertyChanged
    {    
        public event PropertyChangedEventHandler PropertyChanged;
        private string title;
        private string description;

        public string Title
        {
            set
            {
                if (!value.Equals(title, StringComparison.Ordinal))
                {
                    title = value;
                    OnPropetryChanged("Title");
                }
            }
            get
            {
                return title;
            }
        }


        public string Description
        {
            set
            {
                if (!value.Equals(title, StringComparison.Ordinal))
                {
                    description= value;
                    OnPropetryChanged("Description");
                }
            }
            get
            {
                return description;
            }
        }
        void OnPropetryChanged([CallerMemberName] string propertyName=null)
        {
            var handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
