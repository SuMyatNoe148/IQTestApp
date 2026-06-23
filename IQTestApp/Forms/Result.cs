using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IQTestApp.Service;
using IQTestApp.Utils;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using Font = iTextSharp.text.Font;

namespace IQTestApp.Forms
{
    public partial class Result : ThemedForm
    {
        private int minutes = 0;
        private int score = 0;
        private int iqScore = 0;
        private string _grade;
        private ResultService service;
        private readonly string ADescription = "The best possible grade you can get. Exceptional performance and understanding.";
        private readonly string BDescription = "Above average. Shows a solid grasp of the concepts and a good level of knowledge.";
        private readonly string CDescription = "Acceptable. A passing grade indicating a foundational knowledge of the subject matter.";
        private readonly string DDescription = "Further study recommended. Additional effort is needed to master the concepts covered.";

        public Result(int minutes)
        {
            InitializeComponent();
            this.minutes = minutes;
            service = new ResultService();
            score = service.CalculateScore();
            int totalQuestions = UserSession.UserQuestions.Count;
            iqScore = service.CalculateIQScore(score, totalQuestions);
            string grade = service.DetermineGrade(score, totalQuestions);
            UpdateScoreInfo(minutes);
            ApplyGradeToUI(grade);
            label3.Text = score.ToString();
            AddIQScoreLabel();
            service.InsertResult(UserSession.CurrentUser.ID, score, grade);
            _grade = grade;
        }

        protected override void ApplyTheme() { ApplyTheme(_grade); }

        private void ApplyTheme(string grade)
        {

            // Inline logo (click to return Home)
            var logoPb = new PictureBox
            {
                Size = new System.Drawing.Size(120, 40),
                Location = new System.Drawing.Point(12, 12),
                BackColor = System.Drawing.Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = UITheme.CreateLogoInline(120, 40),
                Cursor = Cursors.Hand
            };
            logoPb.Click += (s, e) => { new Home().Show(); this.Close(); };
            this.Controls.Add(logoPb);
            logoPb.BringToFront();

            // Grade color coding
            System.Drawing.Color gradeColor;
            if (grade == "A")      gradeColor = UITheme.Success;
            else if (grade == "B") gradeColor = UITheme.AccentSoft;
            else if (grade == "C") gradeColor = UITheme.Gold;
            else                   gradeColor = UITheme.Danger;
            lblGrade.ForeColor = gradeColor;
            lblGrade.BackColor = System.Drawing.Color.Transparent;
            lblGrade.Font = new System.Drawing.Font("Segoe UI", 52f, System.Drawing.FontStyle.Bold);

            label2.Font = UITheme.FontSubtitle;
            label2.ForeColor = UITheme.TextPrimary;
            label2.BackColor = System.Drawing.Color.Transparent;

            label3.Font = new System.Drawing.Font("Segoe UI", 22f, System.Drawing.FontStyle.Bold);
            label3.ForeColor = UITheme.Gold;
            label3.BackColor = System.Drawing.Color.Transparent;

            panel1.BackColor = System.Drawing.Color.FromArgb(30, 99, 102, 241);
            lblGradeDescription.ForeColor = UITheme.TextMuted;
            lblGradeDescription.Font = UITheme.FontBody;
            lblGradeDescription.BackColor = System.Drawing.Color.Transparent;

            foreach (Control c in this.Controls)
            {
                if (c is Label && c != lblGrade && c != label2 && c != label3 && c != btnQuitApp)
                { Label lbl = (Label)c; lbl.ForeColor = UITheme.TextMuted; lbl.BackColor = System.Drawing.Color.Transparent; }
                if (c is Button) UITheme.StylePrimaryButton((Button)c);
            }

            btnQuitApp.ForeColor = UITheme.TextMuted;
            btnQuitApp.BackColor = System.Drawing.Color.Transparent;
            label1.ForeColor = UITheme.AccentSoft;
            label1.BackColor = System.Drawing.Color.Transparent;
        }

        private void AddIQScoreLabel()
        {
            // IQ Score display removed as requested - only show Grade
        }

        private void UpdateScoreInfo(int minutes)
        {
            if (minutes == 20)
            {
                lblADescription.Text = "Greater than 15";
                lblBDescription.Text = "Between 11 and 15";
                lblCDescription.Text = "Between 6 and 10";
                lblDDescription.Text = "Less than 6";
            } else if (minutes == 40)
            {
                lblADescription.Text = "Greater than 30";
                lblBDescription.Text = "Between 21 and 30";
                lblCDescription.Text = "Between 11 and 20";
                lblDDescription.Text = "Less than 11";
            }
        }

        private void ApplyGradeToUI(string grade)
        {
            lblGrade.Text = grade;
            switch (grade)
            {
                case "A": lblGradeDescription.Text = ADescription; break;
                case "B": lblGradeDescription.Text = BDescription; break;
                case "C": lblGradeDescription.Text = CDescription; break;
                default:  lblGradeDescription.Text = DDescription; break;
            }
        }

        

        private void btnQuitApp_Click(object sender, EventArgs e)
        {
            if (UITheme.ConfirmExit()) Application.Exit();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Close();
        }

        private void btnDownloadPdf_Click(object sender, EventArgs e)
        {
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "IQ_Result.pdf");

            Document doc = new Document(PageSize.A6, 40, 40, 40, 40);

            try
            {
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();

                // Title
                BaseColor darkBlue = new BaseColor(0, 0, 139);
                Font titleFont = FontFactory.GetFont("Arial", 20, iTextSharp.text.Font.BOLD, darkBlue);
                Paragraph title = new Paragraph("IQ Test Result", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                doc.Add(title);
                doc.Add(new Paragraph("\n"));

                // User Info
                Font normalFont = FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.NORMAL);
                // Add logo to PDF
                System.Drawing.Bitmap logoBitmap = UITheme.CreateLogoInline(120, 40);
                using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
                {
                    logoBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(ms.ToArray());
                    logo.Alignment = Element.ALIGN_LEFT;
                    doc.Add(logo);
                }
                
                doc.Add(new Paragraph("\n"));
                
                doc.Add(new Paragraph(string.Format("Name: {0}", UserSession.CurrentUser.Name), normalFont));
                doc.Add(new Paragraph(string.Format("Time Given: {0} minutes", minutes), normalFont));
                doc.Add(new Paragraph(string.Format("Score: {0} / {1}", score, UserSession.UserQuestions.Count), normalFont));
                doc.Add(new Paragraph(string.Format("Grade: {0}", lblGrade.Text), normalFont));
                doc.Add(new Paragraph("\n"));

                // Grade Description
                Font descFont = FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.ITALIC, BaseColor.GRAY);
                doc.Add(new Paragraph("Grade Description:", normalFont));
                doc.Add(new Paragraph(lblGradeDescription.Text, descFont));

                doc.Add(new Paragraph("\nScoring Criteria:\n", normalFont));
                doc.Add(new Paragraph(string.Format("A: {0}", lblADescription.Text), descFont));
                doc.Add(new Paragraph(string.Format("B: {0}", lblBDescription.Text), descFont));
                doc.Add(new Paragraph(string.Format("C: {0}", lblCDescription.Text), descFont));
                doc.Add(new Paragraph(string.Format("D: {0}", lblDDescription.Text), descFont));

                doc.Close();

                UITheme.ShowMessage("PDF saved to Desktop!", "Success", "success");
            }
            catch (Exception ex)
            {
                UITheme.ShowMessage("Error creating PDF:\n" + ex.Message, "Error", "error");
            }
        }
    }
}
