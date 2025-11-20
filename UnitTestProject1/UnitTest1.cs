using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using PDKacha;
using PDKacha.MockFile;
using System.Linq;

namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestRatingDecreace()
        {
            Form1 form1 = new Form1();
            var result = form1.SortGyms("По уменьшению рейтинга", new List<Gym>()
            {
                new Gym(4.5, 1, "First",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 5, 10,new List<string>()),
                new Gym(3, 2, "Second",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 4, 15,new List<string>()),
                new Gym(6, 3, "Third",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 3, 1,new List<string>()),
                new Gym(7, 4, "Fourth", new TimeSpan(10, 00, 00), new TimeSpan(20, 00, 00), new List < string >(), new List < string >(), new List < string >(), false, 2, 8, new List < string >())
            });
            var expected = new List<Gym>()
            {
                new Gym(4.5, 1, "First",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 5, 10,new List<string>()),
                new Gym(3, 2, "Second",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 4, 15,new List<string>()),
                new Gym(6, 3, "Third",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 3, 1,new List<string>()),
                new Gym(7, 4, "Fourth", new TimeSpan(10, 00, 00), new TimeSpan(20, 00, 00), new List < string >(), new List < string >(), new List < string >(), false, 2, 8, new List < string >())
            };
            CollectionAssert.AreEqual(expected, result, new GymComparer());
        }
        [TestMethod]
        public void TestRatingIncreace()
        {
            Form1 form1 = new Form1();
            var result = form1.SortGyms("По увеличению рейтинга", new List<Gym>()
            {
                new Gym(4.5, 1, "First",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 5, 10,new List<string>()),
                new Gym(3, 2, "Second",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 4, 15,new List<string>()),
                new Gym(6, 3, "Third",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 3, 1,new List<string>()),
                new Gym(7, 4, "Fourth", new TimeSpan(10, 00, 00), new TimeSpan(20, 00, 00), new List < string >(), new List < string >(), new List < string >(), false, 2, 8, new List < string >())
            });
            var expected = new List<Gym>()
            {
                new Gym(7, 4, "Fourth", new TimeSpan(10, 00, 00), new TimeSpan(20, 00, 00), new List < string >(), new List < string >(), new List < string >(), false, 2, 8, new List < string >()),
                new Gym(6, 3, "Third",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 3, 1,new List<string>()),
                new Gym(3, 2, "Second",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 4, 15,new List<string>()),
                new Gym(4.5, 1, "First",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 5, 10,new List<string>())
            };
            CollectionAssert.AreEqual(expected, result, new GymComparer());
        }
        [TestMethod]
        public void TestRouteIncreace()
        {
            Form1 form1 = new Form1();
            var result = form1.SortGyms("По увеличению расстояния", new List<Gym>()
            {
                new Gym(4.5, 1, "First",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 5, 10,new List<string>()),
                new Gym(3, 2, "Second",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 4, 15,new List<string>()),
                new Gym(6, 3, "Third",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 3, 1,new List<string>()),
                new Gym(7, 4, "Fourth", new TimeSpan(10, 00, 00), new TimeSpan(20, 00, 00), new List < string >(), new List < string >(), new List < string >(), false, 2, 8, new List < string >())
            });
            var expected = new List<Gym>()
            {
                new Gym(3, 2, "Second",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 4, 15,new List<string>()),
                new Gym(4.5, 1, "First",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 5, 10,new List<string>()),
                 new Gym(6, 3, "Third",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 3, 1,new List<string>()),
                new Gym(7, 4, "Fourth", new TimeSpan(10, 00, 00), new TimeSpan(20, 00, 00), new List < string >(), new List < string >(), new List < string >(), false, 2, 8, new List < string >())
            };
            CollectionAssert.AreEqual(expected, result, new GymComparer());
        }
        [TestMethod]
        public void TestRouteDecreace()
        {
            Form1 form1 = new Form1();
            var result = form1.SortGyms("По уменьшению расстояния", new List<Gym>()
            {
                new Gym(4.5, 1, "First",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 5, 10,new List<string>()),
                new Gym(3, 2, "Second",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 4, 15,new List<string>()),
                new Gym(6, 3, "Third",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 3, 1,new List<string>()),
                new Gym(7, 4, "Fourth", new TimeSpan(10, 00, 00), new TimeSpan(20, 00, 00), new List < string >(), new List < string >(), new List < string >(), false, 2, 8, new List < string >())
            });
            var expected = new List<Gym>()
            {
                new Gym(7, 4, "Fourth", new TimeSpan(10, 00, 00), new TimeSpan(20, 00, 00), new List < string >(), new List < string >(), new List < string >(), false, 2, 8, new List < string >()),
                new Gym(6, 3, "Third",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 3, 1,new List<string>()),
                new Gym(4.5, 1, "First",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 5, 10,new List<string>()),
                new Gym(3, 2, "Second",new TimeSpan(10,00,00),new TimeSpan(20,00,00),new List<string>(),new List<string>(),new List<string>(),false, 4, 15,new List<string>()),
                   };
            CollectionAssert.AreEqual(expected, result, new GymComparer());
        }

    }
    class GymComparer : Comparer<Gym>
    {
        public override int Compare(Gym x, Gym y)
        {
            if (x.route != y.route || x.IdGym != y.IdGym || x.gymName != y.gymName || x.WorkingBeginTime != y.WorkingBeginTime || x.WorkingEndTime != y.WorkingEndTime || !x.trainingType.SequenceEqual(y.trainingType) || !x.priceList.SequenceEqual(y.priceList) || !x.Contacts.SequenceEqual(y.Contacts) || x.AdminAdded != y.AdminAdded || x.rating != y.rating || x.NumberReviews != y.NumberReviews || !x.imageURL.SequenceEqual(y.imageURL))
                return -1;
            else
                return 0;
        }
    }
}
