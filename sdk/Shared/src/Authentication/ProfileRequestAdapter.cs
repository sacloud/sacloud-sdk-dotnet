using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using System.Net.Http;

namespace Sacloud.Sdk.Shared.Authentication
{
    /// <summary>
    /// プロファイルの設定（認証情報とエンドポイント）を読み込んだリクエストアダプターを表します。
    /// </summary>
    public sealed class ProfileRequestAdapter : HttpClientRequestAdapter
    {
        internal ProfileRequestAdapter(IAuthenticationProvider authenticationProvider, HttpClient httpClient)
            : base(authenticationProvider, null, null, httpClient, null)
        {
        }
    }
}
