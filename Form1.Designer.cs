namespace Hangman___C_
{
    partial class HangmanSpiel
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblWord = new System.Windows.Forms.Label();
            this.lblWrong = new System.Windows.Forms.Label();
            this.lblAttempts = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelKeyboard = new System.Windows.Forms.Panel();
            this.panelHangman = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblWord
            // 
            this.lblWord.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblWord.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWord.Location = new System.Drawing.Point(57, 184);
            this.lblWord.Name = "lblWord";
            this.lblWord.Size = new System.Drawing.Size(359, 63);
            this.lblWord.TabIndex = 0;
            this.lblWord.Text = "label1";
            this.lblWord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWrong
            // 
            this.lblWrong.AutoSize = true;
            this.lblWrong.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblWrong.ForeColor = System.Drawing.Color.Red;
            this.lblWrong.Location = new System.Drawing.Point(150, 298);
            this.lblWrong.Name = "lblWrong";
            this.lblWrong.Size = new System.Drawing.Size(45, 19);
            this.lblWrong.TabIndex = 1;
            this.lblWrong.Text = "label2";
            this.lblWrong.Click += new System.EventHandler(this.lblWrong_Click);
            // 
            // lblAttempts
            // 
            this.lblAttempts.AutoSize = true;
            this.lblAttempts.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblAttempts.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lblAttempts.Location = new System.Drawing.Point(150, 343);
            this.lblAttempts.Name = "lblAttempts";
            this.lblAttempts.Size = new System.Drawing.Size(45, 19);
            this.lblAttempts.TabIndex = 2;
            this.lblAttempts.Text = "label3";
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(105, 327);
            this.btnStart.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(153, 42);
            this.btnStart.TabIndex = 5;
            this.btnStart.Text = "Neues Spiel";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.btnStart);
            this.panel1.Location = new System.Drawing.Point(57, 72);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(359, 392);
            this.panel1.TabIndex = 6;
            // 
            // panelKeyboard
            // 
            this.panelKeyboard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelKeyboard.BackColor = System.Drawing.Color.LightGray;
            this.panelKeyboard.Location = new System.Drawing.Point(57, 473);
            this.panelKeyboard.Name = "panelKeyboard";
            this.panelKeyboard.Size = new System.Drawing.Size(639, 209);
            this.panelKeyboard.TabIndex = 7;
            // 
            // panelHangman
            // 
            this.panelHangman.Location = new System.Drawing.Point(437, 72);
            this.panelHangman.Name = "panelHangman";
            this.panelHangman.Size = new System.Drawing.Size(259, 392);
            this.panelHangman.TabIndex = 8;
            this.panelHangman.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHangman_Paint);
            // 
            // HangmanSpiel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(749, 668);
            this.Controls.Add(this.panelHangman);
            this.Controls.Add(this.panelKeyboard);
            this.Controls.Add(this.lblAttempts);
            this.Controls.Add(this.lblWrong);
            this.Controls.Add(this.lblWord);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "HangmanSpiel";
            this.Text = "Hangman Spiel";
            this.Load += new System.EventHandler(this.HangmanSpiel_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWord;
        private System.Windows.Forms.Label lblWrong;
        private System.Windows.Forms.Label lblAttempts;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelKeyboard;
        private System.Windows.Forms.Panel panelHangman;
    }
}

