using System.Collections.Generic;
using System.Text.Json;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    sealed class SheetResponse
    {
        public string Range  { get; private set; }
        public List<List<string>> Values { get; private set; }

        public static SheetResponse Parse(string json)
        {
            var response = new SheetResponse();

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("range", out var rangeProp))
                response.Range = rangeProp.GetString();

            if (!root.TryGetProperty("values", out var valuesProp))
                return response;

            response.Values = new List<List<string>>();
            foreach (var rowEl in valuesProp.EnumerateArray())
            {
                var cells = new List<string>();
                foreach (var cellEl in rowEl.EnumerateArray())
                    cells.Add(cellEl.GetString() ?? string.Empty);
                response.Values.Add(cells);
            }

            return response;
        }
    }
}
