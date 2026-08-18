using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using CsvHelper;
using Newtonsoft.Json;

namespace GradeCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // Calculate Grade
        private void button1_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtAssignment.Text, out double assignmentMark) ||
                !double.TryParse(txtExam.Text, out double examMark))
            {
                MessageBox.Show("Please enter valid numeric marks.");
                return;
            }

            if (assignmentMark < 0 || assignmentMark > 100 ||
                examMark < 0 || examMark > 100)
            {
                MessageBox.Show("Marks must be between 0 and 100.");
                return;
            }

            double finalMark =
                (assignmentMark * 0.40) +
                (examMark * 0.60);

            string grade = GetGrade(finalMark);

            lblFinalMark.Text =
                "Final Mark: " + finalMark.ToString("F1");

            lblGrade.Text =
                "Grade: " + grade;
        }
        private void btnSaveJson_Click(object sender, EventArgs e)
        {
            GradeResult result = CreateGradeResult();

            if (result == null)
                return;

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json",
                FileName = "GradeResult.json"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                string json =
                    JsonConvert.SerializeObject(
                        result,
                        Formatting.Indented
                    );

                File.WriteAllText(
                    saveDialog.FileName,
                    json
                );

                MessageBox.Show(
                    "Result successfully saved as JSON."
                );
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            GradeResult result = CreateGradeResult();

            if (result == null)
                return;

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = "GradeResult.csv"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                using (var writer =
                    new StreamWriter(saveDialog.FileName))
                using (var csv =
                    new CsvWriter(
                        writer,
                        CultureInfo.InvariantCulture))
                {
                    csv.WriteRecords(
                        new[] { result }
                    );
                }

                MessageBox.Show(
                    "Result successfully exported as CSV."
                );
            }
        }

        private GradeResult CreateGradeResult()
        {
            if (!double.TryParse(
                    txtAssignment.Text,
                    out double assignmentMark) ||
                !double.TryParse(
                    txtExam.Text,
                    out double examMark))
            {
                MessageBox.Show(
                    "Please enter valid numeric marks."
                );

                return null;
            }

            if (assignmentMark < 0 || assignmentMark > 100 ||
                examMark < 0 || examMark > 100)
            {
                MessageBox.Show(
                    "Marks must be between 0 and 100."
                );

                return null;
            }

            double finalMark =
                (assignmentMark * 0.40) +
                (examMark * 0.60);

            return new GradeResult
            {
                StudentName = txtStudentName.Text,
                AssignmentMark = assignmentMark,
                ExamMark = examMark,
                FinalMark = finalMark,
                Grade = GetGrade(finalMark)
            };
        }

        private string GetGrade(double finalMark)
        {
            if (finalMark >= 80)
                return "High Distinction";

            if (finalMark >= 70)
                return "Distinction";

            if (finalMark >= 60)
                return "Credit";

            if (finalMark >= 50)
                return "Pass";

            return "Fail";
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
        }
    }
}