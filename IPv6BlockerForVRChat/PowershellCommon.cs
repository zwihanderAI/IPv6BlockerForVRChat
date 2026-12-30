using IPv6BlockerForVRChat.Properties;
using System.Diagnostics;
using System.Text;

namespace IPv6BlockerForVRChat
{
    internal class PowershellCommon
    {
        private const string RuleNameYtdlp = "IPv6BlockerForVRChat_ytdlp";
        private const string RuleNameVrChat = "IPv6BlockerForVRChat_VRChat_All";
        private const string RuleNameVrChatYoutubeOnly = "IPv6BlockerForVRChat_VRChat_YoutubeOnly";
        /// <summary>
        /// yt-dlp の IPv6 ブロック規則が存在するかを表示名で確認する。
        /// </summary>
        public static bool FindRuleYtdlpBlock()
        {
            Debug.WriteLine("Find FirewallRule ytdlp block");
            var result = ExecutePowerShellCommand($@"Get-NetFirewallRule -DisplayName ""{RuleNameYtdlp}""");
            return !string.IsNullOrEmpty(result);
        }

        /// <summary>
        /// yt-dlp から 2000::/3 への送信を全プロファイルで遮断する規則を作成する。
        /// </summary>
        public static void CreateRuleYtdlpBlock()
        {
            Debug.WriteLine("Create FirewallRule ytdlp block");
            ExecutePowerShellCommand($@"New-NetFirewallRule -DisplayName ""{RuleNameYtdlp}"" -Program ""{Settings.Default.ytdlp_path}"" -Direction Outbound -Action Block -RemoteAddress ""2000::/3"" -Profile Any -Protocol Any -Enabled True");
        }

        /// <summary>
        /// yt-dlp の IPv6 ブロック規則を削除する。
        /// </summary>
        public static void RemoveRuleYtdlpBlock()
        {
            Debug.WriteLine("Remove FirewallRule ytdlp block");
            ExecutePowerShellCommand($@"Remove-NetFirewallRule -DisplayName ""{RuleNameYtdlp}""");
        }

        /// <summary>
        /// VRChat 本体の IPv6 ブロック規則が存在するかを表示名で確認する。
        /// </summary>
        public static bool FindRuleVrChatBlock()
        {
            Debug.WriteLine("Find FirewallRule VRChat block");
            var result = ExecutePowerShellCommand($@"Get-NetFirewallRule -DisplayName ""{RuleNameVrChat}""");
            return !string.IsNullOrEmpty(result);
        }

        /// <summary>
        /// VRChat 本体から 2000::/3 への送信を全プロファイルで遮断する規則を作成する。
        /// </summary>
        public static void CreateRuleVrChatBlock()
        {
            Debug.WriteLine("Create FirewallRule VRChat block");
            ExecutePowerShellCommand($@"New-NetFirewallRule -DisplayName ""{RuleNameVrChat}"" -Program ""{Settings.Default.vrcexe_path}"" -Direction Outbound -Action Block -RemoteAddress ""2000::/3"" -Profile Any -Protocol Any -Enabled True");
        }

        /// <summary>
        /// VRChat 本体の IPv6 ブロック規則を削除する。
        /// </summary>
        public static void RemoveRuleVrChatBlock()
        {
            Debug.WriteLine("Remove FirewallRule VRChat block");
            ExecutePowerShellCommand($@"Remove-NetFirewallRule -DisplayName ""{RuleNameVrChat}""");
        }

        /// <summary>
        /// VRChat 本体の YouTube 向け規則の存在を確認する。
        /// </summary>
        public static bool FindRuleVrChatBlockYoutubeOnly()
        {
            Debug.WriteLine("Find FirewallRule VRChat block YouTubeOnly");
            var result = ExecutePowerShellCommand($@"Get-NetFirewallRule -DisplayName ""{RuleNameVrChatYoutubeOnly}""");
            return !string.IsNullOrEmpty(result);
        }

        /// <summary>
        /// VRChat.exe から goog.json の IPv6 範囲への送信を全プロファイルで遮断する。
        /// </summary>
        public static void CreateRuleVrChatBlockYoutubeOnly(string[] ranges)
        {
            Debug.WriteLine("Create FirewallRule VRChat block YouTubeOnly");

            var remoteAddresses = "'" + string.Join("','", ranges) + "'";
            ExecutePowerShellCommand($@"New-NetFirewallRule -DisplayName ""{RuleNameVrChatYoutubeOnly}"" -Program ""{Settings.Default.vrcexe_path}"" -Direction Outbound -Action Block -RemoteAddress {remoteAddresses} -Profile Any -Protocol Any -Enabled True");
        }

        /// <summary>
        /// VRChat 本体の YouTube 向け規則を削除する。
        /// </summary>
        public static void RemoveRuleVrChatBlockYoutubeOnly()
        {
            Debug.WriteLine("Remove FirewallRule VRChat block YouTubeOnly");
            ExecutePowerShellCommand($@"Remove-NetFirewallRule -DisplayName ""{RuleNameVrChatYoutubeOnly}""");
        }

        /// <summary>
        /// PowerShell コマンドを UTF-16LE の Base64 に変換して非表示で実行し、標準出力を返す。throwOnError が true の場合は終了コードが 0 以外なら例外を送出する。
        /// </summary>
        private static string ExecutePowerShellCommand(string psCommandWithArgs, bool throwOnError = false)
        {
            var encodedCommand = Convert.ToBase64String(Encoding.Unicode.GetBytes(psCommandWithArgs));
            var psInfo = new ProcessStartInfo();

            psInfo.FileName = @"PowerShell.exe";
            psInfo.CreateNoWindow = true;
            psInfo.WindowStyle = ProcessWindowStyle.Hidden;
            psInfo.UseShellExecute = false;
            psInfo.ArgumentList.Add("-NoProfile");
            psInfo.ArgumentList.Add("-NonInteractive");
            psInfo.ArgumentList.Add("-EncodedCommand");
            psInfo.ArgumentList.Add(encodedCommand);
            psInfo.RedirectStandardOutput = true; // 標準出力をリダイレクト
            psInfo.RedirectStandardError = true;  // 標準エラー出力をリダイレクト

            using var p = Process.Start(psInfo)
                ?? throw new InvalidOperationException("PowerShellを起動できませんでした");
            var errorTask = p.StandardError.ReadToEndAsync();
            var Result = p.StandardOutput.ReadToEnd();   // 標準出力の読み取り
            p.WaitForExit();
            var error = errorTask.GetAwaiter().GetResult();
            if (throwOnError && p.ExitCode != 0)
            {
                throw new InvalidOperationException(error.Trim());
            }
            return Result;
        }
    }
}
