using NUnit.Framework;

namespace KidzDev.Unity.GoogleSheetImporter.Editor.Tests
{
    public sealed class DeriveRowTypeTests
    {
        [Test]
        public void DeriveRowType_FromListField()
        {
            Assert.AreEqual(typeof(TestRow), ScriptableObjectSheetWriter.DeriveRowType(typeof(GoodTable)));
        }

        [Test]
        public void DeriveRowType_FromArrayField()
        {
            Assert.AreEqual(typeof(TestRow), ScriptableObjectSheetWriter.DeriveRowType(typeof(ArrayTable)));
        }

        [Test]
        public void DeriveRowType_SkipsPrimitiveCollections()
        {
            Assert.AreEqual(typeof(TestRow), ScriptableObjectSheetWriter.DeriveRowType(typeof(PrimitiveBeforeTable)));
        }

        [Test]
        public void DeriveRowType_ReturnsNullWhenNoComplexCollection()
        {
            Assert.IsNull(ScriptableObjectSheetWriter.DeriveRowType(typeof(NoCollectionTable)));
        }
    }
}
