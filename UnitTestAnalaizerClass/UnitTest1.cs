using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using AnalaizerClassLibrary;
//5. бібліотека AnalaizerClassLibrary метод GetPriority

namespace UnitTestAnalaizerClass
{
    [TestClass]
    public class UnitTest1
    {

        public TestContext TestContext { get; set; }

        [TestMethod]
        [DataSource("System.Data.SqlClient",
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\C university\5sem\autoTest\Calculator\Calculator\TestPriorityDB.mdf;Integrated Security=True",
            "PriorityData",
            DataAccessMethod.Sequential)]
        public void Test_GetPriority_FromDB()
        {
            // Arrange
            string op = Convert.ToString(TestContext.DataRow["Operator"]);
            int expected = Convert.ToInt32(TestContext.DataRow["Expected"]);

            // Створюємо об'єкт PrivateType для доступу до приватних методів класу
            PrivateType target = new PrivateType(typeof(AnalaizerClass));

            // Act
            byte actual = (byte)target.InvokeStatic("GetPriority", op);

            // Assert
            Assert.AreEqual((byte)expected, actual, $"Невірний пріоритет для оператора '{op}'");
        }
        
    }
}
