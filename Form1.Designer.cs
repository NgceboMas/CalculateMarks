namespace STUDENT_MARKS_MANAGER
{
    partial class Form1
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
            this.txtName = new System.Windows.Forms.TextBox();
            this.rdoNormal = new System.Windows.Forms.RadioButton();
            this.cbIncludeAss = new System.Windows.Forms.CheckBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTitle2 = new System.Windows.Forms.Label();
            this.lblAssignment = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblExam = new System.Windows.Forms.Label();
            this.lblNumber = new System.Windows.Forms.Label();
            this.lblTest = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtAssignment = new System.Windows.Forms.TextBox();
            this.txtExam = new System.Windows.Forms.TextBox();
            this.txtNumber = new System.Windows.Forms.TextBox();
            this.txtTest = new System.Windows.Forms.TextBox();
            this.rdoWeighted = new System.Windows.Forms.RadioButton();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.bntCalculate = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.btnEExit = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(173, 19);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(129, 23);
            this.txtName.TabIndex = 0;
            // 
            // rdoNormal
            // 
            this.rdoNormal.AutoCheck = false;
            this.rdoNormal.AutoSize = true;
            this.rdoNormal.BackColor = System.Drawing.Color.Transparent;
            this.rdoNormal.ForeColor = System.Drawing.SystemColors.Control;
            this.rdoNormal.Location = new System.Drawing.Point(36, 338);
            this.rdoNormal.Name = "rdoNormal";
            this.rdoNormal.Size = new System.Drawing.Size(58, 17);
            this.rdoNormal.TabIndex = 1;
            this.rdoNormal.TabStop = true;
            this.rdoNormal.Text = "Normal";
            this.rdoNormal.UseVisualStyleBackColor = false;
            // 
            // cbIncludeAss
            // 
            this.cbIncludeAss.AutoSize = true;
            this.cbIncludeAss.BackColor = System.Drawing.Color.Transparent;
            this.cbIncludeAss.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbIncludeAss.ForeColor = System.Drawing.SystemColors.Control;
            this.cbIncludeAss.Location = new System.Drawing.Point(138, 347);
            this.cbIncludeAss.Name = "cbIncludeAss";
            this.cbIncludeAss.Size = new System.Drawing.Size(131, 20);
            this.cbIncludeAss.TabIndex = 2;
            this.cbIncludeAss.Text = "Include Assignment";
            this.cbIncludeAss.UseVisualStyleBackColor = false;
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(36, 407);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(359, 134);
            this.listBox1.TabIndex = 3;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTitle.Location = new System.Drawing.Point(256, 33);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(192, 21);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "Student Marks Manager";
            // 
            // lblTitle2
            // 
            this.lblTitle2.AutoSize = true;
            this.lblTitle2.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle2.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle2.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTitle2.Location = new System.Drawing.Point(32, 304);
            this.lblTitle2.Name = "lblTitle2";
            this.lblTitle2.Size = new System.Drawing.Size(122, 19);
            this.lblTitle2.TabIndex = 5;
            this.lblTitle2.Text = "Calculation Type:";
            // 
            // lblAssignment
            // 
            this.lblAssignment.AutoSize = true;
            this.lblAssignment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignment.Location = new System.Drawing.Point(17, 130);
            this.lblAssignment.Name = "lblAssignment";
            this.lblAssignment.Size = new System.Drawing.Size(93, 15);
            this.lblAssignment.TabIndex = 6;
            this.lblAssignment.Text = "Assignment(%):";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(18, 26);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(89, 15);
            this.lblName.TabIndex = 7;
            this.lblName.Text = "Student Name:";
            // 
            // lblExam
            // 
            this.lblExam.AutoSize = true;
            this.lblExam.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExam.Location = new System.Drawing.Point(18, 168);
            this.lblExam.Name = "lblExam";
            this.lblExam.Size = new System.Drawing.Size(92, 15);
            this.lblExam.TabIndex = 8;
            this.lblExam.Text = "Exam Mark(%):";
            this.lblExam.Click += new System.EventHandler(this.lblExam_Click);
            // 
            // lblNumber
            // 
            this.lblNumber.AutoSize = true;
            this.lblNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumber.Location = new System.Drawing.Point(18, 59);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.Size = new System.Drawing.Size(100, 15);
            this.lblNumber.TabIndex = 9;
            this.lblNumber.Text = "Student Number:";
            // 
            // lblTest
            // 
            this.lblTest.AutoSize = true;
            this.lblTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTest.Location = new System.Drawing.Point(18, 92);
            this.lblTest.Name = "lblTest";
            this.lblTest.Size = new System.Drawing.Size(83, 15);
            this.lblTest.TabIndex = 10;
            this.lblTest.Text = "Test Mark(%):";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.txtAssignment);
            this.groupBox1.Controls.Add(this.txtExam);
            this.groupBox1.Controls.Add(this.txtNumber);
            this.groupBox1.Controls.Add(this.txtTest);
            this.groupBox1.Controls.Add(this.lblName);
            this.groupBox1.Controls.Add(this.lblExam);
            this.groupBox1.Controls.Add(this.lblTest);
            this.groupBox1.Controls.Add(this.lblAssignment);
            this.groupBox1.Controls.Add(this.lblNumber);
            this.groupBox1.Controls.Add(this.txtName);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.groupBox1.Location = new System.Drawing.Point(36, 82);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(359, 205);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Student";
            // 
            // txtAssignment
            // 
            this.txtAssignment.Location = new System.Drawing.Point(173, 125);
            this.txtAssignment.Name = "txtAssignment";
            this.txtAssignment.Size = new System.Drawing.Size(129, 23);
            this.txtAssignment.TabIndex = 12;
            // 
            // txtExam
            // 
            this.txtExam.Location = new System.Drawing.Point(173, 163);
            this.txtExam.Name = "txtExam";
            this.txtExam.Size = new System.Drawing.Size(129, 23);
            this.txtExam.TabIndex = 13;
            // 
            // txtNumber
            // 
            this.txtNumber.Location = new System.Drawing.Point(173, 52);
            this.txtNumber.Name = "txtNumber";
            this.txtNumber.Size = new System.Drawing.Size(129, 23);
            this.txtNumber.TabIndex = 12;
            // 
            // txtTest
            // 
            this.txtTest.Location = new System.Drawing.Point(173, 85);
            this.txtTest.Name = "txtTest";
            this.txtTest.Size = new System.Drawing.Size(129, 23);
            this.txtTest.TabIndex = 11;
            // 
            // rdoWeighted
            // 
            this.rdoWeighted.AutoSize = true;
            this.rdoWeighted.BackColor = System.Drawing.Color.Transparent;
            this.rdoWeighted.ForeColor = System.Drawing.SystemColors.Control;
            this.rdoWeighted.Location = new System.Drawing.Point(36, 361);
            this.rdoWeighted.Name = "rdoWeighted";
            this.rdoWeighted.Size = new System.Drawing.Size(71, 17);
            this.rdoWeighted.TabIndex = 12;
            this.rdoWeighted.TabStop = true;
            this.rdoWeighted.Text = "Weighted";
            this.rdoWeighted.UseVisualStyleBackColor = false;
            this.rdoWeighted.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Tai Le", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(36, 577);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(119, 33);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Save Results";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Salmon;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Tai Le", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(384, 577);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 33);
            this.btnClear.TabIndex = 14;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.Font = new System.Drawing.Font("Microsoft Tai Le", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoad.Location = new System.Drawing.Point(209, 577);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(111, 33);
            this.btnLoad.TabIndex = 15;
            this.btnLoad.Text = "Load Results";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // bntCalculate
            // 
            this.bntCalculate.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bntCalculate.Font = new System.Drawing.Font("Microsoft Tai Le", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bntCalculate.Location = new System.Drawing.Point(300, 368);
            this.bntCalculate.Name = "bntCalculate";
            this.bntCalculate.Size = new System.Drawing.Size(95, 33);
            this.bntCalculate.TabIndex = 16;
            this.bntCalculate.Text = "Calculate";
            this.bntCalculate.UseVisualStyleBackColor = false;
            this.bntCalculate.Click += new System.EventHandler(this.bntCalculate_Click);
            // 
            // btnEExit
            // 
            this.btnEExit.BackColor = System.Drawing.Color.Red;
            this.btnEExit.Font = new System.Drawing.Font("Microsoft Tai Le", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEExit.Location = new System.Drawing.Point(534, 575);
            this.btnEExit.Name = "btnEExit";
            this.btnEExit.Size = new System.Drawing.Size(95, 33);
            this.btnEExit.TabIndex = 17;
            this.btnEExit.Text = "Exit";
            this.btnEExit.UseVisualStyleBackColor = false;
            this.btnEExit.Click += new System.EventHandler(this.btnEExit_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::STUDENT_MARKS_MANAGER.Properties.Resources.images;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(664, 620);
            this.Controls.Add(this.btnEExit);
            this.Controls.Add(this.bntCalculate);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.rdoWeighted);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblTitle2);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.cbIncludeAss);
            this.Controls.Add(this.rdoNormal);
            this.Name = "Form1";
            this.Text = "Student Marks::";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.RadioButton rdoNormal;
        private System.Windows.Forms.CheckBox cbIncludeAss;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTitle2;
        private System.Windows.Forms.Label lblAssignment;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblExam;
        private System.Windows.Forms.Label lblNumber;
        private System.Windows.Forms.Label lblTest;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtAssignment;
        private System.Windows.Forms.TextBox txtExam;
        private System.Windows.Forms.TextBox txtNumber;
        private System.Windows.Forms.TextBox txtTest;
        private System.Windows.Forms.RadioButton rdoWeighted;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button bntCalculate;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Button btnEExit;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}

