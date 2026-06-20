using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine.Networking;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    static class GoogleSheetClient
    {
        const string BaseUrl = "https://sheets.googleapis.com/v4/spreadsheets/";
        const int TimeoutSeconds = 30;

        public static async Task<SheetResponse> FetchAsync(
            string sheetId, string sheetName, string apiKey, CancellationToken ct = default)
        {
            var url = $"{BaseUrl}{sheetId}/values/{UnityWebRequest.EscapeURL(sheetName)}?key={apiKey}";

            using var request = UnityWebRequest.Get(url);
            request.timeout = TimeoutSeconds;
            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

            using (ct.Register(() => tcs.TrySetCanceled()))
            {
                var op = request.SendWebRequest();
                op.completed += _ => tcs.TrySetResult(true);
                await tcs.Task;
            }

            ct.ThrowIfCancellationRequested();

            if (request.result != UnityWebRequest.Result.Success)
            {
                var detail = ExtractApiError(request.downloadHandler?.text) ?? request.error;
                throw new InvalidOperationException($"[{sheetName}] {detail}");
            }

            return SheetResponse.Parse(request.downloadHandler.text);
        }

        /// <summary>
        /// The Sheets API returns a JSON body on failure (<c>{"error":{"message":"…"}}</c>) that is
        /// far more useful than <c>UnityWebRequest.error</c>'s bare status line. Pull it out when present.
        /// </summary>
        static string ExtractApiError(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return null;
            try
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("error", out var error) &&
                    error.TryGetProperty("message", out var message))
                    return message.GetString();
            }
            catch (JsonException)
            {
                // Body wasn't JSON — fall back to UnityWebRequest.error.
            }
            return null;
        }
    }
}
