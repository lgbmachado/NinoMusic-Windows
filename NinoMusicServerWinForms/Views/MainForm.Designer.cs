namespace NinoMusicServer.Views
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabMusics = new System.Windows.Forms.TabPage();
            this.tabArtists = new System.Windows.Forms.TabPage();
            this.tabAlbums = new System.Windows.Forms.TabPage();
            this.tabLibrary = new System.Windows.Forms.TabPage();
            this.tabServer = new System.Windows.Forms.TabPage();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabControl.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1200, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip";
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabLibrary);
            this.tabControl.Controls.Add(this.tabMusics);
            this.tabControl.Controls.Add(this.tabArtists);
            this.tabControl.Controls.Add(this.tabAlbums);
            this.tabControl.Controls.Add(this.tabServer);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 24);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1200, 626);
            this.tabControl.TabIndex = 1;
            // 
            // tabLibrary
            // 
            this.tabLibrary.Location = new System.Drawing.Point(4, 24);
            this.tabLibrary.Name = "tabLibrary";
            this.tabLibrary.Padding = new System.Windows.Forms.Padding(3);
            this.tabLibrary.Size = new System.Drawing.Size(1192, 598);
            this.tabLibrary.TabIndex = 0;
            this.tabLibrary.Text = "Biblioteca";
            this.tabLibrary.UseVisualStyleBackColor = true;
            // 
            // tabMusics
            // 
            this.tabMusics.Location = new System.Drawing.Point(4, 24);
            this.tabMusics.Name = "tabMusics";
            this.tabMusics.Padding = new System.Windows.Forms.Padding(3);
            this.tabMusics.Size = new System.Drawing.Size(1192, 598);
            this.tabMusics.TabIndex = 1;
            this.tabMusics.Text = "Músicas";
            this.tabMusics.UseVisualStyleBackColor = true;
            // 
            // tabArtists
            // 
            this.tabArtists.Location = new System.Drawing.Point(4, 24);
            this.tabArtists.Name = "tabArtists";
            this.tabArtists.Size = new System.Drawing.Size(1192, 598);
            this.tabArtists.TabIndex = 2;
            this.tabArtists.Text = "Artistas";
            this.tabArtists.UseVisualStyleBackColor = true;
            // 
            // tabAlbums
            // 
            this.tabAlbums.Location = new System.Drawing.Point(4, 24);
            this.tabAlbums.Name = "tabAlbums";
            this.tabAlbums.Size = new System.Drawing.Size(1192, 598);
            this.tabAlbums.TabIndex = 3;
            this.tabAlbums.Text = "Álbuns";
            this.tabAlbums.UseVisualStyleBackColor = true;
            // 
            // tabServer
            // 
            this.tabServer.Location = new System.Drawing.Point(4, 24);
            this.tabServer.Name = "tabServer";
            this.tabServer.Size = new System.Drawing.Size(1192, 598);
            this.tabServer.TabIndex = 4;
            this.tabServer.Text = "Servidor";
            this.tabServer.UseVisualStyleBackColor = true;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 650);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "statusStrip";
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(39, 17);
            this.statusLabel.Text = "Pronto";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 672);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nino Music Server";
            this.tabControl.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabLibrary;
        private System.Windows.Forms.TabPage tabMusics;
        private System.Windows.Forms.TabPage tabArtists;
        private System.Windows.Forms.TabPage tabAlbums;
        private System.Windows.Forms.TabPage tabServer;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}
