namespace Client
{
    partial class ClientForm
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
            lblNumber = new Label();
            lblAnswer = new Label();
            txtNumber = new TextBox();
            txtAnswer = new TextBox();
            btnGuess = new Button();
            lblGuessNumber = new Label();
            SuspendLayout();
            // 
            // lblNumber
            // 
            lblNumber.AutoSize = true;
            lblNumber.BackColor = Color.Transparent;
            lblNumber.Font = new Font("Curlz MT", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNumber.Location = new Point(84, 84);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(92, 31);
            lblNumber.TabIndex = 0;
            lblNumber.Text = "Number:";
            // 
            // lblAnswer
            // 
            lblAnswer.AutoSize = true;
            lblAnswer.BackColor = Color.Transparent;
            lblAnswer.Font = new Font("Curlz MT", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAnswer.Location = new Point(84, 135);
            lblAnswer.Name = "lblAnswer";
            lblAnswer.Size = new Size(85, 31);
            lblAnswer.TabIndex = 1;
            lblAnswer.Text = "Answer:";
            // 
            // txtNumber
            // 
            txtNumber.Font = new Font("Curlz MT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNumber.Location = new Point(178, 84);
            txtNumber.Multiline = true;
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(154, 36);
            txtNumber.TabIndex = 2;
            // 
            // txtAnswer
            // 
            txtAnswer.BackColor = SystemColors.Window;
            txtAnswer.Font = new Font("Curlz MT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAnswer.Location = new Point(178, 135);
            txtAnswer.Multiline = true;
            txtAnswer.Name = "txtAnswer";
            txtAnswer.ReadOnly = true;
            txtAnswer.Size = new Size(258, 42);
            txtAnswer.TabIndex = 3;
            // 
            // btnGuess
            // 
            btnGuess.Font = new Font("Curlz MT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuess.Location = new Point(237, 206);
            btnGuess.Name = "btnGuess";
            btnGuess.Size = new Size(95, 38);
            btnGuess.TabIndex = 4;
            btnGuess.Text = "Guess";
            btnGuess.UseVisualStyleBackColor = true;
            btnGuess.Click += btnSend_Click;
            // 
            // lblGuessNumber
            // 
            lblGuessNumber.AutoSize = true;
            lblGuessNumber.BackColor = Color.Transparent;
            lblGuessNumber.Font = new Font("Curlz MT", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGuessNumber.Location = new Point(200, 26);
            lblGuessNumber.Name = "lblGuessNumber";
            lblGuessNumber.Size = new Size(196, 40);
            lblGuessNumber.TabIndex = 5;
            lblGuessNumber.Text = "Guess Number";
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._360_F_764971346_UWnWBvmGqINw3LyDFDH7RBYOWDN7Qij0;
            ClientSize = new Size(557, 322);
            Controls.Add(lblGuessNumber);
            Controls.Add(btnGuess);
            Controls.Add(txtAnswer);
            Controls.Add(txtNumber);
            Controls.Add(lblAnswer);
            Controls.Add(lblNumber);
            Name = "ClientForm";
            Text = "Form1";
            FormClosing += ClientForm_FormClosing;
            Load += Client_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNumber;
        private Label lblAnswer;
        private TextBox txtNumber;
        private TextBox txtAnswer;
        private Button btnGuess;
        private Label lblGuessNumber;
    }
}
