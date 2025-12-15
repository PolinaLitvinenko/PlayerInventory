using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 1");
            Console.WriteLine("Введите название первого продукта");
            string firstName = StrInput();
            Console.WriteLine("Введите название второго продукта");
            string secondName = StrInput();
            Console.WriteLine("Введите 1-ую цену");
            int firstPrice = IntInput();
            Console.WriteLine("Введите 2-ую цену");
            int secondPrice = IntInput();
            Console.WriteLine("Введите 1-й вес");
            float firstWeight = FloatInput();
            Console.WriteLine("Введите 2-й вес");
            float secondWeight = FloatInput();
            Item firstItem = new Item(firstName, firstPrice, firstWeight);
            Item secondItem = new Item(secondName, secondPrice, secondWeight);
            Item[] items = new Item[2];
            items[0] = firstItem;
            items[1] = secondItem;
            for(int i = 0; i < items.Length; i++)
            {
                items[i].DisplayInfo();
            }
            Console.WriteLine("Задание 2");
            PlayerInventory inventory = new PlayerInventory(5,25);
            Item thirdItem = new Item("кожа", 10, 5);
            Item fourthItem = new Item("картошка", 5, 3);
            Item fifthItem = new Item("ведро", 6, 2);
            Item sixthItem = new Item("меч", 50, 10);
            thirdItem.DisplayInfo();
            fourthItem.DisplayInfo();
            fifthItem.DisplayInfo();
            sixthItem.DisplayInfo();
            inventory.AddItem(firstItem);
            inventory.AddItem(secondItem);
            inventory.AddItem(thirdItem);
            inventory.AddItem(fourthItem);
            inventory.AddItem(fifthItem);
            inventory.AddItem(sixthItem);
            Console.WriteLine($"Общий вес вещей в инвентаре равен {inventory.GetTotalWeight()}");
            Console.WriteLine("Задание 3");
            PlayerInventory inventoryPlayer = new PlayerInventory(5, 25);
            Player player = new Player(StrInput(), inventoryPlayer);
            player.PickUpItem(firstItem);
            player.PickUpItem(secondItem);
            player.PickUpItem(thirdItem);
            player.PickUpItem(fourthItem);
            player.ShowInventory();
            player.GetInventoryValue();






        }
        static int IntInput()
        {
            while (true)
            {
                Console.WriteLine("Введите число");
                if (int.TryParse(Console.ReadLine(), out int IntNum))
                {
                    return IntNum;
                }
                else
                {
                    Console.WriteLine("Вы ввели неверный формат, введите число");
                }

            }
        }
        static float FloatInput()
        {
            while (true)
            {
                Console.WriteLine("Введите число");
                if (float.TryParse(Console.ReadLine(), out float FloatNum))
                {
                    return FloatNum;
                }
                else
                {
                    Console.WriteLine("Вы ввели неверный формат, введите число");
                }

            }
        }
        static string StrInput()
        {
            while (true)
            {
                Console.WriteLine("Введите строку");
                string str = Console.ReadLine().Trim();
                if(str.Length > 0)
                {
                    return str;
                }
                else
                {
                    Console.WriteLine("Введен неверный формат, введите строку");
                }
            }
        }
    }
}
