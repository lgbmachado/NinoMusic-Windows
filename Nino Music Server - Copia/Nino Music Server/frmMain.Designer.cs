namespace Nino_Music_Server
{
    partial class frmMain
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            btnServer = new Button();
            imlMain = new ImageList(components);
            btnTags = new Button();
            btnMusics = new Button();
            btnLibrary = new Button();
            splMain = new SplitContainer();
            ((System.ComponentModel.ISupportInitialize)splMain).BeginInit();
            splMain.Panel1.SuspendLayout();
            splMain.SuspendLayout();
            SuspendLayout();
            // 
            // btnServer
            // 
            btnServer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnServer.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnServer.ImageAlign = ContentAlignment.MiddleLeft;
            btnServer.ImageKey = "Server.png";
            btnServer.ImageList = imlMain;
            btnServer.Location = new Point(0, 230);
            btnServer.Name = "btnServer";
            btnServer.Size = new Size(348, 50);
            btnServer.TabIndex = 3;
            btnServer.Text = "  Servidor de Musicas";
            btnServer.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnServer.UseVisualStyleBackColor = true;
            // 
            // imlMain
            // 
            imlMain.ColorDepth = ColorDepth.Depth32Bit;
            imlMain.ImageStream = (ImageListStreamer)resources.GetObject("imlMain.ImageStream");
            imlMain.TransparentColor = Color.Transparent;
            imlMain.Images.SetKeyName(0, "Library.png");
            imlMain.Images.SetKeyName(1, "Tag.png");
            imlMain.Images.SetKeyName(2, "Music.png");
            imlMain.Images.SetKeyName(3, "Server.png");
            // 
            // btnTags
            // 
            btnTags.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnTags.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTags.ImageAlign = ContentAlignment.MiddleLeft;
            btnTags.ImageKey = "Tag.png";
            btnTags.ImageList = imlMain;
            btnTags.Location = new Point(0, 160);
            btnTags.Name = "btnTags";
            btnTags.Size = new Size(348, 50);
            btnTags.TabIndex = 2;
            btnTags.Text = "  Editor de Tags";
            btnTags.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTags.UseVisualStyleBackColor = true;
            // 
            // btnMusics
            // 
            btnMusics.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnMusics.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMusics.ImageAlign = ContentAlignment.MiddleLeft;
            btnMusics.ImageKey = "Music.png";
            btnMusics.ImageList = imlMain;
            btnMusics.Location = new Point(0, 90);
            btnMusics.Name = "btnMusics";
            btnMusics.Size = new Size(348, 50);
            btnMusics.TabIndex = 1;
            btnMusics.Text = "  Musicas";
            btnMusics.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMusics.UseVisualStyleBackColor = true;
            // 
            // btnLibrary
            // 
            btnLibrary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnLibrary.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLibrary.ImageAlign = ContentAlignment.MiddleLeft;
            btnLibrary.ImageIndex = 0;
            btnLibrary.ImageList = imlMain;
            btnLibrary.Location = new Point(0, 20);
            btnLibrary.Name = "btnLibrary";
            btnLibrary.Size = new Size(348, 50);
            btnLibrary.TabIndex = 0;
            btnLibrary.Text = "  Biblioteca";
            btnLibrary.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLibrary.UseVisualStyleBackColor = true;
            // 
            // splMain
            // 
            splMain.AllowDrop = true;
            splMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splMain.Cursor = Cursors.SizeWE;
            splMain.Location = new Point(2, 3);
            splMain.Name = "splMain";
            // 
            // splMain.Panel1
            // 
            splMain.Panel1.Controls.Add(btnLibrary);
            splMain.Panel1.Controls.Add(btnServer);
            splMain.Panel1.Controls.Add(btnMusics);
            splMain.Panel1.Controls.Add(btnTags);
            // 
            // splMain.Panel2
            // 
            splMain.Panel2.BackColor = SystemColors.ControlDark;
            splMain.Size = new Size(1124, 525);
            splMain.SplitterDistance = 351;
            splMain.TabIndex = 1;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1125, 525);
            Controls.Add(splMain);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmMain";
            Text = "NinoMusic Server";
            splMain.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splMain).EndInit();
            splMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button btnLibrary;
        private Button btnTags;
        private Button btnMusics;
        private Button btnServer;
        private SplitContainer splMain;
        private ImageList imlMain;
    }
}
