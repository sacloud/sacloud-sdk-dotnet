using Sacloud.Sdk.Shared.Profiles;
using YamlDotNet.Core;

namespace Sacloud.Sdk.Shared.Tests.Profiles
{
    /// <summary>
    /// プロファイルの読み込みテストです。
    /// </summary>
    public class ProfileStoreTests
    {
        /// <summary>
        /// 保存済みプロファイルを読み込んで設定値を復元できることを確認します。
        /// </summary>
        [Fact]
        public void Read_LoadsProfileValues()
        {
            var directory = CreateTemporaryDirectory();
            try
            {
                var store = new ProfileStore(directory);
                WriteProfile(
                    directory,
                    "production",
                    "version: 1\ncredentials:\n  access_token: token\n");

                var result = store.Read("production");

                Assert.Equal("production", result.Name);
                Assert.Equal("token", result.Attributes["AccessToken"].GetString());
                Assert.Equal(
                    Path.Combine(directory, "production", "config.yaml"),
                    result.ConfigurationFilePath);
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        /// <summary>
        /// config.ymlのみのプロファイルを一覧に含めないことを確認します。
        /// </summary>
        [Fact]
        public void List_IgnoresProfilesWithConfigYmlOnly()
        {
            var directory = CreateTemporaryDirectory();
            try
            {
                var profileDirectory = Path.Combine(directory, "legacy");
                Directory.CreateDirectory(profileDirectory);
                File.WriteAllText(Path.Combine(profileDirectory, "config.yml"), "version: 1\n");

                var result = new ProfileStore(directory).List();

                Assert.Empty(result);
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        /// <summary>
        /// config.ymlのみのプロファイルを読み込めないことを確認します。
        /// </summary>
        [Fact]
        public void Read_RejectsConfigYmlOnly()
        {
            var directory = CreateTemporaryDirectory();
            try
            {
                var profileDirectory = Path.Combine(directory, "legacy");
                Directory.CreateDirectory(profileDirectory);
                File.WriteAllText(Path.Combine(profileDirectory, "config.yml"), "version: 1\n");

                var store = new ProfileStore(directory);

                var exception = Assert.Throws<FileNotFoundException>(() => store.Read("legacy"));

                Assert.Equal(Path.Combine(directory, "legacy", "config.yaml"), exception.FileName);
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        /// <summary>
        /// 保存済みプロファイルを名前順で取得できることを確認します。
        /// </summary>
        [Fact]
        public void List_ReturnsExistingProfilesInStableOrder()
        {
            var directory = CreateTemporaryDirectory();
            try
            {
                var store = new ProfileStore(directory);
                WriteProfile(directory, "zeta", "version: 1\n");
                WriteProfile(directory, "alpha", "version: 1\n");

                var result = store.List();

                Assert.Equal(new[] { "alpha", "zeta" }, result);
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        /// <summary>
        /// currentファイルから現在のプロファイル名を読み込めることを確認します。
        /// </summary>
        [Fact]
        public void GetCurrentName_ReadsCurrentProfile()
        {
            var directory = CreateTemporaryDirectory();
            try
            {
                var store = new ProfileStore(directory);
                File.WriteAllText(Path.Combine(directory, "current"), "production");

                Assert.Equal("production", store.GetCurrentName());
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        /// <summary>
        /// 壊れたYAMLを読み込んだ場合に例外が発生することを確認します。
        /// </summary>
        [Fact]
        public void Read_ThrowsForMalformedYaml()
        {
            var directory = CreateTemporaryDirectory();
            try
            {
                var profileDirectory = Path.Combine(directory, "broken");
                Directory.CreateDirectory(profileDirectory);
                File.WriteAllText(Path.Combine(profileDirectory, "config.yaml"), "credentials: [");

                var store = new ProfileStore(directory);

                Assert.ThrowsAny<YamlException>(() => store.Read("broken"));
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        /// <summary>
        /// 最新YAML形式のプロファイルを読み込めることを確認します。
        /// </summary>
        [Fact]
        public void Read_UsesYamlProfile()
        {
            var directory = CreateTemporaryDirectory();
            try
            {
                var profileDirectory = Path.Combine(directory, "production");
                Directory.CreateDirectory(profileDirectory);
                File.WriteAllText(
                    Path.Combine(profileDirectory, "config.yaml"),
                    "version: 1\n" +
                    "credentials:\n" +
                    "  access_token: token\n" +
                    "  private_key: |\n" +
                    "    -----BEGIN RSA PRIVATE KEY-----\n" +
                    "    key\n" +
                    "    -----END RSA PRIVATE KEY-----\n" +
                    "endpoints:\n" +
                    "  iam: https://example.com/api\n");

                var result = new ProfileStore(directory).Read("production");

                Assert.Equal("token", result.Attributes["AccessToken"].GetString());
                Assert.Contains("BEGIN RSA PRIVATE KEY", result.Attributes["PrivateKey"].GetString());
                Assert.Equal("https://example.com/api", result.Attributes["Endpoints"].GetProperty("iam").GetString());
                Assert.EndsWith(Path.Combine("production", "config.yaml"), result.ConfigurationFilePath);
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        /// <summary>
        /// パストラバーサルに使用できるプロファイル名を拒否することを確認します。
        /// </summary>
        [Theory]
        [InlineData("..")]
        [InlineData("../outside")]
        [InlineData("nested/name")]
        public void Read_RejectsInvalidProfileName(string name)
        {
            var directory = CreateTemporaryDirectory();
            try
            {
                var store = new ProfileStore(directory);

                Assert.Throws<ArgumentException>(() => store.Read(name));
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        /// <summary>
        /// プロファイルディレクトリが空白の場合に例外をスローすることを確認します。
        /// </summary>
        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public void Constructor_RejectsBlankDirectoryPath(string directoryPath)
        {
            var exception = Assert.Throws<ArgumentException>(() => new ProfileStore(directoryPath));

            Assert.Equal("directoryPath", exception.ParamName);
        }

        /// <summary>
        /// ディレクトリが存在しない場合に空のプロファイル一覧を返すことを確認します。
        /// </summary>
        [Fact]
        public void List_ReturnsEmpty_WhenDirectoryDoesNotExist()
        {
            var directory = Path.Combine(Path.GetTempPath(), $"sacloud-missing-{Path.GetRandomFileName()}");
            var store = new ProfileStore(directory);

            var result = store.List();

            Assert.Empty(result);
        }

        /// <summary>
        /// ルートがYAMLオブジェクトでない設定を拒否することを確認します。
        /// </summary>
        [Fact]
        public void Read_RejectsNonObjectYamlRoot()
        {
            var directory = CreateTemporaryDirectory();
            try
            {
                var profileDirectory = Path.Combine(directory, "broken");
                Directory.CreateDirectory(profileDirectory);
                File.WriteAllText(Path.Combine(profileDirectory, "config.yaml"), "- item\n");

                var store = new ProfileStore(directory);
                var exception = Assert.Throws<InvalidDataException>(() => store.Read("broken"));

                Assert.Equal("プロファイル設定はYAMLオブジェクトである必要があります。", exception.Message);
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        /// <summary>
        /// credentialsがYAMLオブジェクトでない設定を拒否することを確認します。
        /// </summary>
        [Fact]
        public void Read_RejectsNonObjectCredentials()
        {
            var directory = CreateTemporaryDirectory();
            try
            {
                var profileDirectory = Path.Combine(directory, "broken");
                Directory.CreateDirectory(profileDirectory);
                File.WriteAllText(Path.Combine(profileDirectory, "config.yaml"), "version: 1\ncredentials: []\n");

                var store = new ProfileStore(directory);
                var exception = Assert.Throws<InvalidDataException>(() => store.Read("broken"));

                Assert.Equal("credentialsはYAMLオブジェクトである必要があります。", exception.Message);
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        /// <summary>
        /// endpointsがYAMLオブジェクトでない設定を拒否することを確認します。
        /// </summary>
        [Fact]
        public void Read_RejectsNonObjectEndpoints()
        {
            var directory = CreateTemporaryDirectory();
            try
            {
                var profileDirectory = Path.Combine(directory, "broken");
                Directory.CreateDirectory(profileDirectory);
                File.WriteAllText(Path.Combine(profileDirectory, "config.yaml"), "version: 1\ncredentials:\n  access_token: token\nendpoints: []\n");

                var store = new ProfileStore(directory);
                var exception = Assert.Throws<InvalidDataException>(() => store.Read("broken"));

                Assert.Equal("endpointsはYAMLオブジェクトである必要があります。", exception.Message);
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        /// <summary>
        /// プロファイル設定値が文字列でない場合に例外をスローすることを確認します。
        /// </summary>
        [Fact]
        public void Read_RejectsNonScalarProfileValue()
        {
            var directory = CreateTemporaryDirectory();
            try
            {
                var profileDirectory = Path.Combine(directory, "broken");
                Directory.CreateDirectory(profileDirectory);
                File.WriteAllText(
                    Path.Combine(profileDirectory, "config.yaml"),
                    "version: 1\n" +
                    "credentials:\n" +
                    "  access_token:\n" +
                    "    nested: value\n");

                var store = new ProfileStore(directory);
                var exception = Assert.Throws<InvalidDataException>(() => store.Read("broken"));

                Assert.Equal("プロファイル設定の値は文字列である必要があります。", exception.Message);
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        private static void WriteProfile(string directory, string name, string yaml)
        {
            var profileDirectory = Path.Combine(directory, name);
            Directory.CreateDirectory(profileDirectory);
            File.WriteAllText(Path.Combine(profileDirectory, "config.yaml"), yaml);
        }

        /// <summary>
        /// テスト用の一時ディレクトリを作成します。
        /// </summary>
        private static string CreateTemporaryDirectory()
        {
            var directory = Path.Combine(Path.GetTempPath(), $"sacloud-profile-{Path.GetRandomFileName()}");
            Directory.CreateDirectory(directory);
            return directory;
        }
    }
}