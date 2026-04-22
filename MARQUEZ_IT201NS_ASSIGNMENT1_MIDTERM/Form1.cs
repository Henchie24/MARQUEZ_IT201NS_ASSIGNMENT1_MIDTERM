using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MARQUEZ_IT201NS_ASSIGNMENT1_MIDTERM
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

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                double prelimClassPerformance = ComputeGroupAverage(
                    new TextBox[] { txtPreAss1, txtPreAss2, txtPreSea1, txtPreSea2, txtPreRec, txtPrlmRect2 },
                    txtPreClaPerTot,
                    "Prelim Class Performance");

                double prelimLabExercise = ComputeGroupAverage(
                    new TextBox[] { txtPreLab1, txtPreLab2, txtPreLab3, txtPreLab4 },
                    txtPreLabExeTot,
                    "Prelim Laboratory Exercise");

                double prelimQuizzes = ComputeGroupAverage(
                    new TextBox[] { txtPreQui1, txtPreQui2, txtPreQui3 },
                    txtPreQuiTot,
                    "Prelim Quizzes");

                double prelimLabExam = ComputeGroupAverage(
                    new TextBox[] { txtPreLabExa1, txtPreLabExa2 },
                    txtPreLabExaTot,
                    "Prelim Lab Exam");

                double prelimWrittenExam = ComputeSingleAssessment(txtPreWriExa, txtPreWriExaTot, "Prelim Written Exam");

                double prelimGrade = (prelimClassPerformance * 0.10)
                    + (prelimLabExercise * 0.10)
                    + (prelimQuizzes * 0.20)
                    + (prelimLabExam * 0.20)
                    + (prelimWrittenExam * 0.40);

                double midtermClassPerformance = ComputeGroupAverage(
                    new TextBox[] { txtMidAss1, txtMidAss2, txtMidSea1, txtMidSea2, txtMidRec },
                    txtMidClaPerTot,
                    "Midterm Class Performance");

                double midtermLabExercise = ComputeGroupAverage(
                    new TextBox[] { txtMidLab1, txtMidLab2, txtMidLab3, txtMidLab4 },
                    txtMidLabExeTot,
                    "Midterm Laboratory Exercise");

                double midtermQuizzes = ComputeGroupAverage(
                    new TextBox[] { txtMidQui1, txtMidQui2, txtMidQui3 },
                    txtMidQuiTot,
                    "Midterm Quizzes");

                double midtermLabExam = ComputeGroupAverage(
                    new TextBox[] { txtMidLabExa1, txtMidLabExa2 },
                    txtMidLabExaTot,
                    "Midterm Lab Exam");

                double midtermWrittenExam = ComputeSingleAssessment(txtMidWriExa, txtMidWriExaTot, "Midterm Written Exam");

                double midtermGrade = (midtermClassPerformance * 0.10)
                    + (midtermLabExercise * 0.10)
                    + (midtermQuizzes * 0.20)
                    + (midtermLabExam * 0.20)
                    + (midtermWrittenExam * 0.40);

                double finalsClassPerformance = ComputeGroupAverage(
                    new TextBox[] { txtFinAss1, txtFinAss2, txtFinSea1, txtFinSea2, txtFinRec },
                    txtFinClaPerTot,
                    "Finals Class Performance");

                double finalsLabExercise = ComputeGroupAverage(
                    new TextBox[] { txtFinLab1, txtFinLab2, txtFinLab3, txtFinLab4 },
                    txtFinLabExeTot,
                    "Finals Laboratory Exercise");

                double finalsQuizzes = ComputeGroupAverage(
                    new TextBox[] { txtFinQui1, txtFinQui2, txtFinQui3 },
                    txtFinQuiTot,
                    "Finals Quizzes");

                // Uses existing two-item finals group (Lab Exam 1 and 2) as Final Project equivalent.
                double finalsProject = ComputeGroupAverage(
                    new TextBox[] { txtFinLabExa1, txtFinLabExa2 },
                    txtFinLabExaTot,
                    "Finals Final Project");

                double finalsWrittenExam = ComputeSingleAssessment(txtFinWriExa, txtFinWriExaTot, "Finals Written Exam");

                double finalsGrade = (finalsClassPerformance * 0.05)
                    + (finalsLabExercise * 0.10)
                    + (finalsQuizzes * 0.20)
                    + (finalsProject * 0.25)
                    + (finalsWrittenExam * 0.40);

                double finalGrade = (prelimGrade * 0.33) + (midtermGrade * 0.33) + (finalsGrade * 0.33);
                txtOveGra.Text = finalGrade.ToString("0.00");
            }
            catch (FormatException) { MessageBox.Show("Please enter valid numbers."); }
            catch (DivideByZeroException) { MessageBox.Show("Total score cannot be zero."); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (Control ctr in this.Controls)
            {
                if (ctr is TextBox)
                {
                    ctr.Text = "";
                }

                if (ctr is GroupBox)
                {
                    foreach (Control childCtr in ctr.Controls)
                    {
                        if (childCtr is TextBox)
                        {
                            childCtr.Text = "";
                        }
                    }
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
                        Application.Exit();
        }

        private void txtPreClaPerTot_TextChanged(object sender, EventArgs e)
        {

        }

        private double ParseScore(TextBox txtScore, string assessmentName)
        {
            string input = txtScore.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                input = "0";
                txtScore.Text = "0";
            }

            double score = double.Parse(input);

            // Nested if required by task instructions.
            if (score < 0)
            {
                if (assessmentName.Contains("Exam"))
                {
                    throw new Exception($"{assessmentName}: exam score must not be negative.");
                }
                else
                {
                    throw new Exception($"{assessmentName}: score must not be negative.");
                }
            }

            return score;
        }

        private double ComputeGroupAverage(TextBox[] scoreBoxes, TextBox totalOutputBox, string groupName)
        {
            double[] scores = new double[scoreBoxes.Length];
            double groupRawTotal = 0;

            for (int i = 0; i < scoreBoxes.Length; i++)
            {
                scores[i] = ParseScore(scoreBoxes[i], $"{groupName} {i + 1}");
                groupRawTotal += scores[i];
            }

            if (groupRawTotal == 0)
            {
                throw new DivideByZeroException();
            }

            totalOutputBox.Text = groupRawTotal.ToString("0.00");

            double percentageSum = 0;
            for (int i = 0; i < scores.Length; i++)
            {
                if (scores[i] > groupRawTotal)
                {
                    throw new Exception($"{groupName}: score cannot be greater than total.");
                }

                percentageSum += (scores[i] / groupRawTotal) * 60 + 40;
            }

            return percentageSum / scores.Length;
        }

        private double ComputeSingleAssessment(TextBox scoreBox, TextBox totalOutputBox, string assessmentName)
        {
            double score = ParseScore(scoreBox, assessmentName);

            // With current UI there is no editable total-per-item field for single exams.
            // Assume 100 as the total score for a single assessment.
            double total = 100;
            if (score > total)
            {
                throw new Exception($"{assessmentName}: score cannot be greater than total.");
            }

            totalOutputBox.Text = total.ToString("0.00");
            return (score / total) * 60 + 40;
        }
    }
}