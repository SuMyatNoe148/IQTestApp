using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IQTestApp.Models;
using IQTestApp.Utils;

namespace IQTestApp
{
    public partial class MCQ : Form
    {
        private readonly Question question;
        private string selectedAnswer;

        public MCQ(Question question)
        {
            InitializeComponent();
            this.question = question;
            LoadQuestion();

            this.FormClosed += new FormClosedEventHandler(MCQForm_FormClosed);
        }

        private void LoadQuestion()
        {
            txtQuestion.Text = question.Text;
            // Options are pipe-separated in the database, e.g. "40|42|43|45".
            string[] options = (question.Options ?? string.Empty).Split('|');
            var radios = new[] { radioButton1, radioButton2, radioButton3, radioButton4 };
            for (int i = 0; i < radios.Length; i++)
            {
                radios[i].Text = i < options.Length ? options[i].Trim() : string.Empty;
                radios[i].Visible = i < options.Length;
            }

            // Question Count
            lblQuestionCount.Text = (UserSession.currentUserQuestionIndex + 1) + " of " + UserSession.UserQuestions.Count.ToString();
        }

        private void btnNext_Click_1(object sender, EventArgs e)
        {
            // Get selected answer
            if (radioButton1.Checked) selectedAnswer = radioButton1.Text;
            else if (radioButton2.Checked) selectedAnswer = radioButton2.Text;
            else if (radioButton3.Checked) selectedAnswer = radioButton3.Text;
            else if (radioButton4.Checked) selectedAnswer = radioButton4.Text;

            if (!string.IsNullOrEmpty(selectedAnswer))
            {
                UserSession.SaveAnswer(question.ID, selectedAnswer);
                this.Close();
            }
            else
            {
                UITheme.ShowMessage("Please select an answer.", "Validation Error", "warning");
            }
        }

        private void btnQuitApp_Click(object sender, EventArgs e)
        {
            if (!UITheme.ConfirmExit("Exit the application? Your test progress will be lost.")) return;
            UserSession.AbortQuiz();
            Application.Exit();
        }

        private void MCQ_Load(object sender, EventArgs e)
        {
            QuizTimerManager.Instance.OnTick += UpdateTimerLabel;
            QuizTimerManager.Instance.OnTimeUp += TimeUp;
            UpdateTimerLabel(QuizTimerManager.Instance.RemainingTime);

            pictureBox1.Cursor = Cursors.Hand;
            pictureBox1.Click += ExitToHome;
        }

        private void ExitToHome(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Leave the test and return Home? Your progress will be lost.",
                "Exit Test", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            UserSession.AbortQuiz();
            new Home().Show();
            this.Close();
        }

        private void UpdateTimerLabel(TimeSpan remaining)
        {
            lblTimer.Text = remaining.ToString(@"mm\:ss");
        }

        private void TimeUp()
        {
            UITheme.ShowMessage("Time is up!", "Time Up", "warning");
            this.Close(); // Or go to results form
        }

        private void MCQForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            QuizTimerManager.Instance.OnTick -= UpdateTimerLabel;
            QuizTimerManager.Instance.OnTimeUp -= TimeUp;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
