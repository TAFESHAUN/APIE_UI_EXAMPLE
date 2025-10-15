namespace APIE_UI_Example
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
            txtName = new TextBox();
            ClickMe = new Button();
            outputTxt = new Label();
            subjectBox = new ComboBox();
            label2 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F);
            label1.Location = new Point(31, 37);
            label1.Name = "label1";
            label1.Size = new Size(384, 65);
            label1.TabIndex = 0;
            label1.Text = "Enter Your Name";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 24F);
            txtName.Location = new Point(31, 123);
            txtName.Name = "txtName";
            txtName.Size = new Size(812, 71);
            txtName.TabIndex = 1;
            // 
            // ClickMe
            // 
            ClickMe.Font = new Font("Segoe UI", 24F);
            ClickMe.Location = new Point(588, 301);
            ClickMe.Name = "ClickMe";
            ClickMe.Size = new Size(255, 121);
            ClickMe.TabIndex = 2;
            ClickMe.Text = "Click Me";
            ClickMe.UseVisualStyleBackColor = true;
            ClickMe.Click += ClickMe_Click;
            // 
            // outputTxt
            // 
            outputTxt.AutoSize = true;
            outputTxt.BackColor = SystemColors.ActiveCaptionText;
            outputTxt.Font = new Font("Segoe UI", 24F);
            outputTxt.ForeColor = SystemColors.ButtonHighlight;
            outputTxt.Location = new Point(141, 111);
            outputTxt.Name = "outputTxt";
            outputTxt.Size = new Size(438, 65);
            outputTxt.TabIndex = 3;
            outputTxt.Text = "Output Placeholder";
            // 
            // subjectBox
            // 
            subjectBox.Font = new Font("Segoe UI", 24F);
            subjectBox.FormattingEnabled = true;
            subjectBox.Location = new Point(487, 472);
            subjectBox.Name = "subjectBox";
            subjectBox.Size = new Size(344, 73);
            subjectBox.TabIndex = 4;
            subjectBox.SelectedIndexChanged += subjectBox_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F);
            label2.Location = new Point(92, 480);
            label2.Name = "label2";
            label2.Size = new Size(377, 65);
            label2.TabIndex = 5;
            label2.Text = "Select A Subject:";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(outputTxt);
            panel1.Location = new Point(104, 826);
            panel1.Name = "panel1";
            panel1.Size = new Size(1991, 296);
            panel1.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2145, 1200);
            Controls.Add(panel1);
            Controls.Add(label2);
            Controls.Add(subjectBox);
            Controls.Add(ClickMe);
            Controls.Add(txtName);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private Button ClickMe;
        private Label outputTxt;
        private ComboBox subjectBox;
        private Label label2;
        private Panel panel1;
    }
}
