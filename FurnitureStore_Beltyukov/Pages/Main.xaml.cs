using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using FurnitureStore_Beltyukov.Classes;

namespace FurnitureStore_Beltyukov.Pages
{
    /// <summary>
    /// Логика взаимодействия для Main.xaml
    /// </summary>
    public partial class Main : Page
    {
        public List<Item> items = new List<Item>();
        public Main()
        {
            InitializeComponent();
            items.Add(new Item("Шкаф", 20000, "shkaf.png"));
            items.Add(new Item("Диван", 35000, "divan.png"));
            items.Add(new Item("Стол", 12000, "stol.jpg"));
            items.Add(new Item("Кресло", 15000, "kreslo.jpg"));
            items.Add(new Item("Кровать", 28000, "krovat.jpg"));
            LoadItems();
        }
        public void LoadItems()
        {
            parent.Children.Clear();

            foreach (Item item in items)
            {
                parent.Children.Add(new Elements.Item(item));
            }
        }
    }
}
