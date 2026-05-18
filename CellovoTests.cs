using Microsoft.VisualStudio.TestTools.UnitTesting;
using celloveszetCLI_13A;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace celloveszetCLI_13A.Tests
{
    [TestClass()]
    public class CellovoTests
    {
        [TestMethod()]
        [DataRow(22, 29, 12, 23, 29)]
        [DataRow(16, 45, 87, 33, 87)]
        [DataRow(96, 49, 67, 45, 96)]
        [DataRow(44, 3, 12, 77, 77)]
        public void LegnagyobbTest(int elso, int masodik, int harmadik, int negyedik, int elvart)
        {
            Cellovo teszt = new Cellovo($"Teszt;{elso};{masodik};{harmadik};{negyedik}");
            int aktualis = teszt.Legnagyobb();
            Assert.AreEqual(elvart,aktualis);
        }
    }
}