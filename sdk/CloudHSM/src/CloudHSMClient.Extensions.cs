using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Microsoft.Kiota.Abstractions;

namespace Sacloud.Sdk.CloudHSM
{
    public partial class CloudHSMClient
    {
        /// <summary>
        /// サクラクラウドのゾーンを表します。
        /// </summary>
        public enum SakuraCloudZone
        {
            /// <summary>
            /// 石狩第1ゾーン
            /// </summary>
            Is1a,
            /// <summary>
            /// 石狩第2ゾーン
            /// </summary>
            Is1b,
            /// <summary>
            /// 石狩第3ゾーン
            /// </summary>
            Is1c,
            /// <summary>
            /// 東京第1ゾーン
            /// </summary>
            Tk1a,
            /// <summary>
            /// 東京第2ゾーン
            /// </summary>
            Tk1b
        }

        /// <summary>
        /// 設定とロジックを分離するため、ゾーンごとのAPIエンドポイントURLを管理する辞書として分離
        /// </summary>
        private static readonly Dictionary<SakuraCloudZone, string> ZoneUrls =
            new Dictionary<SakuraCloudZone, string>
            {
                { SakuraCloudZone.Is1a, "https://secure.sakura.ad.jp/cloud/zone/is1a/api/cloud/1.1" },
                { SakuraCloudZone.Is1b, "https://secure.sakura.ad.jp/cloud/zone/is1b/api/cloud/1.1" },
                { SakuraCloudZone.Is1c, "https://secure.sakura.ad.jp/cloud/zone/is1c/api/cloud/1.1" },
                { SakuraCloudZone.Tk1a, "https://secure.sakura.ad.jp/cloud/zone/tk1a/api/cloud/1.1" },
                { SakuraCloudZone.Tk1b, "https://secure.sakura.ad.jp/cloud/zone/tk1b/api/cloud/1.1" }
            };

        /// <summary>
        /// API 接続先ゾーンを指定して CloudHSMClient を初期化します。
        /// </summary>
        /// <param name="requestAdapter">リクエストアダプター</param>
        /// <param name="zone">API 接続先ゾーン（Is1a、Is1b、Is1c、Tk1a、Tk1b）</param>
        /// <param name="loggerFactory">ロガーの作成に使用するロガーファクトリー（省略可能）</param>
        /// <exception cref="ArgumentNullException">requestAdapter が null の場合</exception>
        /// <exception cref="ArgumentOutOfRangeException">未対応のゾーンが指定された場合</exception>
        public CloudHSMClient(IRequestAdapter requestAdapter, SakuraCloudZone zone, ILoggerFactory loggerFactory = null)
            : this(PrepareAdapter(requestAdapter, zone), loggerFactory)
        {
            PathParameters["baseurl"] = RequestAdapter.BaseUrl;
        }

        /// <summary>
        /// 指定されたゾーンに対応する API エンドポイント URL を取得します。
        /// </summary>
        private static string GetUrlForZone(SakuraCloudZone zone)
        {
            if (ZoneUrls.TryGetValue(zone, out var url))
            {
                return url;
            }

            throw new ArgumentOutOfRangeException(
                nameof(zone),
                zone,
                "サポートされていないゾーンです。サポートされているゾーンは: " + string.Join(", ", ZoneUrls.Keys) + ".");
        }

        /// <summary>
        /// 既存コンストラクターの実行前に引数を検証し、BaseUrl を指定ゾーンに設定します。
        /// </summary>
        private static IRequestAdapter PrepareAdapter(IRequestAdapter requestAdapter, SakuraCloudZone zone)
        {
            if (requestAdapter == null)
            {
                throw new ArgumentNullException(nameof(requestAdapter));
            }

            string url = GetUrlForZone(zone);
            requestAdapter.BaseUrl = url;

            return requestAdapter;
        }
    }
}
