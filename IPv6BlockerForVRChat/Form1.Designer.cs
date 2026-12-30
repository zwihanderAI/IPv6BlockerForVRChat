namespace IPv6BlockerForVRChat
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button_vrc_ipv6_block = new Button();
            button_vrc_ipv6yt_block = new Button();
            button_vrc_ipv6_unblock = new Button();
            groupBox_vrcexe = new GroupBox();
            button_vrcexe_path = new Button();
            textBox_vrcexe = new TextBox();
            groupBox_ytdlp = new GroupBox();
            button_ytdlp_path = new Button();
            button_ytdlp_ipv6_unblock = new Button();
            textBox_ytdlp = new TextBox();
            button_ytdlp_ipv6_block = new Button();
            groupBox_vrcexe.SuspendLayout();
            groupBox_ytdlp.SuspendLayout();
            SuspendLayout();
            // 
            // button_vrc_ipv6_block
            // 
            button_vrc_ipv6_block.Location = new Point(6, 51);
            button_vrc_ipv6_block.Name = "button_vrc_ipv6_block";
            button_vrc_ipv6_block.Size = new Size(75, 23);
            button_vrc_ipv6_block.TabIndex = 2;
            button_vrc_ipv6_block.Text = "IPv6ブロック";
            button_vrc_ipv6_block.UseVisualStyleBackColor = true;
            button_vrc_ipv6_block.Click += button_vrc_ipv6_block_Click;
            // 
            // button_vrc_ipv6yt_block
            // 
            button_vrc_ipv6yt_block.Location = new Point(87, 51);
            button_vrc_ipv6yt_block.Name = "button_vrc_ipv6yt_block";
            button_vrc_ipv6yt_block.Size = new Size(151, 23);
            button_vrc_ipv6yt_block.TabIndex = 2;
            button_vrc_ipv6yt_block.Text = "IPv6ブロック(YouTubeのみ)";
            button_vrc_ipv6yt_block.UseVisualStyleBackColor = true;
            button_vrc_ipv6yt_block.Click += button_vrc_ipv6yt_block_Click;
            // 
            // button_vrc_ipv6_unblock
            // 
            button_vrc_ipv6_unblock.Location = new Point(244, 51);
            button_vrc_ipv6_unblock.Name = "button_vrc_ipv6_unblock";
            button_vrc_ipv6_unblock.Size = new Size(83, 23);
            button_vrc_ipv6_unblock.TabIndex = 2;
            button_vrc_ipv6_unblock.Text = "ブロック解除";
            button_vrc_ipv6_unblock.UseVisualStyleBackColor = true;
            button_vrc_ipv6_unblock.Click += button_vrc_ipv6_unblock_Click;
            // 
            // groupBox_vrcexe
            // 
            groupBox_vrcexe.Controls.Add(button_vrcexe_path);
            groupBox_vrcexe.Controls.Add(textBox_vrcexe);
            groupBox_vrcexe.Controls.Add(button_vrc_ipv6_block);
            groupBox_vrcexe.Controls.Add(button_vrc_ipv6_unblock);
            groupBox_vrcexe.Controls.Add(button_vrc_ipv6yt_block);
            groupBox_vrcexe.Location = new Point(12, 12);
            groupBox_vrcexe.Name = "groupBox_vrcexe";
            groupBox_vrcexe.Size = new Size(341, 88);
            groupBox_vrcexe.TabIndex = 3;
            groupBox_vrcexe.TabStop = false;
            groupBox_vrcexe.Text = "VRChat本体";
            // 
            // button_vrcexe_path
            // 
            button_vrcexe_path.Location = new Point(281, 22);
            button_vrcexe_path.Name = "button_vrcexe_path";
            button_vrcexe_path.Size = new Size(46, 23);
            button_vrcexe_path.TabIndex = 4;
            button_vrcexe_path.Text = "参照";
            button_vrcexe_path.UseVisualStyleBackColor = true;
            button_vrcexe_path.Click += button_vrcexe_path_Click;
            // 
            // textBox_vrcexe
            // 
            textBox_vrcexe.Location = new Point(6, 22);
            textBox_vrcexe.Name = "textBox_vrcexe";
            textBox_vrcexe.ReadOnly = true;
            textBox_vrcexe.Size = new Size(269, 23);
            textBox_vrcexe.TabIndex = 3;
            // 
            // groupBox_ytdlp
            // 
            groupBox_ytdlp.Controls.Add(button_ytdlp_path);
            groupBox_ytdlp.Controls.Add(button_ytdlp_ipv6_unblock);
            groupBox_ytdlp.Controls.Add(textBox_ytdlp);
            groupBox_ytdlp.Controls.Add(button_ytdlp_ipv6_block);
            groupBox_ytdlp.Location = new Point(12, 106);
            groupBox_ytdlp.Name = "groupBox_ytdlp";
            groupBox_ytdlp.Size = new Size(341, 86);
            groupBox_ytdlp.TabIndex = 4;
            groupBox_ytdlp.TabStop = false;
            groupBox_ytdlp.Text = "yt-dlp";
            // 
            // button_ytdlp_path
            // 
            button_ytdlp_path.Location = new Point(281, 22);
            button_ytdlp_path.Name = "button_ytdlp_path";
            button_ytdlp_path.Size = new Size(46, 23);
            button_ytdlp_path.TabIndex = 4;
            button_ytdlp_path.Text = "参照";
            button_ytdlp_path.UseVisualStyleBackColor = true;
            button_ytdlp_path.Click += button_ytdlp_path_Click;
            // 
            // button_ytdlp_ipv6_unblock
            // 
            button_ytdlp_ipv6_unblock.Location = new Point(87, 51);
            button_ytdlp_ipv6_unblock.Name = "button_ytdlp_ipv6_unblock";
            button_ytdlp_ipv6_unblock.Size = new Size(83, 23);
            button_ytdlp_ipv6_unblock.TabIndex = 5;
            button_ytdlp_ipv6_unblock.Text = "ブロック解除";
            button_ytdlp_ipv6_unblock.UseVisualStyleBackColor = true;
            button_ytdlp_ipv6_unblock.Click += button_ytdlp_ipv6_unblock_Click;
            // 
            // textBox_ytdlp
            // 
            textBox_ytdlp.Location = new Point(6, 22);
            textBox_ytdlp.Name = "textBox_ytdlp";
            textBox_ytdlp.ReadOnly = true;
            textBox_ytdlp.Size = new Size(269, 23);
            textBox_ytdlp.TabIndex = 3;
            // 
            // button_ytdlp_ipv6_block
            // 
            button_ytdlp_ipv6_block.Location = new Point(6, 51);
            button_ytdlp_ipv6_block.Name = "button_ytdlp_ipv6_block";
            button_ytdlp_ipv6_block.Size = new Size(75, 23);
            button_ytdlp_ipv6_block.TabIndex = 5;
            button_ytdlp_ipv6_block.Text = "IPv6ブロック";
            button_ytdlp_ipv6_block.UseVisualStyleBackColor = true;
            button_ytdlp_ipv6_block.Click += button_ytdlp_ipv6_block_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(365, 201);
            Controls.Add(groupBox_ytdlp);
            Controls.Add(groupBox_vrcexe);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            Text = "IPv6BlockerForVRChat v2.0";
            Shown += Form1_Shown;
            groupBox_vrcexe.ResumeLayout(false);
            groupBox_vrcexe.PerformLayout();
            groupBox_ytdlp.ResumeLayout(false);
            groupBox_ytdlp.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button button_vrc_ipv6_block;
        private Button button_vrc_ipv6yt_block;
        private Button button_vrc_ipv6_unblock;
        private GroupBox groupBox_vrcexe;
        private GroupBox groupBox_ytdlp;
        private Button button_ytdlp_ipv6_unblock;
        private Button button_ytdlp_ipv6_block;
        private TextBox textBox_vrcexe;
        private Button button_vrcexe_path;
        private Button button_ytdlp_path;
        private TextBox textBox_ytdlp;
    }
}
