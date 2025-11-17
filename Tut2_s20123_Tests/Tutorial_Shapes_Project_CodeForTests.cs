using NUnit.Framework;
using Tut2_s20123;

namespace Tut2_s20123_Tests
{
    public class Tests
    {
        private readonly IShape sphere = new Sphere(5);
        private readonly IShape cylinder = new Cylinder(3, 7);
        private readonly IShape rectangle = new Rectangle(4, 8);
        private readonly IShape cube = new Cube(4);

        [Test]
        public void TestSphereCalculateArea()
        {
            // area = 314.159
            Assert.That(sphere.CalculateArea(), Is.EqualTo(314.159).Within(0.001));
        }

        [Test]
        public void TestSphereCalculateVolume()
        {
            // volume = 523.598
            Assert.That(sphere.CalculateVolume(), Is.EqualTo(523.598).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateArea()
        {
            // area = 188.496
            Assert.That(cylinder.CalculateArea(), Is.EqualTo(188.496).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateVolume()
        {
            // volume = 197.920
            Assert.That(cylinder.CalculateVolume(), Is.EqualTo(197.920).Within(0.001));
        }

        [Test]
        public void TestRectangleCalculateArea()
        {
            // area = 32
            Assert.That(rectangle.CalculateArea(), Is.EqualTo(32.0).Within(0.001));
        }

        [Test]
        public void TestRectangleCalculateVolumeIsZero()
        {
            // 2D , volume = 0
            Assert.That(rectangle.CalculateVolume(), Is.EqualTo(0.0).Within(0.0001));
        }

        [Test]
        public void TestCubeCalculateArea()
        {
            // area = 96
            Assert.That(cube.CalculateArea(), Is.EqualTo(96.0).Within(0.001));
        }

        [Test]
        public void TestCubeCalculateVolume()
        {
            // volume = 64
            Assert.That(cube.CalculateVolume(), Is.EqualTo(64.0).Within(0.001));
        }

        // --- edge cases ---

        [Test]
        public void TestCylinderZeroHeightReturnsZeroVolume()
        {
            IShape c = new Cylinder(3, 0);
            // area = 56.548
            Assert.That(c.CalculateArea(), Is.EqualTo(56.548).Within(0.001));

            // volume = 0 when h=0
            Assert.That(c.CalculateVolume(), Is.EqualTo(0.0).Within(0.001));
        }

        [Test]
        public void TestRectangleZeroLengthReturnsZeroArea()
        {
            IShape r = new Rectangle(0, 8);
            // 0*8 = 0
            Assert.That(r.CalculateArea(), Is.EqualTo(0.0).Within(0.0001));
        }

        [Test]
        public void TestCubeZeroSideReturnsZeroAreaAndVolume()
        {
            IShape c = new Cube(0);
            // 6*0*0 = 0
            Assert.That(c.CalculateArea(), Is.EqualTo(0.0).Within(0.0001));

            // 0*0*0 = 0
            Assert.That(c.CalculateVolume(), Is.EqualTo(0.0).Within(0.0001));
        }
    }
}
