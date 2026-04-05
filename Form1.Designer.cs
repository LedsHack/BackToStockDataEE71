namespace BackToStockDataEE71
{
    partial class BackToStockDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BackToStockDetails));
            labelSSID2G = new Label();
            labelSSID5 = new Label();
            labelWiFiPasswd = new Label();
            labelpasswdui = new Label();
            textssid2g = new TextBox();
            textssid5g = new TextBox();
            textpasswdwifi = new TextBox();
            textpasswdui = new TextBox();
            buttonWrite = new Button();
            buttonRead = new Button();
            SuspendLayout();
            // 
            // labelSSID2G
            // 
            labelSSID2G.AutoSize = true;
            labelSSID2G.Font = new Font("SimSun", 27.75F);
            labelSSID2G.ImeMode = ImeMode.NoControl;
            labelSSID2G.Location = new Point(12, 19);
            labelSSID2G.Name = "labelSSID2G";
            labelSSID2G.Size = new Size(188, 37);
            labelSSID2G.TabIndex = 0;
            labelSSID2G.Text = "SSID 2.4G";
            // 
            // labelSSID5
            // 
            labelSSID5.AutoSize = true;
            labelSSID5.Font = new Font("SimSun", 27.75F);
            labelSSID5.ImeMode = ImeMode.NoControl;
            labelSSID5.Location = new Point(12, 70);
            labelSSID5.Name = "labelSSID5";
            labelSSID5.Size = new Size(169, 37);
            labelSSID5.TabIndex = 1;
            labelSSID5.Text = "SSID  5G";
            // 
            // labelWiFiPasswd
            // 
            labelWiFiPasswd.AutoSize = true;
            labelWiFiPasswd.Font = new Font("SimSun", 27.75F);
            labelWiFiPasswd.ImeMode = ImeMode.NoControl;
            labelWiFiPasswd.Location = new Point(12, 123);
            labelWiFiPasswd.Name = "labelWiFiPasswd";
            labelWiFiPasswd.Size = new Size(264, 37);
            labelWiFiPasswd.TabIndex = 2;
            labelWiFiPasswd.Text = "Password WiFi";
            // 
            // labelpasswdui
            // 
            labelpasswdui.AutoSize = true;
            labelpasswdui.Font = new Font("SimSun", 27.75F);
            labelpasswdui.ImeMode = ImeMode.NoControl;
            labelpasswdui.Location = new Point(12, 176);
            labelpasswdui.Name = "labelpasswdui";
            labelpasswdui.Size = new Size(226, 37);
            labelpasswdui.TabIndex = 3;
            labelpasswdui.Text = "Password UI";
            // 
            // textssid2g
            // 
            textssid2g.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textssid2g.Location = new Point(284, 9);
            textssid2g.Name = "textssid2g";
            textssid2g.Size = new Size(323, 50);
            textssid2g.TabIndex = 4;
            // 
            // textssid5g
            // 
            textssid5g.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textssid5g.Location = new Point(284, 60);
            textssid5g.Name = "textssid5g";
            textssid5g.Size = new Size(323, 50);
            textssid5g.TabIndex = 5;
            // 
            // textpasswdwifi
            // 
            textpasswdwifi.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textpasswdwifi.Location = new Point(284, 113);
            textpasswdwifi.Name = "textpasswdwifi";
            textpasswdwifi.Size = new Size(323, 50);
            textpasswdwifi.TabIndex = 6;
            // 
            // textpasswdui
            // 
            textpasswdui.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textpasswdui.Location = new Point(284, 166);
            textpasswdui.Name = "textpasswdui";
            textpasswdui.Size = new Size(323, 50);
            textpasswdui.TabIndex = 7;
            // 
            // buttonWrite
            // 
            buttonWrite.Font = new Font("Segoe UI", 24F);
            buttonWrite.Location = new Point(12, 228);
            buttonWrite.Name = "buttonWrite";
            buttonWrite.Size = new Size(264, 64);
            buttonWrite.TabIndex = 8;
            buttonWrite.Text = "Write";
            buttonWrite.UseVisualStyleBackColor = true;
            buttonWrite.Click += buttonWrite_Click;
            // 
            // buttonRead
            // 
            buttonRead.Font = new Font("Segoe UI", 24F);
            buttonRead.ImeMode = ImeMode.NoControl;
            buttonRead.Location = new Point(284, 228);
            buttonRead.Name = "buttonRead";
            buttonRead.Size = new Size(323, 64);
            buttonRead.TabIndex = 9;
            buttonRead.Text = "Read";
            buttonRead.UseVisualStyleBackColor = true;
            buttonRead.Click += buttonRead_Click;
            // 
            // BackToStockDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(619, 304);
            Controls.Add(buttonRead);
            Controls.Add(buttonWrite);
            Controls.Add(textpasswdui);
            Controls.Add(textpasswdwifi);
            Controls.Add(textssid5g);
            Controls.Add(textssid2g);
            Controls.Add(labelpasswdui);
            Controls.Add(labelWiFiPasswd);
            Controls.Add(labelSSID5);
            Controls.Add(labelSSID2G);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "BackToStockDetails";
            Text = "BackToStockDetails";
            FormClosing += BackToStockDetails_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSSID2G;
        private Label labelSSID5;
        private Label labelWiFiPasswd;
        private Label labelpasswdui;
        private TextBox textssid2g;
        private TextBox textssid5g;
        private TextBox textpasswdwifi;
        private TextBox textpasswdui;
        private Button buttonWrite;
        private Button buttonRead;
    }
}
