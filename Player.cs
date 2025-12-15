using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz
{
    internal class Player
    {
        private string name;
        private PlayerInventory inventory;
        public Player(string name, PlayerInventory inventory)
        {
            this.name = name;
            this.inventory = inventory;
        }
        public void PickUpItem(Item item)
        {
            inventory.AddItem(item);
        }
        public void ShowInventory()
        {
            Console.WriteLine($"Имя игрока:{name}");
            inventory.GetInfoItem();
        }
        public void GetInventoryValue()
        {
            Console.WriteLine($"Общая цена вещей в инвентаре равна {inventory.GetTotalPrice()}");
            Console.WriteLine($"Общий вес вещей в инвентаре равен {inventory.GetTotalWeight()}");
        }

    }
}
