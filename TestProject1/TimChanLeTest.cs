using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    public class TimChanLeTest
    {
        [Test]
        public void Test_SoChan()
        {
            TimChanLe t = new TimChanLe();

            var result = t.KiemTraChan(4);

            Assert.IsTrue(result);
        }

        [Test]
        public void Test_SoLe()
        {
            TimChanLe t = new TimChanLe();

            var result = t.KiemTraChan(5);

            Assert.IsFalse(result);
        }

        [Test]
        public void Test_So0()
        {
            TimChanLe t = new TimChanLe();

            var result = t.KiemTraChan(0);

            Assert.IsTrue(result);
        }

        [Test]
        public void Test_SoAmChan()
        {
            TimChanLe t = new TimChanLe();

            var result = t.KiemTraChan(-2);

            Assert.IsTrue(result);
        }

        [Test]
        public void Test_SoAmLe()
        {
            TimChanLe t = new TimChanLe();

            var result = t.KiemTraChan(-3);

            Assert.IsFalse(result);
        }
    }
}
