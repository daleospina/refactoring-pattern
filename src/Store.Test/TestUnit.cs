using Store.ConsoleApplication;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Store.Test
{
    [TestClass]
    public class TestAssemblyTests
    {
        [TestMethod]
        public void aNormalItemShouldDregrateinOne()
        {
            Item item = new Item { Name = "+5 Dexterity Vest", SellIn = 10, Quality = 20 };
            Program app = new Program(new List<Item> { item });

            app.UpdateQuality();

            Assert.AreEqual("+5 Dexterity Vest", item.Name);
            Assert.AreEqual(9, item.SellIn);
            Assert.AreEqual(19, item.Quality);
        }

        [TestMethod]
        public void theQualityShouldNotBeMinorThanZero()
        {
            Item item = new Item { Name = "+5 Dexterity Vest", SellIn = 10, Quality = 0 };
            Program app = new Program(new List<Item> { item });

            app.UpdateQuality();

            Assert.AreEqual("+5 Dexterity Vest", item.Name);
            Assert.AreEqual(9, item.SellIn);
            Assert.AreEqual(0, item.Quality);
        }

        [TestMethod]
        public void theQualityShouldBeDregradateInTwoWhenSellInIsThanZero()
        {
            Item item = new Item { Name = "+5 Dexterity Vest", SellIn = 0, Quality = 20 };
            Program app = new Program(new List<Item> { item });

            app.UpdateQuality();

            Assert.AreEqual("+5 Dexterity Vest", item.Name);
            Assert.AreEqual(-1, item.SellIn);
            Assert.AreEqual(18, item.Quality);
        }

        [TestMethod]
        public void anAgedBrieItemShouldIncreaseHisQuality()
        {
            Item item = new Item { Name = "Aged Brie", SellIn = 2, Quality = 0 };
            Program app = new Program(new List<Item> { item });

            app.UpdateQuality();

            Assert.AreEqual("Aged Brie", item.Name);
            Assert.AreEqual(1, item.SellIn);
            Assert.AreEqual(1, item.Quality);
        }

        [TestMethod]
        public void anAgedBrieItemShouldIncreaseHisQualityInTwoWhenSellInIsZero()
        {
            Item item = new Item { Name = "Aged Brie", SellIn = 0, Quality = 0 };
            Program app = new Program(new List<Item> { item });

            app.UpdateQuality();

            Assert.AreEqual("Aged Brie", item.Name);
            Assert.AreEqual(-1, item.SellIn);
            Assert.AreEqual(2, item.Quality);
        }

        [TestMethod]
        public void QualityIsNeverGreaterThan50()
        {
            Item item = new Item { Name = "Aged Brie", SellIn = 2, Quality = 50 };
            Program app = new Program(new List<Item> { item });

            app.UpdateQuality();

            Assert.AreEqual("Aged Brie", item.Name);
            Assert.AreEqual(1, item.SellIn);
            Assert.AreEqual(50, item.Quality);
        }

        [TestMethod]
        public void aSulfurasMustBeLegendary()
        {
            Item item = new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = 0, Quality = 80 };
            Program app = new Program(new List<Item> { item });

            app.UpdateQuality();

            Assert.AreEqual("Sulfuras, Hand of Ragnaros", item.Name);
            Assert.AreEqual(0, item.SellIn);
            Assert.AreEqual(80, item.Quality);
        }

        [TestMethod]
        public void ticketShouldBeIncreaseHisQuality()
        {
            Item item = new Item
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 11,
                Quality = 20
            };
            Program app = new Program(new List<Item> { item });

            app.UpdateQuality();

            Assert.AreEqual("Backstage passes to a TAFKAL80ETC concert", item.Name);
            Assert.AreEqual(10, item.SellIn);
            Assert.AreEqual(21, item.Quality);
        }

        [TestMethod]
        public void ticketShouldBeIncreaseInTwoHisQuality()
        {
            Item item = new Item
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 10,
                Quality = 20
            };
            Program app = new Program(new List<Item> { item });

            app.UpdateQuality();

            Assert.AreEqual("Backstage passes to a TAFKAL80ETC concert", item.Name);
            Assert.AreEqual(9, item.SellIn);
            Assert.AreEqual(22, item.Quality);
        }

        [TestMethod]
        public void ticketShouldBeDecreaseUntilZeroHisQualityWhenSellwasFinish()
        {
            Item item = new Item
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 0,
                Quality = 20
            };
            Program app = new Program(new List<Item> { item });

            app.UpdateQuality();

            Assert.AreEqual("Backstage passes to a TAFKAL80ETC concert", item.Name);
            Assert.AreEqual(-1, item.SellIn);
            Assert.AreEqual(0, item.Quality);
        }

        [TestMethod]
        public void ticketShouldBeeIncreaseInThreeHisQuality()
        {
            Item item = new Item
            {
                Name = "Backstage passes to a TAFKAL80ETC concert",
                SellIn = 5,
                Quality = 20
            };
            Program app = new Program(new List<Item> { item });

            app.UpdateQuality();

            Assert.AreEqual("Backstage passes to a TAFKAL80ETC concert", item.Name);
            Assert.AreEqual(4, item.SellIn);
            Assert.AreEqual(23, item.Quality);
        }
    }
}