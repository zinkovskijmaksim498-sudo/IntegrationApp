using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IntegrationApp.Tests
{
    [TestClass]
    public class IntegratorTests
    {
        private static readonly IIntegrator[] All = { new RectangleIntegrator(), new TrapezoidIntegrator(), new SimpsonIntegrator() };

        [TestMethod]
        public void KnownIntegrals()
        {
            foreach (var integrator in All)
            {
                Assert.AreEqual(0.5, integrator.Integrate(x => x, 0, 1, 100), 1e-9);
                Assert.AreEqual(2, integrator.Integrate(Math.Sin, 0, Math.PI, 1000), 1e-5);
                Assert.AreEqual(-2, integrator.Integrate(Math.Sin, Math.PI, 0, 1000), 1e-5);
            }
        }

        [TestMethod]
        public void ErrorDecreasesWhenStepsDouble()
        {
            foreach (var integrator in All)
                Assert.IsTrue(Math.Abs(integrator.Integrate(Math.Sin, 0, Math.PI, 20) - 2)
                            < Math.Abs(integrator.Integrate(Math.Sin, 0, Math.PI, 10) - 2));
        }

        [TestMethod]
        public void InvalidIntervalsAreRejected()
        {
            Assert.ThrowsException<ArgumentException>(() => new SimpsonIntegrator().Integrate(Math.Sin, 0, 1, 3));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new TrapezoidIntegrator().Integrate(Math.Sin, 0, 1, 0));
        }

        [TestMethod]
        public void OddNShowsMessageInTable()
        {
            var vm = new IntegrationApp.MainViewModel { N = "11" };
            vm.CalculateCommand.Execute(null);
            Assert.AreEqual(3, vm.Results!.Count);
            StringAssert.Contains(vm.Results[2].Value, "парним");
        }
    }

}
