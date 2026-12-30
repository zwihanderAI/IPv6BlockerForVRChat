using Microsoft.Win32;
using System.Security;
using System.Text.RegularExpressions;

namespace IPv6BlockerForVRChat
{
    internal static class VrChatPaths
    {
        /// <summary>
        /// Steam ライブラリから VRChat.exe を探し、ドライブレターを大文字にした絶対パスを返す。
        /// </summary>
        internal static string? FindVrChat()
        {
            string? result = null;
            string?[] steamRoots =
            [
                ReadSteamPath(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath"),
                ReadSteamPath(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam")
            ];

            foreach (var root in steamRoots.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (root is null || !Path.IsPathFullyQualified(root))
                {
                    continue;
                }

                foreach (var library in GetSteamLibraries(root))
                {
                    var path = Path.Combine(library, "steamapps", "common", "VRChat", "VRChat.exe");
                    if (File.Exists(path))
                    {
                        //result = UppercaseDriveLetter(Path.GetFullPath(path));
                        result = char.ToUpperInvariant(Path.GetFullPath(path)[0]) + Path.GetFullPath(path).Substring(1);
                        return result;
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// パスにドライブレターがあれば大文字にする。
        /// </summary>
        internal static string UppercaseDriveLetter(string path)
        {
            var index = 0;
            if (path.StartsWith(@"\\?\", StringComparison.Ordinal) ||
                path.StartsWith(@"\\.\", StringComparison.Ordinal))
            {
                index = 4;
            }

            var result = path;
            if (path.Length > index + 1 && path[index + 1] == ':' && path[index] is >= 'a' and <= 'z')
            {
                result = path[..index] + char.ToUpperInvariant(path[index]) + path[(index + 1)..];
            }
            return result;
        }

        /// <summary>
        /// LocalLow 配下の VRChat の Tools フォルダーに yt-dlp.exe があれば、そのパスを返す。
        /// </summary>
        internal static string? FindYtDlp()
        {
            var path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + @"Low\VRChat\VRChat\Tools\yt-dlp.exe";
            string? result = null;
            if (File.Exists(path))
            {
                result = path;
            }
            return result;
        }

        /// <summary>
        /// 指定されたレジストリ値から Steam のインストールパスを読み取る。
        /// </summary>
        private static string? ReadSteamPath(string key, string valueName)
        {
            string? result;
            try
            {
                result = Registry.GetValue(key, valueName, null) as string;
            }
            catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
            {
                result = null;
            }
            return result;
        }

        /// <summary>
        /// Steam のインストール先と libraryfolders.vdf に記載されたライブラリの絶対パスを列挙する。
        /// </summary>
        private static IEnumerable<string> GetSteamLibraries(string root)
        {
            yield return root;

            string contents;
            try
            {
                contents = File.ReadAllText(Path.Combine(root, "steamapps", "libraryfolders.vdf"));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                yield break;
            }

            foreach (Match match in Regex.Matches(contents, "(?m)^\\s*\"path\"[ \\t]+\"([^\"\\r\\n]+)\""))
            {
                var path = match.Groups[1].Value.Replace(@"\\", @"\");
                if (Path.IsPathFullyQualified(path))
                {
                    yield return path;
                }
            }
        }
    }
}
