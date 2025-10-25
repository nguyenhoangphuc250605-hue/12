namespace app
{
    partial class FormDa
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
            this.panelMain = new System.Windows.Forms.Panel();
            this.btnSaveMultiRank = new System.Windows.Forms.Button();
            this.txtScoreB = new System.Windows.Forms.TextBox();
            this.labelScoreB = new System.Windows.Forms.Label();
            this.txtScoreA = new System.Windows.Forms.TextBox();
            this.labelScoreA = new System.Windows.Forms.Label();
            this.txtOpponent = new System.Windows.Forms.TextBox();
            this.labelOpponent = new System.Windows.Forms.Label();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panelMain.Controls.Add(this.button1);
            this.panelMain.Controls.Add(this.btnSaveMultiRank);
            this.panelMain.Controls.Add(this.txtScoreB);
            this.panelMain.Controls.Add(this.labelScoreB);
            this.panelMain.Controls.Add(this.txtScoreA);
            this.panelMain.Controls.Add(this.labelScoreA);
            this.panelMain.Controls.Add(this.txtOpponent);
            this.panelMain.Controls.Add(this.labelOpponent);
            this.panelMain.Controls.Add(this.labelWelcome);
            this.panelMain.Location = new System.Drawing.Point(14, 15);
            this.panelMain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(844, 625);
            this.panelMain.TabIndex = 0;
            // 
            // btnSaveMultiRank
            // 
            this.btnSaveMultiRank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSaveMultiRank.FlatAppearance.BorderSize = 0;
            this.btnSaveMultiRank.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveMultiRank.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSaveMultiRank.ForeColor = System.Drawing.Color.White;
            this.btnSaveMultiRank.Location = new System.Drawing.Point(225, 438);
            this.btnSaveMultiRank.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSaveMultiRank.Name = "btnSaveMultiRank";
            this.btnSaveMultiRank.Size = new System.Drawing.Size(394, 50);
            this.btnSaveMultiRank.TabIndex = 7;
            this.btnSaveMultiRank.Text = "Lưu xếp hạng";
            this.btnSaveMultiRank.UseVisualStyleBackColor = false;
            this.btnSaveMultiRank.Click += new System.EventHandler(this.btnSaveMultiRank_Click);
            // 
            // txtScoreB
            // 
            this.txtScoreB.BackColor = System.Drawing.Color.White;
            this.txtScoreB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtScoreB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtScoreB.Location = new System.Drawing.Point(225, 362);
            this.txtScoreB.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtScoreB.Name = "txtScoreB";
            this.txtScoreB.Size = new System.Drawing.Size(394, 34);
            this.txtScoreB.TabIndex = 6;
            this.txtScoreB.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelScoreB
            // 
            this.labelScoreB.AutoSize = true;
            this.labelScoreB.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelScoreB.ForeColor = System.Drawing.Color.White;
            this.labelScoreB.Location = new System.Drawing.Point(225, 338);
            this.labelScoreB.Name = "labelScoreB";
            this.labelScoreB.Size = new System.Drawing.Size(86, 28);
            this.labelScoreB.TabIndex = 5;
            this.labelScoreB.Text = "Điểm B:";
            // 
            // txtScoreA
            // 
            this.txtScoreA.BackColor = System.Drawing.Color.White;
            this.txtScoreA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtScoreA.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtScoreA.Location = new System.Drawing.Point(225, 288);
            this.txtScoreA.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtScoreA.Name = "txtScoreA";
            this.txtScoreA.Size = new System.Drawing.Size(394, 34);
            this.txtScoreA.TabIndex = 4;
            this.txtScoreA.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelScoreA
            // 
            this.labelScoreA.AutoSize = true;
            this.labelScoreA.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelScoreA.ForeColor = System.Drawing.Color.White;
            this.labelScoreA.Location = new System.Drawing.Point(225, 262);
            this.labelScoreA.Name = "labelScoreA";
            this.labelScoreA.Size = new System.Drawing.Size(87, 28);
            this.labelScoreA.TabIndex = 3;
            this.labelScoreA.Text = "Điểm A:";
            // 
            // txtOpponent
            // 
            this.txtOpponent.BackColor = System.Drawing.Color.White;
            this.txtOpponent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOpponent.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtOpponent.Location = new System.Drawing.Point(225, 212);
            this.txtOpponent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtOpponent.Name = "txtOpponent";
            this.txtOpponent.Size = new System.Drawing.Size(394, 34);
            this.txtOpponent.TabIndex = 2;
            this.txtOpponent.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelOpponent
            // 
            this.labelOpponent.AutoSize = true;
            this.labelOpponent.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelOpponent.ForeColor = System.Drawing.Color.White;
            this.labelOpponent.Location = new System.Drawing.Point(225, 188);
            this.labelOpponent.Name = "labelOpponent";
            this.labelOpponent.Size = new System.Drawing.Size(88, 28);
            this.labelOpponent.TabIndex = 1;
            this.labelOpponent.Text = "Đối thủ:";
            // 
            // labelWelcome
            // 
            this.labelWelcome.AutoSize = true;
            this.labelWelcome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelWelcome.ForeColor = System.Drawing.Color.White;
            this.labelWelcome.Location = new System.Drawing.Point(225, 125);
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.Size = new System.Drawing.Size(131, 28);
            this.labelWelcome.TabIndex = 0;
            this.labelWelcome.Text = "Chào, Guest!";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Red;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.button1.Location = new System.Drawing.Point(225, 518);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(394, 50);
            this.button1.TabIndex = 7;
            this.button1.Text = "Thoát";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormDa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(871, 655);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormDa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormDa";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button btnSaveMultiRank;
        private System.Windows.Forms.TextBox txtScoreB;
        private System.Windows.Forms.Label labelScoreB;
        private System.Windows.Forms.TextBox txtScoreA;
        private System.Windows.Forms.Label labelScoreA;
        private System.Windows.Forms.TextBox txtOpponent;
        private System.Windows.Forms.Label labelOpponent;
        private System.Windows.Forms.Label labelWelcome;
        private System.Windows.Forms.Button button1;
    }
}