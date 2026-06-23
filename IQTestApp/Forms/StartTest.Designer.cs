
namespace IQTestApp
{
    partial class StartTest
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StartTest));
            this.label1 = new System.Windows.Forms.Label();
            this.btn40Q = new System.Windows.Forms.Button();
            this.btnQuitApp = new System.Windows.Forms.Label();
            this.btn20Q = new System.Windows.Forms.Button();
            this.pbHome = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbHome)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(256, 155);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(437, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Choose your preferred question type";
            // 
            // btn40Q
            // 
            this.btn40Q.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btn40Q.FlatAppearance.BorderSize = 0;
            this.btn40Q.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn40Q.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn40Q.ForeColor = System.Drawing.Color.White;
            this.btn40Q.Location = new System.Drawing.Point(469, 265);
            this.btn40Q.Name = "btn40Q";
            this.btn40Q.Size = new System.Drawing.Size(256, 91);
            this.btn40Q.TabIndex = 2;
            this.btn40Q.Text = "40 Questions";
            this.btn40Q.UseVisualStyleBackColor = false;
            this.btn40Q.Click += new System.EventHandler(this.btn40Q_Click);
            // 
            // btnQuitApp
            // 
            this.btnQuitApp.AutoSize = true;
            this.btnQuitApp.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitApp.Location = new System.Drawing.Point(894, 9);
            this.btnQuitApp.Name = "btnQuitApp";
            this.btnQuitApp.Size = new System.Drawing.Size(21, 24);
            this.btnQuitApp.TabIndex = 8;
            this.btnQuitApp.Text = "X";
            this.btnQuitApp.Click += new System.EventHandler(this.btnQuitApp_Click);
            // 
            // btn20Q
            // 
            this.btn20Q.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btn20Q.FlatAppearance.BorderSize = 0;
            this.btn20Q.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn20Q.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn20Q.ForeColor = System.Drawing.Color.White;
            this.btn20Q.Location = new System.Drawing.Point(213, 265);
            this.btn20Q.Name = "btn20Q";
            this.btn20Q.Size = new System.Drawing.Size(256, 91);
            this.btn20Q.TabIndex = 10;
            this.btn20Q.Text = "20 Questions";
            this.btn20Q.UseVisualStyleBackColor = false;
            this.btn20Q.Click += new System.EventHandler(this.btn20Q_Click);
            // 
            // pbHome
            // 
            this.pbHome.BackColor = System.Drawing.Color.Transparent;
            this.pbHome.Image = ((System.Drawing.Image)(resources.GetObject("pbHome.Image")));
            this.pbHome.Location = new System.Drawing.Point(-2, -1);
            this.pbHome.Name = "pbHome";
            this.pbHome.Size = new System.Drawing.Size(84, 77);
            this.pbHome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbHome.TabIndex = 12;
            this.pbHome.TabStop = false;
            this.pbHome.Click += new System.EventHandler(this.pbHome_Click);
            // 
            // StartTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(927, 616);
            this.Controls.Add(this.pbHome);
            this.Controls.Add(this.btn20Q);
            this.Controls.Add(this.btnQuitApp);
            this.Controls.Add(this.btn40Q);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StartTest";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StartTest";
            ((System.ComponentModel.ISupportInitialize)(this.pbHome)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn40Q;
        private System.Windows.Forms.Label btnQuitApp;
        private System.Windows.Forms.Button btn20Q;
        private System.Windows.Forms.PictureBox pbHome;
    }
}