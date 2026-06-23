using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IQTestApp.Forms;
using IQTestApp.Models;
using IQTestApp.Service;
using IQTestApp.Utils;

namespace IQTestApp
{
    public partial class StartTest : ThemedForm
    {
        public List<Question> questions;
        private int minutes = 0;
        private bool _testStarted = false;
        private QuestionService _questionService = new QuestionService();
        private ResultService _resultService = new ResultService();
        public StartTest()
        {
            InitializeComponent();
        }

        protected override void ApplyTheme()
        {

            UITheme.StyleHomeIcon(pbHome);

            label1.Font = UITheme.FontSubtitle;
            label1.ForeColor = UITheme.TextPrimary;
            label1.BackColor = System.Drawing.Color.Transparent;

            UITheme.StylePrimaryButton(btn20Q);
            UITheme.StyleSecondaryButton(btn40Q);
            btn20Q.Size = new System.Drawing.Size(256, 91);
            btn40Q.Size = new System.Drawing.Size(256, 91);

            btnQuitApp.ForeColor = UITheme.TextMuted;
            btnQuitApp.BackColor = System.Drawing.Color.Transparent;

            // Description labels under buttons
            var lbl20Desc = new Label { Text = "20 Questions · 20 Minutes", AutoSize = true,
                Font = UITheme.FontSmall, ForeColor = UITheme.TextMuted, BackColor = System.Drawing.Color.Transparent,
                Location = new System.Drawing.Point(btn20Q.Left, btn20Q.Bottom + 8) };
            var lbl40Desc = new Label { Text = "40 Questions · 40 Minutes", AutoSize = true,
                Font = UITheme.FontSmall, ForeColor = UITheme.TextMuted, BackColor = System.Drawing.Color.Transparent,
                Location = new System.Drawing.Point(btn40Q.Left, btn40Q.Bottom + 8) };
            this.Controls.Add(lbl20Desc);
            this.Controls.Add(lbl40Desc);
        }

        private void btnQuitApp_Click(object sender, EventArgs e)
        {
            if (_testStarted)
            {
                var confirm = MessageBox.Show("A test is in progress. Are you sure you want to quit? Your progress will be lost.", "Quit Test", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes) return;
            }
            else if (!UITheme.ConfirmExit())
            {
                return;
            }
            Application.Exit();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Close();
        }

        private void btn20Q_Click(object sender, EventArgs e)
        {
            string block = _resultService.CanStartTest(UserSession.CurrentUser.ID);
            if (block != null) { UITheme.ShowMessage(block, "Cannot Start Test", "warning"); return; }
            StartQuiz(20);
        }

        private void btn40Q_Click(object sender, EventArgs e)
        {
            string block = _resultService.CanStartTest(UserSession.CurrentUser.ID);
            if (block != null) { UITheme.ShowMessage(block, "Cannot Start Test", "warning"); return; }
            StartQuiz(40);
        }

        private void StartQuiz(int questionCount)
        {
            UserSession.BeginQuiz();
            UserSession.currentUserQuestionIndex = 0;
            UserSession.UserQuestions = new List<Question>();
            UserSession.UserAnswers = new Dictionary<int, string>();
            AddQuestionsToSession(questionCount);
            this.minutes = questionCount;
            _testStarted = true;
            QuizTimerManager.Instance.Reset();
            QuizTimerManager.Instance.OnTimeUp += HandleTimeUp;
            QuizTimerManager.Instance.SetDuration(questionCount);
            QuizTimerManager.Instance.Start();
            ShowNextQuestion();
        }

        private void AddQuestionsToSession(int questionCount)
        {
            // Fetch random questions
            this.questions = _questionService.GetQuestionsForTest(questionCount);
            UserSession.AddQuestions(questions);
        }

        private void ShowNextQuestion()
        {
            if (UserSession.currentUserQuestionIndex < questions.Count)
            {
                Question question = questions[UserSession.currentUserQuestionIndex];

                Form questionForm;

                if (question.Type == "MCQ")
                {
                    questionForm = new MCQ(question);
                }
                else if(question.Type == "FQ")
                {
                    questionForm = new FQ(question);
                }
                else
                {
                    questionForm = new TF(question);
                }

                // Close previous form and show new form
                questionForm.FormClosed += NextQuestion;
                this.Hide(); // Hide the StartTest form
                questionForm.Show(); // Show the question form
            }
            else
            {
                UITheme.ShowMessage("Test completed!", "Success", "success");
                Result resultForm = new Result(minutes);
                resultForm.Show();
                this.Close();
            }
        }

       private void NextQuestion(object sender, FormClosedEventArgs e)
        {
            if (UserSession.IsQuitting) { this.Close(); return; } // abort: clean up
            // Move to next question after closing MCQForm or FQForm
            UserSession.currentUserQuestionIndex++;
            ShowNextQuestion();
        }

        private void HandleTimeUp()
        {
            // Ensure current question form (if any) is closed
            Form activeForm = Form.ActiveForm;
            if (activeForm != null && activeForm != this)
            {
                activeForm.Close();
            }

            // Set current index to end so no more questions are shown
            UserSession.currentUserQuestionIndex = UserSession.UserQuestions.Count;

            // Show the result form
            Result resultForm = new Result(minutes);
            resultForm.Show();

            // Close the StartTest form
            this.Close();
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Close();
        }
    }
}
