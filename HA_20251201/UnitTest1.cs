namespace HA_20251201
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Email()
        {
            //Assert.Pass();
            StringAssert.Contains("@","pelda@valami.hu");
        }

        [Test]
        public void Alma()
        {
            StringAssert.StartsWith("a", "alma");
        }

        [Test]
        public void Magyar_Telefonszam_Ellenorzo()
        {
            StringAssert.StartsWith("+36", "+36203694812");
        }
    }
}