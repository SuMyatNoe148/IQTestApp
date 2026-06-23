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
    public partial class FQ : Form
    {
        private readonly Question question;
        public FQ(Question question)
        {
            InitializeComponent();
            this.question = question;
            LoadQuestion();

            this.FormClosed += new FormClosedEventHandler(FQForm_FormClosed);
        }

        private void LoadQuestion()
        {
            txtQuestion.Text = question.Text;
            txtQuestion.SelectAll();
            txtQuestion.SelectionAlignment = HorizontalAlignment.Center;
            // Question Count
            lblQuestionCount.Text = (UserSession.currentUserQuestionIndex + 1) + " of " + UserSession.UserQuestions.Count.ToString();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            string userAnswer = txtFQ.Text.Trim();
            if (!string.IsNullOrEmpty(userAnswer))
            {
                UserSession.SaveAnswer(question.ID, userAnswer);
                this.Close();
            }
            else
            {
                UITheme.ShowMessage("Please enter an answer.", "Validation Error", "warning");
            }
        }

        private void btnQuitApp_Click(object sender, EventArgs e)
        {
            if (!UITheme.ConfirmExit("Exit the application? Your test progress will be lost.")) return;
            UserSession.AbortQuiz();
            Application.Exit();
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Leave the test and return Home? Your progress will be lost.",
                "Exit Test", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            UserSession.AbortQuiz();
            new Home().Show();
            this.Close();
        }

        private void txtQuestion_TextChanged(object sender, EventArgs e)
        {

        }
        private void FQ_Load(object sender, EventArgs e)
        {
            QuizTimerManager.Instance.OnTick += UpdateTimerLabel;
            QuizTimerManager.Instance.OnTimeUp += TimeUp;
            UpdateTimerLabel(QuizTimerManager.Instance.RemainingTime);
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

        private void FQForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            QuizTimerManager.Instance.OnTick -= UpdateTimerLabel;
            QuizTimerManager.Instance.OnTimeUp -= TimeUp;
        }

    }
}
