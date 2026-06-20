using NUnit.Framework;

namespace KidzDev.Unity.GoogleSheetImporter.Editor.Tests
{
    public sealed class TypeResolverTests
    {
        [Test]
        public void Resolve_FindsTypeByFullName()
        {
            var type = TypeResolver.Resolve("KidzDev.Unity.GoogleSheetImporter.Editor.Tests.TestRow");
            Assert.AreEqual(typeof(TestRow), type);
        }

        [Test]
        public void Resolve_UnknownTypeReturnsNull()
        {
            Assert.IsNull(TypeResolver.Resolve("Some.Namespace.ThatDoesNotExist"));
        }

        [Test]
        public void Resolve_NullOrEmptyReturnsNull()
        {
            Assert.IsNull(TypeResolver.Resolve(null));
            Assert.IsNull(TypeResolver.Resolve(""));
            Assert.IsNull(TypeResolver.Resolve("   "));
        }
    }
}
