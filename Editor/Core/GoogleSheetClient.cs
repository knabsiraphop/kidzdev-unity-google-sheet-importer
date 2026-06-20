using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    static class GoogleSheetClient
    {
        const string BaseUrl = "https://sheets.googleapis.com/v4/spreadsheets/";

        public static async Task<SheetResponse> FetchAsync(
            string sheetId, string sheetName, string apiKey, CancellationToken ct = default)
        {
            var url = $"{BaseUrl}{sheetId}/values/{UnityWebRequest.EscapeURL(sheetName)}?key={apiKey}";

            using var request = UnityWebRequest.Get(url);
            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

            using (ct.Register(() => tcs.TrySetCanceled()))
            {
                var op = request.SendWebRequest();
                op.completed += _ => tcs.TrySetResult(true);
                await tcs.Task;
            }

            ct.ThrowIfCancellationRequested();

            if (request.result != UnityWebRequest.Result.Success)
                throw new InvalidOperationException($"[{sheetName}] {request.error}");

            return SheetResponse.Parse(request.downloadHandler.text);
        }
    }
}
