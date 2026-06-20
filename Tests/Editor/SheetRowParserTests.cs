using System.Collections.Generic;
using NUnit.Framework;

namespace KidzDev.Unity.GoogleSheetImporter.Editor.Tests
{
    public sealed class SheetRowParserTests
    {
        static List<TestRow> ParseRows(string json)
        {
            var response = SheetResponse.Parse(json);
            var parsed = SheetRowParser.Parse(typeof(TestRow), response);
            var rows = new List<TestRow>(parsed.Count);
            foreach (var o in parsed) rows.Add((TestRow)o);
            return rows;
        }

        [Test]
        public void Parse_MapsAllSupportedFieldTypes()
        {
            const string json = @"{
                ""range"": ""Sheet1!A1:H2"",
                ""values"": [
                    [""key"",""displayName"",""value"",""multiplier"",""isEnabled"",""tags"",""levels"",""Timestamp""],
                    [""a"",""Alpha"",""5"",""1.5"",""true"",""[x,y,z]"",""[1,2,3]"",""2026-01-01""]
                ]
            }";

            var rows = ParseRows(json);

            Assert.AreEqual(1, rows.Count);
            var r = rows[0];
            Assert.AreEqual("a", r.key);
            Assert.AreEqual("Alpha", r.displayName);
            Assert.AreEqual(5, r.value);
            Assert.AreEqual(1.5f, r.multiplier);
            Assert.IsTrue(r.isEnabled);
            CollectionAssert.AreEqual(new[] { "x", "y", "z" }, r.tags);
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, r.levels);
        }

        [Test]
        public void Parse_BoolAcceptsYesAndOneAndRejectsOthers()
        {
            const string json = @"{
                ""values"": [
                    [""isEnabled""],
                    [""yes""],
                    [""1""],
                    [""no""],
                    [""""]
                ]
            }";

            var rows = ParseRows(json);

            Assert.AreEqual(4, rows.Count);
            Assert.IsTrue(rows[0].isEnabled,  "yes -> true");
            Assert.IsTrue(rows[1].isEnabled,  "1 -> true");
            Assert.IsFalse(rows[2].isEnabled, "no -> false");
            Assert.IsFalse(rows[3].isEnabled, "empty -> false");
        }

        [Test]
        public void Parse_FloatUsesInvariantCulture()
        {
            const string json = @"{ ""values"": [ [""multiplier""], [""3.25""] ] }";

            var rows = ParseRows(json);

            Assert.AreEqual(3.25f, rows[0].multiplier);
        }

        [Test]
        public void Parse_ShortRowFillsDefaults()
        {
            // Second data row is missing the trailing 'value' cell.
            const string json = @"{
                ""values"": [
                    [""key"",""value""],
                    [""a"",""7""],
                    [""b""]
                ]
            }";

            var rows = ParseRows(json);

            Assert.AreEqual(2, rows.Count);
            Assert.AreEqual(7, rows[0].value);
            Assert.AreEqual("b", rows[1].key);
            Assert.AreEqual(0, rows[1].value);
        }

        [Test]
        public void Parse_HeaderOnlyReturnsEmpty()
        {
            const string json = @"{ ""values"": [ [""key"",""value""] ] }";

            Assert.IsEmpty(ParseRows(json));
        }

        [Test]
        public void Parse_NoValuesReturnsEmpty()
        {
            const string json = @"{ ""range"": ""Sheet1!A1"" }";

            Assert.IsEmpty(ParseRows(json));
        }
    }
}
