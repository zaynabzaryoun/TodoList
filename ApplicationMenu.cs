using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoList
{
    internal class ApplicationMenu
    {
        public ApplicationMenu(string menuItems)
        {
            if (string.IsNullOrWhiteSpace(menuItems))
            {
                Console.WriteLine("Menu items cannot be null or contain white space"); 
            }
            this.MenuItems = menuItems;
        }

        public string MenuItems;
        public void ShowMenu()
        {
            Console.WriteLine(MenuItems);
        }
    }
}
