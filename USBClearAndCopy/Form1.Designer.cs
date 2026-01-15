namespace USBClearAndCopy
{
    partial class FormUSBCopy
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormUSBCopy));
            this.lbThongBao = new System.Windows.Forms.Label();
            this.btnCoppy = new System.Windows.Forms.Button();
            this.btnDelteAll = new System.Windows.Forms.Button();
            this.btnChoseFoder = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txb_PathFolder = new System.Windows.Forms.TextBox();
            this.btn_DelteAndCopy = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txb_NewNameUSB = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnFresh = new System.Windows.Forms.Button();
            this.btnChangeNameUSB = new System.Windows.Forms.Button();
            this.txbLog = new System.Windows.Forms.TextBox();
            this.combo_USBDrives = new System.Windows.Forms.ComboBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tìmLOGToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbThongBao
            // 
            this.lbThongBao.AutoSize = true;
            this.lbThongBao.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbThongBao.Location = new System.Drawing.Point(218, 134);
            this.lbThongBao.Name = "lbThongBao";
            this.lbThongBao.Size = new System.Drawing.Size(0, 17);
            this.lbThongBao.TabIndex = 18;
            // 
            // btnCoppy
            // 
            this.btnCoppy.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCoppy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCoppy.Location = new System.Drawing.Point(212, 79);
            this.btnCoppy.Name = "btnCoppy";
            this.btnCoppy.Size = new System.Drawing.Size(78, 34);
            this.btnCoppy.TabIndex = 17;
            this.btnCoppy.Text = "Copy";
            this.btnCoppy.UseVisualStyleBackColor = true;
            this.btnCoppy.Click += new System.EventHandler(this.btnCoppy_Click);
            // 
            // btnDelteAll
            // 
            this.btnDelteAll.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelteAll.ForeColor = System.Drawing.Color.Red;
            this.btnDelteAll.Location = new System.Drawing.Point(13, 79);
            this.btnDelteAll.Name = "btnDelteAll";
            this.btnDelteAll.Size = new System.Drawing.Size(193, 33);
            this.btnDelteAll.TabIndex = 16;
            this.btnDelteAll.Text = "Xoá USB";
            this.btnDelteAll.UseVisualStyleBackColor = true;
            this.btnDelteAll.Click += new System.EventHandler(this.btnDelteAll_Click);
            // 
            // btnChoseFoder
            // 
            this.btnChoseFoder.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChoseFoder.Location = new System.Drawing.Point(383, 22);
            this.btnChoseFoder.Name = "btnChoseFoder";
            this.btnChoseFoder.Size = new System.Drawing.Size(126, 24);
            this.btnChoseFoder.TabIndex = 15;
            this.btnChoseFoder.Text = "Chọn FOLDER";
            this.btnChoseFoder.UseVisualStyleBackColor = true;
            this.btnChoseFoder.Click += new System.EventHandler(this.btnChoseFoder_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 17);
            this.label2.TabIndex = 14;
            this.label2.Text = "Folder gốc";
            // 
            // txb_PathFolder
            // 
            this.txb_PathFolder.Location = new System.Drawing.Point(133, 22);
            this.txb_PathFolder.Name = "txb_PathFolder";
            this.txb_PathFolder.Size = new System.Drawing.Size(244, 20);
            this.txb_PathFolder.TabIndex = 13;
            // 
            // btn_DelteAndCopy
            // 
            this.btn_DelteAndCopy.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DelteAndCopy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_DelteAndCopy.Location = new System.Drawing.Point(306, 79);
            this.btn_DelteAndCopy.Name = "btn_DelteAndCopy";
            this.btn_DelteAndCopy.Size = new System.Drawing.Size(230, 34);
            this.btn_DelteAndCopy.TabIndex = 12;
            this.btn_DelteAndCopy.Text = "Xoá+Copy";
            this.btn_DelteAndCopy.UseVisualStyleBackColor = true;
            this.btn_DelteAndCopy.Click += new System.EventHandler(this.btn_DelteAndCopy_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(10, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 17);
            this.label1.TabIndex = 11;
            this.label1.Text = "Tên mới ";
            // 
            // txb_NewNameUSB
            // 
            this.txb_NewNameUSB.Location = new System.Drawing.Point(133, 54);
            this.txb_NewNameUSB.Name = "txb_NewNameUSB";
            this.txb_NewNameUSB.Size = new System.Drawing.Size(244, 20);
            this.txb_NewNameUSB.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(22, 124);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(149, 17);
            this.label3.TabIndex = 19;
            this.label3.Text = "Chọn USB Cần coppy";
            // 
            // btnFresh
            // 
            this.btnFresh.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFresh.ForeColor = System.Drawing.Color.Lime;
            this.btnFresh.Location = new System.Drawing.Point(414, 116);
            this.btnFresh.Name = "btnFresh";
            this.btnFresh.Size = new System.Drawing.Size(122, 34);
            this.btnFresh.TabIndex = 22;
            this.btnFresh.Text = "Fresh USB";
            this.btnFresh.UseVisualStyleBackColor = true;
            this.btnFresh.Click += new System.EventHandler(this.btnFresh_Click);
            // 
            // btnChangeNameUSB
            // 
            this.btnChangeNameUSB.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangeNameUSB.Location = new System.Drawing.Point(383, 54);
            this.btnChangeNameUSB.Name = "btnChangeNameUSB";
            this.btnChangeNameUSB.Size = new System.Drawing.Size(126, 24);
            this.btnChangeNameUSB.TabIndex = 23;
            this.btnChangeNameUSB.Text = "Đổi tên USB";
            this.btnChangeNameUSB.UseVisualStyleBackColor = true;
            this.btnChangeNameUSB.Click += new System.EventHandler(this.btnChangeNameUSB_Click);
            // 
            // txbLog
            // 
            this.txbLog.Location = new System.Drawing.Point(13, 155);
            this.txbLog.Multiline = true;
            this.txbLog.Name = "txbLog";
            this.txbLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txbLog.Size = new System.Drawing.Size(523, 131);
            this.txbLog.TabIndex = 25;
            // 
            // combo_USBDrives
            // 
            this.combo_USBDrives.FormattingEnabled = true;
            this.combo_USBDrives.Location = new System.Drawing.Point(177, 124);
            this.combo_USBDrives.Name = "combo_USBDrives";
            this.combo_USBDrives.Size = new System.Drawing.Size(231, 21);
            this.combo_USBDrives.TabIndex = 21;
            this.combo_USBDrives.SelectedIndexChanged += new System.EventHandler(this.combo_USBDrives_SelectedIndexChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tìmLOGToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(548, 24);
            this.menuStrip1.TabIndex = 26;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tìmLOGToolStripMenuItem
            // 
            this.tìmLOGToolStripMenuItem.Name = "tìmLOGToolStripMenuItem";
            this.tìmLOGToolStripMenuItem.Size = new System.Drawing.Size(66, 20);
            this.tìmLOGToolStripMenuItem.Text = "Tìm LOG";
            this.tìmLOGToolStripMenuItem.Click += new System.EventHandler(this.tìmLOGToolStripMenuItem_Click);
            // 
            // FormUSBCopy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(548, 290);
            this.Controls.Add(this.txbLog);
            this.Controls.Add(this.btnChangeNameUSB);
            this.Controls.Add(this.btnFresh);
            this.Controls.Add(this.combo_USBDrives);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbThongBao);
            this.Controls.Add(this.btnCoppy);
            this.Controls.Add(this.btnDelteAll);
            this.Controls.Add(this.btnChoseFoder);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txb_PathFolder);
            this.Controls.Add(this.btn_DelteAndCopy);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txb_NewNameUSB);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormUSBCopy";
            this.Text = "USB Copy";
            this.Load += new System.EventHandler(this.FormUSBCopy_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbThongBao;
        private System.Windows.Forms.Button btnCoppy;
        private System.Windows.Forms.Button btnDelteAll;
        private System.Windows.Forms.Button btnChoseFoder;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txb_PathFolder;
        private System.Windows.Forms.Button btn_DelteAndCopy;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txb_NewNameUSB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnFresh;
        private System.Windows.Forms.Button btnChangeNameUSB;
        private System.Windows.Forms.TextBox txbLog;
        private System.Windows.Forms.ComboBox combo_USBDrives;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tìmLOGToolStripMenuItem;
    }
}

