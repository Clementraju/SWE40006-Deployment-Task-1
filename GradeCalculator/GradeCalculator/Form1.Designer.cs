namespace GradeCalculator
{
    partial class Form1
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
            label1 = new Label();
            txtStudentName = new TextBox();
            label2 = new Label();
            txtAssignment = new TextBox();
            label3 = new Label();
            txtExam = new TextBox();
            btnCalculate = new Button();
            lblFinalMark = new Label();
            lblGrade = new Label();
            btnSaveJson = new Button();
            btnExportCsv = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(104, 20);
            label1.TabIndex = 0;
            label1.Text = "Student Name";
            label1.Click += label1_Click;
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(166, -3);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(125, 27);
            txtStudentName.TabIndex = 1;
            txtStudentName.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 37);
            label2.Name = "label2";
            label2.Size = new Size(123, 20);
            label2.TabIndex = 2;
            label2.Text = "Assignment Mark";
            // 
            // txtAssignment
            // 
            txtAssignment.Location = new Point(166, 37);
            txtAssignment.Name = "txtAssignment";
            txtAssignment.Size = new Size(125, 27);
            txtAssignment.TabIndex = 3;
            txtAssignment.TextChanged += textBox2_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(0, 81);
            label3.Name = "label3";
            label3.Size = new Size(82, 20);
            label3.TabIndex = 4;
            label3.Text = "Exam Mark";
            // 
            // txtExam
            // 
            txtExam.Location = new Point(166, 81);
            txtExam.Name = "txtExam";
            txtExam.Size = new Size(125, 27);
            txtExam.TabIndex = 5;
            txtExam.TextChanged += textBox3_TextChanged;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(58, 132);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(135, 34);
            btnCalculate.TabIndex = 6;
            btnCalculate.Text = "Calculate Grade";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += button1_Click;
            // 
            // lblFinalMark
            // 
            lblFinalMark.AutoSize = true;
            lblFinalMark.Location = new Point(20, 343);
            lblFinalMark.Name = "lblFinalMark";
            lblFinalMark.Size = new Size(84, 20);
            lblFinalMark.TabIndex = 8;
            lblFinalMark.Text = "Final Mark :";
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.Location = new Point(20, 305);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(56, 20);
            lblGrade.TabIndex = 9;
            lblGrade.Text = "Grade :";
            lblGrade.Click += label5_Click;
            // 
            // btnSaveJson
            // 
            btnSaveJson.Location = new Point(42, 186);
            btnSaveJson.Name = "btnSaveJson";
            btnSaveJson.Size = new Size(167, 29);
            btnSaveJson.TabIndex = 10;
            btnSaveJson.Text = "Save Result as JSON";
            btnSaveJson.UseVisualStyleBackColor = true;
            btnSaveJson.Click += button1_Click_1;
            // 
            // btnExportCsv
            // 
            btnExportCsv.Location = new Point(42, 239);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(167, 29);
            btnExportCsv.TabIndex = 11;
            btnExportCsv.Text = "Export Result as CSV";
            btnExportCsv.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExportCsv);
            Controls.Add(btnSaveJson);
            Controls.Add(lblGrade);
            Controls.Add(lblFinalMark);
            Controls.Add(btnCalculate);
            Controls.Add(txtExam);
            Controls.Add(label3);
            Controls.Add(txtAssignment);
            Controls.Add(label2);
            Controls.Add(txtStudentName);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Student Grade Calculator";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtStudentName;
        private Label label2;
        private TextBox txtAssignment;
        private Label label3;
        private TextBox txtExam;
        private Button btnCalculate;
        private Label lblFinalMark;
        private Label lblGrade;
        private Button btnSaveJson;
        private Button btnExportCsv;
    }
}
