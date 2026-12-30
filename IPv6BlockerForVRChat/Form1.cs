using IPv6BlockerForVRChat.Properties;
using System.ComponentModel;
using Newtonsoft.Json;

namespace IPv6BlockerForVRChat
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 起動時処理
        private void Form1_Shown(object sender, EventArgs e)
        {
            // IPv6アドレスがシステムへ設定されていない場合はアプリを起動しない
            if (!Common.IsIPv6Enabled())
            {
                MessageBox.Show(this, "IPv6アドレスが設定されていないか、設定を確認できなかったためアプリを終了します", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.Exit();
                return;
            }

            // VRC起動中はアプリを起動しない
            if (Common.IsVRCRunning())
            {
                MessageBox.Show(this, "VRChat起動中はアプリを起動できません。\nVRChatを終了してからアプリを起動してください。", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.Exit();
                return;
            }

            // settingsからVRC本体のパスを取得しテキストボックスへ設定, 未設定の場合は自動取得
            if (string.IsNullOrEmpty(Settings.Default.vrcexe_path))
            {
                var vrcexePath = VrChatPaths.FindVrChat();
                if (vrcexePath is not null)
                {
                    Settings.Default.vrcexe_path = vrcexePath;
                    Settings.Default.Save();

                    textBox_vrcexe.Text = Settings.Default.vrcexe_path;
                }
                else
                {
                    MessageBox.Show(this, "VRChat.exeの場所を自動検出できませんでした。参照ボタンをクリックして手動で指定してください。", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                textBox_vrcexe.Text = Settings.Default.vrcexe_path;
            }

            // settingsからytdlpのパスを取得しテキストボックスへ設定, 未設定の場合は自動取得
            if (string.IsNullOrEmpty(Settings.Default.ytdlp_path))
            {
                var ytdlpPath = VrChatPaths.FindYtDlp();
                if (ytdlpPath is not null)
                {
                    Settings.Default.ytdlp_path = ytdlpPath;
                    Settings.Default.Save();

                    textBox_ytdlp.Text = Settings.Default.ytdlp_path;
                }
                else
                {
                    MessageBox.Show(this, "yt-dlp.exeの場所を自動検出できませんでした。参照ボタンをクリックして手動で指定してください。", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                textBox_ytdlp.Text = Settings.Default.ytdlp_path;
            }

            // ファイアウォール規則の状態を読み込み画面へ反映
            // VRC本体ファイアウォールルール存在確認
            if (PowershellCommon.FindRuleVrChatBlock())
            {
                groupBox_vrcexe.Text = "VRChat本体(IPv6ブロック有効)";
                button_vrc_ipv6_block.Enabled = false;
                button_vrc_ipv6yt_block.Enabled = false;
                button_vrc_ipv6_unblock.Enabled = true;
            }
            else if (PowershellCommon.FindRuleVrChatBlockYoutubeOnly())
            {
                groupBox_vrcexe.Text = "VRChat本体(IPv6ブロック有効・YouTubeのみ)";
                button_vrc_ipv6_block.Enabled = false;
                button_vrc_ipv6yt_block.Enabled = false;
                button_vrc_ipv6_unblock.Enabled = true;
            }
            else
            {
                groupBox_vrcexe.Text = "VRChat本体(IPv6ブロック解除)";
                button_vrc_ipv6_block.Enabled = true;
                button_vrc_ipv6yt_block.Enabled = true;
                button_vrc_ipv6_unblock.Enabled = false;
            }

            //ytdlpファイアウォールルール存在確認
            if (PowershellCommon.FindRuleYtdlpBlock())
            {
                groupBox_ytdlp.Text = "yt-dlp(IPv6ブロック有効)";
                button_ytdlp_ipv6_block.Enabled = false;
                button_ytdlp_ipv6_unblock.Enabled = true;
            }
            else
            {
                groupBox_ytdlp.Text = "yt-dlp(IPv6ブロック解除)";
                button_ytdlp_ipv6_block.Enabled = true;
                button_ytdlp_ipv6_unblock.Enabled = false;
            }
        }

        private void button_vrcexe_path_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "VRChat本体を選択";
                openFileDialog.Filter = "VRChat本体|VRChat.exe";
                openFileDialog.InitialDirectory = @"c:\";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    Settings.Default.vrcexe_path = openFileDialog.FileName;
                    Settings.Default.Save();

                    textBox_vrcexe.Text = Settings.Default.vrcexe_path;
                }
            }
        }

        private void button_ytdlp_path_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "yt-dlpを選択";
                openFileDialog.Filter = "yt-dlp|yt-dlp.exe";
                openFileDialog.InitialDirectory = @"c:\";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    Settings.Default.ytdlp_path = openFileDialog.FileName;
                    Settings.Default.Save();

                    textBox_ytdlp.Text = Settings.Default.ytdlp_path;
                }
            }
        }

        private void button_vrc_ipv6_block_Click(object sender, EventArgs e)
        {
            // VRChat起動時は設定不可
            if (Common.IsVRCRunning())
            {
                MessageBox.Show(this, "VRChat起動中はIPv6ブロック設定を変更できません。\nVRChatを終了してから変更してください。", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PowershellCommon.CreateRuleVrChatBlock();
            if (PowershellCommon.FindRuleVrChatBlock())
            {
                groupBox_vrcexe.Text = "VRChat本体(IPv6ブロック有効)";
                button_vrc_ipv6_block.Enabled = false;
                button_vrc_ipv6yt_block.Enabled = false;
                button_vrc_ipv6_unblock.Enabled = true;

                MessageBox.Show(this, "VRChat本体のIPv6ブロックを有効化しました。", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(this, "VRChat本体のIPv6ブロック設定にてエラーが発生しました。", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button_vrc_ipv6yt_block_Click(object sender, EventArgs e)
        {
            // VRChat起動時は設定不可
            if (Common.IsVRCRunning())
            {
                MessageBox.Show(this, "VRChat起動中はIPv6ブロック設定を変更できません。\nVRChatを終了してから変更してください。", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var ranges = await YouTubeIpRanges.DownloadAsync();

                PowershellCommon.CreateRuleVrChatBlockYoutubeOnly(ranges);

                groupBox_vrcexe.Text = "VRChat本体(IPv6ブロック有効・YouTubeのみ)";
                button_vrc_ipv6_block.Enabled = false;
                button_vrc_ipv6yt_block.Enabled = false;
                button_vrc_ipv6_unblock.Enabled = true;

                MessageBox.Show(this, "VRChat本体のIPv6ブロックを有効化しました。(YouTubeのみ)", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException
                or InvalidDataException or InvalidOperationException or Win32Exception or IOException)
            {
                if (!IsDisposed)
                {
                    MessageBox.Show(this, $"YouTube向けのIPv6ブロック設定に失敗しました。\r\n\r\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button_vrc_ipv6_unblock_Click(object sender, EventArgs e)
        {
            // VRChat起動時は設定不可
            if (Common.IsVRCRunning())
            {
                MessageBox.Show(this, "VRChat起動中はIPv6ブロック設定を変更できません。\nVRChatを終了してから変更してください。", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var hasFullBlock = PowershellCommon.FindRuleVrChatBlock();
                var hasYouTubeBlock = PowershellCommon.FindRuleVrChatBlockYoutubeOnly();

                if (hasFullBlock)
                {
                    PowershellCommon.RemoveRuleVrChatBlock();
                }
                if (hasYouTubeBlock)
                {
                    PowershellCommon.RemoveRuleVrChatBlockYoutubeOnly();
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException or Win32Exception)
            {
                MessageBox.Show(this, $"VRChat本体のIPv6ブロック解除にてエラーが発生しました。\r\n\r\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!PowershellCommon.FindRuleVrChatBlock() && !PowershellCommon.FindRuleVrChatBlockYoutubeOnly())
            {
                groupBox_vrcexe.Text = "VRChat本体(IPv6ブロック解除)";
                button_vrc_ipv6_block.Enabled = true;
                button_vrc_ipv6yt_block.Enabled = true;
                button_vrc_ipv6_unblock.Enabled = false;

                MessageBox.Show(this, "VRChat本体のIPv6ブロックを解除しました。", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(this, "VRChat本体のIPv6ブロック解除にてエラーが発生しました。", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_ytdlp_ipv6_block_Click(object sender, EventArgs e)
        {
            // VRChat起動時は設定不可
            if (Common.IsVRCRunning())
            {
                MessageBox.Show(this, "VRChat起動中はIPv6ブロック設定を変更できません。\nVRChatを終了してから変更してください。", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PowershellCommon.CreateRuleYtdlpBlock();
            if (PowershellCommon.FindRuleYtdlpBlock())
            {
                groupBox_ytdlp.Text = "yt-dlp(IPv6ブロック有効)";
                button_ytdlp_ipv6_block.Enabled = false;
                button_ytdlp_ipv6_unblock.Enabled = true;

                MessageBox.Show(this, "yt-dlpのIPv6ブロックを有効化しました。", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(this, "yt-dlpのIPv6ブロック設定にてエラーが発生しました。", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_ytdlp_ipv6_unblock_Click(object sender, EventArgs e)
        {
            // VRChat起動時は設定不可
            if (Common.IsVRCRunning())
            {
                MessageBox.Show(this, "VRChat起動中はIPv6ブロック設定を変更できません。\nVRChatを終了してから変更してください。", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PowershellCommon.RemoveRuleYtdlpBlock();
            if (!PowershellCommon.FindRuleYtdlpBlock())
            {
                groupBox_ytdlp.Text = "yt-dlp(IPv6ブロック解除)";
                button_ytdlp_ipv6_block.Enabled = true;
                button_ytdlp_ipv6_unblock.Enabled = false;

                MessageBox.Show(this, "yt-dlpのIPv6ブロックを解除しました。", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(this, "yt-dlpのIPv6ブロック解除にてエラーが発生しました。", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
