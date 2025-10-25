namespace app
{
    partial class FormPlayGame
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

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelMain = new System.Windows.Forms.Panel();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.panelHints = new System.Windows.Forms.FlowLayoutPanel();
            this.labelHint1 = new System.Windows.Forms.Label();
            this.labelHint2 = new System.Windows.Forms.Label();
            this.labelHint3 = new System.Windows.Forms.Label();
            this.labelCurrentQuestion = new System.Windows.Forms.Label();
            this.richTextBoxQuestion = new System.Windows.Forms.RichTextBox();
            this.panelAnswerSlots = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.labelLives = new System.Windows.Forms.Label();
            this.labelScore = new System.Windows.Forms.Label();
            this.labelTime = new System.Windows.Forms.Label();
            this.timerGame = new System.Windows.Forms.Timer(this.components);
            this.panelMain.SuspendLayout();
            this.panelHints.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panelMain.Controls.Add(this.btnPause);
            this.panelMain.Controls.Add(this.btnExit);
            this.panelMain.Controls.Add(this.panelHints);
            this.panelMain.Controls.Add(this.labelCurrentQuestion);
            this.panelMain.Controls.Add(this.richTextBoxQuestion);
            this.panelMain.Controls.Add(this.panelAnswerSlots);
            this.panelMain.Controls.Add(this.btnSubmit);
            this.panelMain.Controls.Add(this.labelLives);
            this.panelMain.Controls.Add(this.labelScore);
            this.panelMain.Controls.Add(this.labelTime);
            this.panelMain.Location = new System.Drawing.Point(12, 12);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(750, 500);
            this.panelMain.TabIndex = 0;
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.Color.Yellow;
            this.btnPause.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnPause.Location = new System.Drawing.Point(620, 320);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(60, 60);
            this.btnPause.TabIndex = 9;
            this.btnPause.Text = "⏸️";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Red;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnExit.Location = new System.Drawing.Point(690, 320);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(60, 60);
            this.btnExit.TabIndex = 10;
            this.btnExit.Text = "🚪";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // panelHints
            // 
            this.panelHints.Controls.Add(this.labelHint1);
            this.panelHints.Controls.Add(this.labelHint2);
            this.panelHints.Controls.Add(this.labelHint3);
            this.panelHints.Location = new System.Drawing.Point(20, 320);
            this.panelHints.Name = "panelHints";
            this.panelHints.Size = new System.Drawing.Size(590, 60);
            this.panelHints.TabIndex = 8;
            // 
            // labelHint1
            // 
            this.labelHint1.BackColor = System.Drawing.Color.Yellow;
            this.labelHint1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelHint1.Location = new System.Drawing.Point(3, 3);
            this.labelHint1.Name = "labelHint1";
            this.labelHint1.Size = new System.Drawing.Size(60, 54);
            this.labelHint1.TabIndex = 0;
            this.labelHint1.Text = "💡";
            this.labelHint1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelHint2
            // 
            this.labelHint2.BackColor = System.Drawing.Color.Orange;
            this.labelHint2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelHint2.Location = new System.Drawing.Point(69, 3);
            this.labelHint2.Name = "labelHint2";
            this.labelHint2.Size = new System.Drawing.Size(60, 54);
            this.labelHint2.TabIndex = 1;
            this.labelHint2.Text = "🔍";
            this.labelHint2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelHint3
            // 
            this.labelHint3.BackColor = System.Drawing.Color.Pink;
            this.labelHint3.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelHint3.Location = new System.Drawing.Point(135, 3);
            this.labelHint3.Name = "labelHint3";
            this.labelHint3.Size = new System.Drawing.Size(60, 54);
            this.labelHint3.TabIndex = 2;
            this.labelHint3.Text = "⭐";
            this.labelHint3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCurrentQuestion
            // 
            this.labelCurrentQuestion.AutoSize = true;
            this.labelCurrentQuestion.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelCurrentQuestion.ForeColor = System.Drawing.Color.White;
            this.labelCurrentQuestion.Location = new System.Drawing.Point(20, 20);
            this.labelCurrentQuestion.Name = "labelCurrentQuestion";
            this.labelCurrentQuestion.Size = new System.Drawing.Size(100, 28);
            this.labelCurrentQuestion.TabIndex = 0;
            this.labelCurrentQuestion.Text = "Câu hỏi:";
            // 
            // richTextBoxQuestion
            // 
            this.richTextBoxQuestion.BackColor = System.Drawing.Color.White;
            this.richTextBoxQuestion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.richTextBoxQuestion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.richTextBoxQuestion.Location = new System.Drawing.Point(20, 60);
            this.richTextBoxQuestion.Name = "richTextBoxQuestion";
            this.richTextBoxQuestion.Size = new System.Drawing.Size(710, 100);
            this.richTextBoxQuestion.TabIndex = 1;
            this.richTextBoxQuestion.Text = "";
            // 
            // panelAnswerSlots
            // 
            this.panelAnswerSlots.AutoScroll = true;
            this.panelAnswerSlots.BackColor = System.Drawing.Color.LightGray;
            this.panelAnswerSlots.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelAnswerSlots.Location = new System.Drawing.Point(20, 170);
            this.panelAnswerSlots.Name = "panelAnswerSlots";
            this.panelAnswerSlots.Size = new System.Drawing.Size(710, 100);
            this.panelAnswerSlots.TabIndex = 2;
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(540, 390);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(190, 35);
            this.btnSubmit.TabIndex = 4;
            this.btnSubmit.Text = "Gửi Đáp Án";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // labelLives
            // 
            this.labelLives.AutoSize = true;
            this.labelLives.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelLives.ForeColor = System.Drawing.Color.Red;
            this.labelLives.Location = new System.Drawing.Point(20, 430);
            this.labelLives.Name = "labelLives";
            this.labelLives.Size = new System.Drawing.Size(100, 23);
            this.labelLives.TabIndex = 5;
            this.labelLives.Text = "Lượt sai: 5/5";
            // 
            // labelScore
            // 
            this.labelScore.AutoSize = true;
            this.labelScore.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelScore.ForeColor = System.Drawing.Color.Green;
            this.labelScore.Location = new System.Drawing.Point(200, 430);
            this.labelScore.Name = "labelScore";
            this.labelScore.Size = new System.Drawing.Size(70, 23);
            this.labelScore.TabIndex = 6;
            this.labelScore.Text = "Điểm: 0";
            // 
            // labelTime
            // 
            this.labelTime.AutoSize = true;
            this.labelTime.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelTime.ForeColor = System.Drawing.Color.Blue;
            this.labelTime.Location = new System.Drawing.Point(400, 430);
            this.labelTime.Name = "labelTime";
            this.labelTime.Size = new System.Drawing.Size(80, 23);
            this.labelTime.TabIndex = 7;
            this.labelTime.Text = "Thời gian: 20s";
            // 
            // FormPlayGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(774, 524);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormPlayGame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chơi Game";
            this.Load += new System.EventHandler(this.FormPlayGame_Load);
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.panelHints.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.FlowLayoutPanel panelHints;
        private System.Windows.Forms.Label labelHint1;
        private System.Windows.Forms.Label labelHint2;
        private System.Windows.Forms.Label labelHint3;
        private System.Windows.Forms.Label labelCurrentQuestion;
        private System.Windows.Forms.RichTextBox richTextBoxQuestion;
        private System.Windows.Forms.FlowLayoutPanel panelAnswerSlots;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label labelLives;
        private System.Windows.Forms.Label labelScore;
        private System.Windows.Forms.Label labelTime;
        private System.Windows.Forms.Timer timerGame;
    }
}