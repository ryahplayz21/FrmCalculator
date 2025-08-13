namespace FrmCalculator
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.LabelFirst = new System.Windows.Forms.Label();
            this.textBoxNum1 = new System.Windows.Forms.TextBox();
            this.cbOperator = new System.Windows.Forms.ComboBox();
            this.textBoxNum2 = new System.Windows.Forms.TextBox();
            this.LabelSecond = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.LabelAnswer = new System.Windows.Forms.Label();
            this.button1Cal = new System.Windows.Forms.Button();
            this.lblDisplayTotal = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // LabelFirst
            // 
            this.LabelFirst.AutoSize = true;
            this.LabelFirst.BackColor = System.Drawing.Color.Lime;
            this.LabelFirst.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelFirst.Location = new System.Drawing.Point(21, 57);
            this.LabelFirst.Name = "LabelFirst";
            this.LabelFirst.Size = new System.Drawing.Size(120, 16);
            this.LabelFirst.TabIndex = 0;
            this.LabelFirst.Text = "Enter First Number:";
            this.LabelFirst.Click += new System.EventHandler(this.label1_Click);
            // 
            // textBoxNum1
            // 
            this.textBoxNum1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.textBoxNum1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxNum1.Location = new System.Drawing.Point(149, 57);
            this.textBoxNum1.Multiline = true;
            this.textBoxNum1.Name = "textBoxNum1";
            this.textBoxNum1.Size = new System.Drawing.Size(139, 22);
            this.textBoxNum1.TabIndex = 1;
            this.textBoxNum1.TextChanged += new System.EventHandler(this.textBoxNum1_TextChanged);
            // 
            // cbOperator
            // 
            this.cbOperator.BackColor = System.Drawing.Color.Fuchsia;
            this.cbOperator.DisplayMember = "+";
            this.cbOperator.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOperator.FormattingEnabled = true;
            this.cbOperator.Location = new System.Drawing.Point(151, 98);
            this.cbOperator.Name = "cbOperator";
            this.cbOperator.Size = new System.Drawing.Size(86, 27);
            this.cbOperator.TabIndex = 2;
            this.cbOperator.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // textBoxNum2
            // 
            this.textBoxNum2.BackColor = System.Drawing.Color.IndianRed;
            this.textBoxNum2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxNum2.Location = new System.Drawing.Point(149, 143);
            this.textBoxNum2.Multiline = true;
            this.textBoxNum2.Name = "textBoxNum2";
            this.textBoxNum2.Size = new System.Drawing.Size(139, 22);
            this.textBoxNum2.TabIndex = 4;
            this.textBoxNum2.TextChanged += new System.EventHandler(this.textBoxNum2_TextChanged);
            // 
            // LabelSecond
            // 
            this.LabelSecond.AutoSize = true;
            this.LabelSecond.BackColor = System.Drawing.Color.White;
            this.LabelSecond.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelSecond.Location = new System.Drawing.Point(21, 149);
            this.LabelSecond.Name = "LabelSecond";
            this.LabelSecond.Size = new System.Drawing.Size(122, 16);
            this.LabelSecond.TabIndex = 3;
            this.LabelSecond.Text = "Enter Second Num:";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // LabelAnswer
            // 
            this.LabelAnswer.AutoSize = true;
            this.LabelAnswer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.LabelAnswer.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelAnswer.Location = new System.Drawing.Point(38, 186);
            this.LabelAnswer.Name = "LabelAnswer";
            this.LabelAnswer.Size = new System.Drawing.Size(89, 25);
            this.LabelAnswer.TabIndex = 6;
            this.LabelAnswer.Text = "Answer:";
            this.LabelAnswer.Click += new System.EventHandler(this.LabelAnswer_Click);
            // 
            // button1Cal
            // 
            this.button1Cal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.button1Cal.Location = new System.Drawing.Point(91, 235);
            this.button1Cal.Name = "button1Cal";
            this.button1Cal.Size = new System.Drawing.Size(109, 49);
            this.button1Cal.TabIndex = 8;
            this.button1Cal.Text = "CALCULATE";
            this.button1Cal.UseVisualStyleBackColor = false;
            this.button1Cal.Click += new System.EventHandler(this.button1Cal_Click);
            // 
            // lblDisplayTotal
            // 
            this.lblDisplayTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblDisplayTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDisplayTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisplayTotal.Location = new System.Drawing.Point(133, 186);
            this.lblDisplayTotal.Name = "lblDisplayTotal";
            this.lblDisplayTotal.Size = new System.Drawing.Size(137, 46);
            this.lblDisplayTotal.TabIndex = 9;
            this.lblDisplayTotal.Click += new System.EventHandler(this.lblDisplayTotal_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(303, 344);
            this.Controls.Add(this.lblDisplayTotal);
            this.Controls.Add(this.button1Cal);
            this.Controls.Add(this.LabelAnswer);
            this.Controls.Add(this.textBoxNum2);
            this.Controls.Add(this.LabelSecond);
            this.Controls.Add(this.cbOperator);
            this.Controls.Add(this.textBoxNum1);
            this.Controls.Add(this.LabelFirst);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LabelFirst;
        private System.Windows.Forms.TextBox textBoxNum1;
        private System.Windows.Forms.ComboBox cbOperator;
        private System.Windows.Forms.TextBox textBoxNum2;
        private System.Windows.Forms.Label LabelSecond;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label LabelAnswer;
        private System.Windows.Forms.Button button1Cal;
        private System.Windows.Forms.Label lblDisplayTotal;
    }
}

