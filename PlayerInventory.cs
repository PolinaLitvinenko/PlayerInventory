using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace dz
{
    internal class PlayerInventory
    {
        private Item[] items;
        private float weightCapacity;
        public PlayerInventory(int k, float weightCapacity)
        {
            items = new Item[k];
            this.weightCapacity = weightCapacity;
        }
        public void AddItem(Item item)
        {
            int k = 0;
            int Index = 0;
            for (int i = items.Length-1; i >= 0; i--)
            {
                if (items[i] != null)
                {
                    k++;
                }
                else
                {
                    Index = i;
                }
            }
            if (k == items.Length)
            {
                Console.WriteLine("Инвентарь полон");
            }
            else
            {
                if (item.Weight < weightCapacity)
                {
                    items[Index] = item;
                }
                else
                {
                            Console.WriteLine("Инвентарь не может вместить данный предмет");
                }
            }  
        
        }
        public float GetTotalWeight()
        {
            float Sum = 0;
            for(int i = 0; i < items.Length; i++)
            {
                if (items[i] != null)
                {
                    Sum += items[i].Weight;
                }
            }
            return Sum;

        }
        public int GetTotalPrice()
        {
            int Sum = 0;
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] != null)
                {
                    Sum += items[i].Price;
                }
            }
            return Sum;

        }
        public void GetInfoItem()
        {
            for(int i = 0; i < items.Length;i++)
            {
                if (items[i] != null)
                {
                    items[i].DisplayInfo();
                }
            }
        }
        

    }
}
