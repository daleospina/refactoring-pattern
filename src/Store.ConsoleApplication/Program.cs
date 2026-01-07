using System;
using System.Collections.Generic;

namespace Store.ConsoleApplication
{
    public class Program
    {
        IList<Item> Items;

        public Program(List<Item> items)
        {
            this.Items = items;
        }

        public static void Main(string[] args)
        {
            Console.WriteLine("OMGHAI!");

            var app = new Program(new List<Item>
                                          {
                                              new Item {Name = "+5 Dexterity Vest", SellIn = 10, Quality = 20},
                                              new Item {Name = "Aged Brie", SellIn = 2, Quality = 0},
                                              new Item {Name = "Elixir of the Mongoose", SellIn = 5, Quality = 7},
                                              new Item {Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80},
                                              new Item {Name = "Backstage passes to a TAFKAL80ETC concert",SellIn = 15,Quality = 20}
                                          });
            app.UpdateQuality();

            app.ShowItems();

            Console.ReadKey();
        }


        public void UpdateQuality()
        {
            for (var i = 0; i < Items.Count; i++)
            {
                switch (Items[i].Name)
                {
                    case "Aged Brie":

                        Items[i].SellIn = Items[i].SellIn - 1;

                        if (Items[i].Quality < 50)
                        {
                            Items[i].Quality = Items[i].SellIn < 0 ? Items[i].Quality + 2 : Items[i].Quality + 1;
                        }

                        break;

                    case "Backstage passes to a TAFKAL80ETC concert":
                        if (Items[i].SellIn <= 0)
                        {
                            Items[i].Quality = 0;
                        }
                        else if (Items[i].Quality < 50)
                        {
                            Items[i].Quality = Items[i].Quality + 1;

                            if (Items[i].SellIn < 11)
                            {
                                Items[i].Quality = Items[i].Quality + 1;
                            }

                            if (Items[i].SellIn < 6)
                            {
                                Items[i].Quality = Items[i].Quality + 1;
                            }

                        }
                        Items[i].SellIn = Items[i].SellIn - 1;
                        if (Items[i].SellIn < 0)
                        {
                            Items[i].Quality = 0;
                        }

                        break;
                    case "Sulfuras, Hand of Ragnaros":
                        break;

                    default:
                        if (Items[i].Name != "Aged Brie" && Items[i].Name != "Backstage passes to a TAFKAL80ETC concert")
                        {
                            if (Items[i].Quality > 0)
                            {
                                if (Items[i].Name != "Sulfuras, Hand of Ragnaros")
                                {
                                    Items[i].Quality = Items[i].Quality - 1;
                                }
                            }
                        }
                        else
                        {
                            if (Items[i].Quality < 50)
                            {
                                Items[i].Quality = Items[i].Quality + 1;

                                if (Items[i].Name == "Backstage passes to a TAFKAL80ETC concert")
                                {
                                    if (Items[i].SellIn < 11)
                                    {
                                        if (Items[i].Quality < 50)
                                        {
                                            Items[i].Quality = Items[i].Quality + 1;
                                        }
                                    }

                                    if (Items[i].SellIn < 6)
                                    {
                                        if (Items[i].Quality < 50)
                                        {
                                            Items[i].Quality = Items[i].Quality + 1;
                                        }
                                    }
                                }
                            }
                        }

                        if (Items[i].Name != "Sulfuras, Hand of Ragnaros")
                        {
                            Items[i].SellIn = Items[i].SellIn - 1;
                        }

                        if (Items[i].SellIn < 0)
                        {
                            if (Items[i].Name != "Aged Brie")
                            {
                                if (Items[i].Name != "Backstage passes to a TAFKAL80ETC concert")
                                {
                                    if (Items[i].Quality > 0)
                                    {
                                        if (Items[i].Name != "Sulfuras, Hand of Ragnaros")
                                        {
                                            Items[i].Quality = Items[i].Quality - 1;
                                        }
                                    }
                                }
                                else
                                {
                                    Items[i].Quality = Items[i].Quality - Items[i].Quality;
                                }
                            }
                            else
                            {
                                if (Items[i].Quality < 50)
                                {
                                    Items[i].Quality = Items[i].Quality + 1;
                                }
                            }
                        }

                        break;
                }
            }

        }

        public void ShowItems()
        {
            foreach (var item in Items)
            {
                Console.WriteLine(
                    string.Format(
                        "Name: {0} - Sellin: {1} - Quality: {2}",
                        item.Name,
                        item.SellIn,
                        item.Quality));
            }
        }

    }
}
