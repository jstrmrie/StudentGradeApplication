namespace StudentGradeApplication
{
    partial class frmStudentGradeProgram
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
            this.lblName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblMath = new System.Windows.Forms.Label();
            this.lblEnglish = new System.Windows.Forms.Label();
            this.lblGrades = new System.Windows.Forms.Label();
            this.lblFilipino = new System.Windows.Forms.Label();
            this.lblScience = new System.Windows.Forms.Label();
            this.lblHistory = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txtbox_english = new System.Windows.Forms.TextBox();
            this.txtbox_math = new System.Windows.Forms.TextBox();
            this.txtbox_science = new System.Windows.Forms.TextBox();
            this.txtbox_filipino = new System.Windows.Forms.TextBox();
            this.txtbox_history = new System.Windows.Forms.TextBox();
            this.btn_genAverage = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(12, 62);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(55, 17);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name: ";
            this.lblName.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(71, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(248, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "STUDENT GRADE CALCULATOR";
            // 
            // lblMath
            // 
            this.lblMath.AutoSize = true;
            this.lblMath.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMath.Location = new System.Drawing.Point(12, 180);
            this.lblMath.Name = "lblMath";
            this.lblMath.Size = new System.Drawing.Size(48, 17);
            this.lblMath.TabIndex = 2;
            this.lblMath.Text = "Math:";
            // 
            // lblEnglish
            // 
            this.lblEnglish.AutoSize = true;
            this.lblEnglish.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnglish.Location = new System.Drawing.Point(12, 136);
            this.lblEnglish.Name = "lblEnglish";
            this.lblEnglish.Size = new System.Drawing.Size(62, 17);
            this.lblEnglish.TabIndex = 3;
            this.lblEnglish.Text = "English:";
            // 
            // lblGrades
            // 
            this.lblGrades.AutoSize = true;
            this.lblGrades.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrades.Location = new System.Drawing.Point(89, 104);
            this.lblGrades.Name = "lblGrades";
            this.lblGrades.Size = new System.Drawing.Size(55, 17);
            this.lblGrades.TabIndex = 4;
            this.lblGrades.Text = "Grades";
            this.lblGrades.Click += new System.EventHandler(this.label5_Click);
            // 
            // lblFilipino
            // 
            this.lblFilipino.AutoSize = true;
            this.lblFilipino.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilipino.Location = new System.Drawing.Point(12, 265);
            this.lblFilipino.Name = "lblFilipino";
            this.lblFilipino.Size = new System.Drawing.Size(62, 17);
            this.lblFilipino.TabIndex = 5;
            this.lblFilipino.Text = "Filipino:";
            // 
            // lblScience
            // 
            this.lblScience.AutoSize = true;
            this.lblScience.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScience.Location = new System.Drawing.Point(12, 222);
            this.lblScience.Name = "lblScience";
            this.lblScience.Size = new System.Drawing.Size(63, 17);
            this.lblScience.TabIndex = 6;
            this.lblScience.Text = "Science:";
            // 
            // lblHistory
            // 
            this.lblHistory.AutoSize = true;
            this.lblHistory.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistory.Location = new System.Drawing.Point(12, 306);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Size = new System.Drawing.Size(62, 17);
            this.lblHistory.TabIndex = 7;
            this.lblHistory.Text = "History:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(74, 58);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(234, 25);
            this.textBox1.TabIndex = 8;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtbox_english
            // 
            this.txtbox_english.Location = new System.Drawing.Point(74, 134);
            this.txtbox_english.Name = "txtbox_english";
            this.txtbox_english.Size = new System.Drawing.Size(100, 25);
            this.txtbox_english.TabIndex = 8;
            this.txtbox_english.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txtbox_math
            // 
            this.txtbox_math.Location = new System.Drawing.Point(74, 178);
            this.txtbox_math.Name = "txtbox_math";
            this.txtbox_math.Size = new System.Drawing.Size(100, 25);
            this.txtbox_math.TabIndex = 8;
            this.txtbox_math.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // txtbox_science
            // 
            this.txtbox_science.Location = new System.Drawing.Point(74, 220);
            this.txtbox_science.Name = "txtbox_science";
            this.txtbox_science.Size = new System.Drawing.Size(100, 25);
            this.txtbox_science.TabIndex = 8;
            this.txtbox_science.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // txtbox_filipino
            // 
            this.txtbox_filipino.Location = new System.Drawing.Point(74, 263);
            this.txtbox_filipino.Name = "txtbox_filipino";
            this.txtbox_filipino.Size = new System.Drawing.Size(100, 25);
            this.txtbox_filipino.TabIndex = 8;
            this.txtbox_filipino.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // txtbox_history
            // 
            this.txtbox_history.Location = new System.Drawing.Point(74, 304);
            this.txtbox_history.Name = "txtbox_history";
            this.txtbox_history.Size = new System.Drawing.Size(100, 25);
            this.txtbox_history.TabIndex = 8;
            this.txtbox_history.TextChanged += new System.EventHandler(this.textBox6_TextChanged);
            // 
            // btn_genAverage
            // 
            this.btn_genAverage.Location = new System.Drawing.Point(29, 346);
            this.btn_genAverage.Name = "btn_genAverage";
            this.btn_genAverage.Size = new System.Drawing.Size(115, 51);
            this.btn_genAverage.TabIndex = 9;
            this.btn_genAverage.Text = "Generate Average";
            this.btn_genAverage.UseVisualStyleBackColor = true;
            this.btn_genAverage.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblMessage
            // 
            this.lblMessage.Location = new System.Drawing.Point(273, 152);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(192, 149);
            this.lblMessage.TabIndex = 10;
            this.lblMessage.Click += new System.EventHandler(this.lblMessage_Click);
            // 
            // frmStudentGradeProgram
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(603, 409);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btn_genAverage);
            this.Controls.Add(this.txtbox_history);
            this.Controls.Add(this.txtbox_filipino);
            this.Controls.Add(this.txtbox_science);
            this.Controls.Add(this.txtbox_math);
            this.Controls.Add(this.txtbox_english);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lblHistory);
            this.Controls.Add(this.lblScience);
            this.Controls.Add(this.lblFilipino);
            this.Controls.Add(this.lblGrades);
            this.Controls.Add(this.lblEnglish);
            this.Controls.Add(this.lblMath);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblName);
            this.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmStudentGradeProgram";
            this.Text = "Student Grade Application";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblMath;
        private System.Windows.Forms.Label lblEnglish;
        private System.Windows.Forms.Label lblGrades;
        private System.Windows.Forms.Label lblFilipino;
        private System.Windows.Forms.Label lblScience;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox txtbox_english;
        private System.Windows.Forms.TextBox txtbox_math;
        private System.Windows.Forms.TextBox txtbox_science;
        private System.Windows.Forms.TextBox txtbox_filipino;
        private System.Windows.Forms.TextBox txtbox_history;
        private System.Windows.Forms.Button btn_genAverage;
        private System.Windows.Forms.Label lblMessage;
    }
}

