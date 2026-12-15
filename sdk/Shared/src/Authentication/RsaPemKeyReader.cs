using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using System;
using System.IO;

namespace Sacloud.Sdk.Shared.Authentication
{
    /// <summary>
    /// PEM形式のRSA秘密鍵を読み込む共通処理を提供します。
    /// </summary>
    internal static class RsaPemKeyReader
    {
        /// <summary>
        /// PEM形式のRSA秘密鍵を読み込みます。
        /// </summary>
        /// <param name="pem">RSA秘密鍵PEM</param>
        /// <returns>RSA秘密鍵パラメーター</returns>
        /// <exception cref="InvalidOperationException">PEMからRSA秘密鍵を読み込めなかった場合</exception>
        internal static RsaPrivateCrtKeyParameters ReadPrivateKey(string pem)
        {
            using (var reader = new StringReader(pem))
            {
                // 秘密鍵を読み込むためのPEMリーダーを作成
                var pemReader = new PemReader(reader);

                // PEMからオブジェクトを読み込む
                var objectValue = pemReader.ReadObject();

                // 読み込んだオブジェクトをKeyPairとして扱えるか確認
                var keyPair = objectValue as AsymmetricCipherKeyPair;

                // 読み込んだオブジェクトを秘密鍵として扱えるか確認
                var privateKey = objectValue as RsaPrivateCrtKeyParameters;
                
                // KeyPairから秘密鍵を取得できるか確認
                if (keyPair != null)
                {
                    privateKey = keyPair.Private as RsaPrivateCrtKeyParameters;
                }

                // 秘密鍵が取得できなければ例外をスロー
                if (privateKey == null)
                {
                    throw new InvalidDataException("指定されたPEMには、対応する形式のRSA秘密鍵が含まれていません。");
                }

                return privateKey;
            }
        }
    }
}
