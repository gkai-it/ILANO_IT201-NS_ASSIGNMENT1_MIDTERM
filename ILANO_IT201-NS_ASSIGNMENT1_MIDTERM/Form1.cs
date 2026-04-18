using System;
using System.Windows.Forms;

namespace ILANO_IT201_NS_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            ComputeGrades();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAllFields();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ComputeGrades()
        {
            try
            {
                double prelim = ComputePrelimGrade();
                double midterm = ComputeMidtermGrade();
                double finals = ComputeFinalsGrade();
                double finalGrade = (prelim * 0.33) + (midterm * 0.33) + (finals * 0.33);

                txtPrelimResult.Text = prelim.ToString("F2");
                txtMidtermResult.Text = midterm.ToString("F2");
                txtFinalsResult.Text = finals.ToString("F2");
                txtFinalGradeResult.Text = finalGrade.ToString("F2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error computing grades: " + ex.Message);
            }
        }

        private double ComputePrelimGrade()
        {
            double classPerf = CalculateGroupAverage(
                CalculateAssessmentPercentage(GetInputValue(txtPrelimAssn1Score), GetInputValue(txtPrelimAssn1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtPrelimAssn2Score), GetInputValue(txtPrelimAssn2Total)),
                CalculateAssessmentPercentage(GetInputValue(txtPrelimSeat1Score), GetInputValue(txtPrelimSeat1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtPrelimSeat2Score), GetInputValue(txtPrelimSeat2Total)),
                CalculateAssessmentPercentage(GetInputValue(txtPrelimRec1Score), GetInputValue(txtPrelimRec1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtPrelimRec2Score), GetInputValue(txtPrelimRec2Total))
            );

            double labExercise = CalculateGroupAverage(
                CalculateAssessmentPercentage(GetInputValue(txtPrelimLab1Score), GetInputValue(txtPrelimLab1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtPrelimLab2Score), GetInputValue(txtPrelimLab2Total)),
                CalculateAssessmentPercentage(GetInputValue(txtPrelimLab3Score), GetInputValue(txtPrelimLab3Total)),
                CalculateAssessmentPercentage(GetInputValue(txtPrelimLab4Score), GetInputValue(txtPrelimLab4Total))
            );

            double quizzes = CalculateGroupAverage(
                CalculateAssessmentPercentage(GetInputValue(txtPrelimQuiz1Score), GetInputValue(txtPrelimQuiz1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtPrelimQuiz2Score), GetInputValue(txtPrelimQuiz2Total)),
                CalculateAssessmentPercentage(GetInputValue(txtPrelimQuiz3Score), GetInputValue(txtPrelimQuiz3Total))
            );

            double labExam = CalculateGroupAverage(
                CalculateAssessmentPercentage(GetInputValue(txtPrelimLabExam1Score), GetInputValue(txtPrelimLabExam1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtPrelimLabExam2Score), GetInputValue(txtPrelimLabExam2Total))
            );

            double writtenExam = CalculateAssessmentPercentage(
                GetInputValue(txtPrelimMidtermExamScore), 
                GetInputValue(txtPrelimMidtermExamTotal)
            );

            return (classPerf * 0.10) + (labExercise * 0.10) + (quizzes * 0.20) + 
                   (labExam * 0.20) + (writtenExam * 0.40);
        }

        private double ComputeMidtermGrade()
        {
            double classPerf = CalculateGroupAverage(
                CalculateAssessmentPercentage(GetInputValue(txtMidtermAssn1Score), GetInputValue(txtMidtermAssn1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtMidtermAssn2Score), GetInputValue(txtMidtermAssn2Total)),
                CalculateAssessmentPercentage(GetInputValue(txtMidtermSeat1Score), GetInputValue(txtMidtermSeat1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtMidtermSeat2Score), GetInputValue(txtMidtermSeat2Total)),
                CalculateAssessmentPercentage(GetInputValue(txtMidtermRec1Score), GetInputValue(txtMidtermRec1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtMidtermRec2Score), GetInputValue(txtMidtermRec2Total))
            );

            double labExercise = CalculateGroupAverage(
                CalculateAssessmentPercentage(GetInputValue(txtMidtermLab1Score), GetInputValue(txtMidtermLab1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtMidtermLab2Score), GetInputValue(txtMidtermLab2Total)),
                CalculateAssessmentPercentage(GetInputValue(txtMidtermLab3Score), GetInputValue(txtMidtermLab3Total)),
                CalculateAssessmentPercentage(GetInputValue(txtMidtermLab4Score), GetInputValue(txtMidtermLab4Total))
            );

            double quizzes = CalculateGroupAverage(
                CalculateAssessmentPercentage(GetInputValue(txtMidtermQuiz1Score), GetInputValue(txtMidtermQuiz1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtMidtermQuiz2Score), GetInputValue(txtMidtermQuiz2Total)),
                CalculateAssessmentPercentage(GetInputValue(txtMidtermQuiz3Score), GetInputValue(txtMidtermQuiz3Total))
            );

            double labExam = CalculateGroupAverage(
                CalculateAssessmentPercentage(GetInputValue(txtMidtermLabExam1Score), GetInputValue(txtMidtermLabExam1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtMidtermLabExam2Score), GetInputValue(txtMidtermLabExam2Total))
            );

            double writtenExam = CalculateAssessmentPercentage(
                GetInputValue(txtMidtermFinalExamScore), 
                GetInputValue(txtMidtermFinalExamTotal)
            );

            return (classPerf * 0.10) + (labExercise * 0.10) + (quizzes * 0.20) + 
                   (labExam * 0.20) + (writtenExam * 0.40);
        }

        private double ComputeFinalsGrade()
        {
            double classPerf = CalculateGroupAverage(
                CalculateAssessmentPercentage(GetInputValue(txtFinalsAssn1Score), GetInputValue(txtFinalsAssn1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtFinalsAssn2Score), GetInputValue(txtFinalsAssn2Total)),
                CalculateAssessmentPercentage(GetInputValue(txtFinalsSeat1Score), GetInputValue(txtFinalsSeat1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtFinalsSeat2Score), GetInputValue(txtFinalsSeat2Total)),
                CalculateAssessmentPercentage(GetInputValue(txtFinalsRec1Score), GetInputValue(txtFinalsRec1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtFinalsRec2Score), GetInputValue(txtFinalsRec2Total))
            );

            double labExercise = CalculateGroupAverage(
                CalculateAssessmentPercentage(GetInputValue(txtFinalsLab1Score), GetInputValue(txtFinalsLab1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtFinalsLab2Score), GetInputValue(txtFinalsLab2Total)),
                CalculateAssessmentPercentage(GetInputValue(txtFinalsLab3Score), GetInputValue(txtFinalsLab3Total)),
                CalculateAssessmentPercentage(GetInputValue(txtFinalsLab4Score), GetInputValue(txtFinalsLab4Total))
            );

            double quizzes = CalculateGroupAverage(
                CalculateAssessmentPercentage(GetInputValue(txtFinalsQuiz1Score), GetInputValue(txtFinalsQuiz1Total)),
                CalculateAssessmentPercentage(GetInputValue(txtFinalsQuiz2Score), GetInputValue(txtFinalsQuiz2Total)),
                CalculateAssessmentPercentage(GetInputValue(txtFinalsQuiz3Score), GetInputValue(txtFinalsQuiz3Total))
            );

            double finalProject = CalculateGroupAverage(
                CalculateAssessmentPercentage(GetInputValue(txtFinalsPresentationScore), GetInputValue(txtFinalsPresentationTotal)),
                CalculateAssessmentPercentage(GetInputValue(txtFinalsManuscriptScore), GetInputValue(txtFinalsManuscriptTotal))
            );

            double writtenExam = CalculateAssessmentPercentage(
                GetInputValue(txtFinalsFinalExamScore), 
                GetInputValue(txtFinalsFinalExamTotal)
            );

            return (classPerf * 0.05) + (labExercise * 0.10) + (quizzes * 0.20) + 
                   (finalProject * 0.25) + (writtenExam * 0.40);
        }

        private double CalculateAssessmentPercentage(double score, double total)
        {
            if (total == 0)
                throw new DivideByZeroException("Total score cannot be zero.");

            if (score > total)
                throw new ArgumentException("Score cannot be greater than Total.");

            if (score < 0 || total < 0)
                throw new ArgumentException("Values must not be negative.");

            return (score / total) * 60 + 40;
        }

        private double CalculateGroupAverage(params double[] percentages)
        {
            if (percentages.Length == 0)
                return 0;

            double sum = 0;
            for (int i = 0; i < percentages.Length; i++)
            {
                sum += percentages[i];
            }

            return sum / percentages.Length;
        }

        private double GetInputValue(TextBox textBox)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                    return 0;

                return double.Parse(textBox.Text);
            }
            catch (FormatException)
            {
                throw new FormatException($"Please enter valid numbers in {textBox.Name}.");
            }
        }

        private void ClearAllFields()
        {
            try
            {
                // Clear Prelim fields
                txtPrelimAssn1Score.Clear();
                txtPrelimAssn1Total.Clear();
                txtPrelimAssn2Score.Clear();
                txtPrelimAssn2Total.Clear();
                txtPrelimSeat1Score.Clear();
                txtPrelimSeat1Total.Clear();
                txtPrelimSeat2Score.Clear();
                txtPrelimSeat2Total.Clear();
                txtPrelimRec1Score.Clear();
                txtPrelimRec1Total.Clear();
                txtPrelimRec2Score.Clear();
                txtPrelimRec2Total.Clear();
                txtPrelimLab1Score.Clear();
                txtPrelimLab1Total.Clear();
                txtPrelimLab2Score.Clear();
                txtPrelimLab2Total.Clear();
                txtPrelimLab3Score.Clear();
                txtPrelimLab3Total.Clear();
                txtPrelimLab4Score.Clear();
                txtPrelimLab4Total.Clear();
                txtPrelimQuiz1Score.Clear();
                txtPrelimQuiz1Total.Clear();
                txtPrelimQuiz2Score.Clear();
                txtPrelimQuiz2Total.Clear();
                txtPrelimQuiz3Score.Clear();
                txtPrelimQuiz3Total.Clear();
                txtPrelimLabExam1Score.Clear();
                txtPrelimLabExam1Total.Clear();
                txtPrelimLabExam2Score.Clear();
                txtPrelimLabExam2Total.Clear();
                txtPrelimMidtermExamScore.Clear();
                txtPrelimMidtermExamTotal.Clear();

                // Clear Midterm fields
                txtMidtermAssn1Score.Clear();
                txtMidtermAssn1Total.Clear();
                txtMidtermAssn2Score.Clear();
                txtMidtermAssn2Total.Clear();
                txtMidtermSeat1Score.Clear();
                txtMidtermSeat1Total.Clear();
                txtMidtermSeat2Score.Clear();
                txtMidtermSeat2Total.Clear();
                txtMidtermRec1Score.Clear();
                txtMidtermRec1Total.Clear();
                txtMidtermRec2Score.Clear();
                txtMidtermRec2Total.Clear();
                txtMidtermLab1Score.Clear();
                txtMidtermLab1Total.Clear();
                txtMidtermLab2Score.Clear();
                txtMidtermLab2Total.Clear();
                txtMidtermLab3Score.Clear();
                txtMidtermLab3Total.Clear();
                txtMidtermLab4Score.Clear();
                txtMidtermLab4Total.Clear();
                txtMidtermQuiz1Score.Clear();
                txtMidtermQuiz1Total.Clear();
                txtMidtermQuiz2Score.Clear();
                txtMidtermQuiz2Total.Clear();
                txtMidtermQuiz3Score.Clear();
                txtMidtermQuiz3Total.Clear();
                txtMidtermLabExam1Score.Clear();
                txtMidtermLabExam1Total.Clear();
                txtMidtermLabExam2Score.Clear();
                txtMidtermLabExam2Total.Clear();
                txtMidtermFinalExamScore.Clear();
                txtMidtermFinalExamTotal.Clear();

                // Clear Finals fields
                txtFinalsAssn1Score.Clear();
                txtFinalsAssn1Total.Clear();
                txtFinalsAssn2Score.Clear();
                txtFinalsAssn2Total.Clear();
                txtFinalsSeat1Score.Clear();
                txtFinalsSeat1Total.Clear();
                txtFinalsSeat2Score.Clear();
                txtFinalsSeat2Total.Clear();
                txtFinalsRec1Score.Clear();
                txtFinalsRec1Total.Clear();
                txtFinalsRec2Score.Clear();
                txtFinalsRec2Total.Clear();
                txtFinalsLab1Score.Clear();
                txtFinalsLab1Total.Clear();
                txtFinalsLab2Score.Clear();
                txtFinalsLab2Total.Clear();
                txtFinalsLab3Score.Clear();
                txtFinalsLab3Total.Clear();
                txtFinalsLab4Score.Clear();
                txtFinalsLab4Total.Clear();
                txtFinalsQuiz1Score.Clear();
                txtFinalsQuiz1Total.Clear();
                txtFinalsQuiz2Score.Clear();
                txtFinalsQuiz2Total.Clear();
                txtFinalsQuiz3Score.Clear();
                txtFinalsQuiz3Total.Clear();
                txtFinalsPresentationScore.Clear();
                txtFinalsPresentationTotal.Clear();
                txtFinalsManuscriptScore.Clear();
                txtFinalsManuscriptTotal.Clear();
                txtFinalsFinalExamScore.Clear();
                txtFinalsFinalExamTotal.Clear();

                // Clear results
                txtPrelimResult.Clear();
                txtMidtermResult.Clear();
                txtFinalsResult.Clear();
                txtFinalGradeResult.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing fields: " + ex.Message);
            }
        }
    }
}
