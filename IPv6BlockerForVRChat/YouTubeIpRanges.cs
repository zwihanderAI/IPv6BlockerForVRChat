using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using Newtonsoft.Json.Linq;
using RestSharp;

namespace IPv6BlockerForVRChat
{
    internal static class YouTubeIpRanges
    {
        private static readonly RestClient Client = new RestClient(new RestClientOptions("https://www.gstatic.com")
        {
            Timeout = TimeSpan.FromSeconds(20)
        });

        /// <summary>
        /// YouTube 向け規則に使用する IPv6 範囲を goog.json から取得する。
        /// </summary>
        internal static async Task<string[]> DownloadAsync()
        {
            var request = new RestRequest("ipranges/goog.json");
            var response = await Client.ExecuteGetAsync(request);
            if (!response.IsSuccessful || string.IsNullOrWhiteSpace(response.Content))
            {
                throw new HttpRequestException($"goog.json を取得できませんでした。({response.ResponseStatus}, {response.StatusCode})",
                    response.ErrorException);
            }
            var ranges = Parse(response.Content);
            return ranges;
        }

        /// <summary>
        /// IPv6 プレフィックスを検証して重複を除き、空の一覧や不正な範囲は拒否する。
        /// </summary>
        internal static string[] Parse(string json)
        {
            var root = JObject.Parse(json);
            if (root["prefixes"] is not JArray prefixes)
            {
                throw new InvalidDataException("goog.json の形式が不正です。");
            }

            var ranges = new HashSet<string>();
            foreach (var entry in prefixes)
            {
                if (entry is not JObject item)
                {
                    throw new InvalidDataException("goog.json のアドレス情報が不正です。");
                }
                if (!item.TryGetValue("ipv6Prefix", out var prefix))
                {
                    continue;
                }
                if (prefix.Type != JTokenType.String || !IPNetwork.TryParse(prefix.Value<string>(), out var network)
                    || network.BaseAddress.AddressFamily != AddressFamily.InterNetworkV6
                    || network.PrefixLength <= 3 || network.BaseAddress.ScopeId != 0)
                {
                    throw new InvalidDataException("goog.json に不正な IPv6 範囲が含まれています。");
                }
                ranges.Add(network.ToString());
            }
            if (ranges.Count == 0)
            {
                throw new InvalidDataException("goog.json に IPv6 範囲がありません。");
            }

            var result = ranges.ToArray();
            return result;
        }
    }
}
