using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FurnitureStore_Beltyukov.Classes
{
    public class Item
    {
        public string name {  get; set; }
        public string price { get; set; }
        public string src { get; set; }

        public Item(string name, string price, string src)
        {
            this.name = name;
            this.price = price;
            this.src = src;
        }
    }
}
