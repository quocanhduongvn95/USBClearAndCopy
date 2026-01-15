namespace USBClearAndCopy
{
    partial class FormFindLog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormFindLog));
            this.listBoxResults = new System.Windows.Forms.ListBox();
            this.btnChoseFoder = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txbFloderPath = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txb_TenFileCanTim = new System.Windows.Forms.TextBox();
            this.btnCopyToDesktop = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBoxResults
            // 
            this.listBoxResults.AllowDrop = true;
            this.listBoxResults.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.listBoxResults.FormattingEnabled = true;
            this.listBoxResults.Location = new System.Drawing.Point(0, 85);
            this.listBoxResults.Name = "listBoxResults";
            this.listBoxResults.ScrollAlwaysVisible = true;
            this.listBoxResults.Size = new System.Drawing.Size(688, 186);
            this.listBoxResults.TabIndex = 30;
            this.listBoxResults.DoubleClick += new System.EventHandler(this.listBoxResults_DoubleClick);
            // 
            // btnChoseFoder
            // 
            this.btnChoseFoder.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChoseFoder.Location = new System.Drawing.Point(423, 40);
            this.btnChoseFoder.Name = "btnChoseFoder";
            this.btnChoseFoder.Size = new System.Drawing.Size(138, 23);
            this.btnChoseFoder.TabIndex = 29;
            this.btnChoseFoder.Text = "Chọn FOLDER";
            this.btnChoseFoder.UseVisualStyleBackColor = true;
            this.btnChoseFoder.Click += new System.EventHandler(this.btnChoseFoder_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 17);
            this.label1.TabIndex = 28;
            this.label1.Text = "Folder Cần Tìm";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txbFloderPath
            // 
            this.txbFloderPath.Location = new System.Drawing.Point(157, 43);
            this.txbFloderPath.Name = "txbFloderPath";
            this.txbFloderPath.Size = new System.Drawing.Size(244, 20);
            this.txbFloderPath.TabIndex = 27;
            // 
            // btnFind
            // 
            this.btnFind.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFind.Location = new System.Drawing.Point(576, 14);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(91, 46);
            this.btnFind.TabIndex = 26;
            this.btnFind.Text = "Tìm";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(9, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 17);
            this.label2.TabIndex = 25;
            this.label2.Text = "Tên File Cần Tìm";
            // 
            // txb_TenFileCanTim
            // 
            this.txb_TenFileCanTim.Location = new System.Drawing.Point(157, 14);
            this.txb_TenFileCanTim.Name = "txb_TenFileCanTim";
            this.txb_TenFileCanTim.Size = new System.Drawing.Size(244, 20);
            this.txb_TenFileCanTim.TabIndex = 24;
            // 
            // btnCopyToDesktop
            // 
            this.btnCopyToDesktop.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCopyToDesktop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnCopyToDesktop.Location = new System.Drawing.Point(423, 10);
            this.btnCopyToDesktop.Name = "btnCopyToDesktop";
            this.btnCopyToDesktop.Size = new System.Drawing.Size(138, 25);
            this.btnCopyToDesktop.TabIndex = 23;
            this.btnCopyToDesktop.Text = "Copy to Desktop";
            this.btnCopyToDesktop.UseVisualStyleBackColor = true;
            this.btnCopyToDesktop.Click += new System.EventHandler(this.btnCopyToDesktop_Click);
            // 
            // FormFindLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(688, 271);
            this.Controls.Add(this.listBoxResults);
            this.Controls.Add(this.btnChoseFoder);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txbFloderPath);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txb_TenFileCanTim);
            this.Controls.Add(this.btnCopyToDesktop);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormFindLog";
            this.Text = "FormFindLog";
            this.Load += new System.EventHandler(this.FormFindLog_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxResults;
        private System.Windows.Forms.Button btnChoseFoder;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txbFloderPath;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txb_TenFileCanTim;
        private System.Windows.Forms.Button btnCopyToDesktop;
    }
}