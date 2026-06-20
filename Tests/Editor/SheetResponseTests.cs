using NUnit.Framework;

namespace KidzDev.Unity.GoogleSheetImporter.Editor.Tests
{
    public sealed class SheetResponseTests
    {
        [Test]
        public void Parse_ReadsRangeAndValues()
        {
            const string json = @"{
                ""range"": ""Sheet1!A1:B2"",
                ""majorDimension"": ""ROWS"",
                ""values"": [ [""h1"",""h2""], [""a"",""b""] ]
            }";

            var response = SheetResponse.Parse(json);

            Assert.AreEqual("Sheet1!A1:B2", response.Range);
            Assert.AreEqual(2, response.Values.Count);
            Assert.AreEqual("h2", response.Values[0][1]);
            Assert.AreEqual("a", response.Values[1][0]);
        }

        [Test]
        public void Parse_MissingValuesLeavesValuesNull()
        {
            var response = SheetResponse.Parse(@"{ ""range"": ""Sheet1!A1"" }");

            Assert.IsNull(response.Values);
        }

        [Test]
        public void Parse_RaggedRowsPreserveCellCounts()
        {
            const string json = @"{ ""values"": [ [""a"",""b"",""c""], [""x""] ] }";

            var response = SheetResponse.Parse(json);

            Assert.AreEqual(3, response.Values[0].Count);
            Assert.AreEqual(1, response.Values[1].Count);
        }
    }
}
