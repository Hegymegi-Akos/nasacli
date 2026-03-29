using Microsoft.VisualStudio.TestTools.UnitTesting;
using NASACLI;

namespace NASACLI.Tests
{
    [TestClass]
    public class KuldetesTests
    {
        [DataTestMethod]
        [DataRow(2.0, 15000, "Magas")]
        [DataRow(2.0, 10000, "Közepes")]
        [DataRow(1.0, 15000, "Közepes")]
        [DataRow(1.0, 10000, "Alacsony")]
        public void KockazatiSzint_DataTests(double koltseg, double hasznosTeher, string expected)
        {
            var sor = $"T;2024;C;0;Igen;L;{koltseg};{hasznosTeher}";
            var k = new Kuldetes(sor);
            Assert.AreEqual(expected, k.KockazatiSzint());
        }
    }
}