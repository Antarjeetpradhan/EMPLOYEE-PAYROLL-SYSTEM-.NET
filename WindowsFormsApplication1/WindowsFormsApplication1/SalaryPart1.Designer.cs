namespace WindowsFormsApplication1
{
    partial class SalaryPart1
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.bindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.EMP_CODE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EMPNAME = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SALARY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HR_AL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.emp_cod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NAME = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BSAIC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HR = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MEDICAL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ESI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OVERTIME = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TOTAL_ATTEND = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TOTAL_AOT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TOTAL_SALARY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TOTAL_EMP_SALARY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(414, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "MONTH";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "JANUARY",
            "FEBRUARY",
            "MARCH",
            "APRIL",
            "MAY",
            "JUNE",
            "JULY",
            "AUGUST",
            "SEPTEMBER",
            "OCTOBER",
            "NOVEMBER",
            "DECEMBER"});
            this.comboBox1.Location = new System.Drawing.Point(568, 75);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(173, 24);
            this.comboBox1.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(941, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "YEAR";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Teal;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(550, 174);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(135, 51);
            this.button1.TabIndex = 6;
            this.button1.Text = "SHOW";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // EMP_CODE
            // 
            this.EMP_CODE.DataPropertyName = "EMP_CODE";
            this.EMP_CODE.HeaderText = "EMPCODE";
            this.EMP_CODE.Name = "EMP_CODE";
            // 
            // EMPNAME
            // 
            this.EMPNAME.DataPropertyName = "EMPNAME";
            this.EMPNAME.HeaderText = "EMPNAME";
            this.EMPNAME.Name = "EMPNAME";
            // 
            // SALARY
            // 
            this.SALARY.DataPropertyName = "SALARY";
            this.SALARY.HeaderText = "BASIC_SALARY";
            this.SALARY.Name = "SALARY";
            // 
            // HR_AL
            // 
            this.HR_AL.DataPropertyName = "HR_AL";
            this.HR_AL.HeaderText = "HR_AL";
            this.HR_AL.Name = "HR_AL";
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.DimGray;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.emp_cod,
            this.NAME,
            this.BSAIC,
            this.HR,
            this.MEDICAL,
            this.PF,
            this.ESI,
            this.OVERTIME,
            this.TOTAL_ATTEND,
            this.TOTAL_AOT,
            this.TOTAL_SALARY,
            this.TOTAL_EMP_SALARY});
            this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dataGridView1.Location = new System.Drawing.Point(78, 294);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1537, 332);
            this.dataGridView1.TabIndex = 7;
            // 
            // emp_cod
            // 
            this.emp_cod.DataPropertyName = "EMP_CODE";
            this.emp_cod.HeaderText = "EMP CODE";
            this.emp_cod.Name = "emp_cod";
            // 
            // NAME
            // 
            this.NAME.DataPropertyName = "EMPNAME";
            this.NAME.HeaderText = "EMPNAME";
            this.NAME.Name = "NAME";
            // 
            // BSAIC
            // 
            this.BSAIC.DataPropertyName = "SALARY";
            this.BSAIC.HeaderText = "BASIC_SALARY";
            this.BSAIC.Name = "BSAIC";
            // 
            // HR
            // 
            this.HR.DataPropertyName = "HR_AL";
            this.HR.HeaderText = "HR_AL";
            this.HR.Name = "HR";
            // 
            // MEDICAL
            // 
            this.MEDICAL.DataPropertyName = "MEDICAL_AL";
            this.MEDICAL.HeaderText = "MEDICAL_AL";
            this.MEDICAL.Name = "MEDICAL";
            // 
            // PF
            // 
            this.PF.DataPropertyName = "PF";
            this.PF.HeaderText = "PF";
            this.PF.Name = "PF";
            // 
            // ESI
            // 
            this.ESI.DataPropertyName = "ESI";
            this.ESI.HeaderText = "ESI";
            this.ESI.Name = "ESI";
            // 
            // OVERTIME
            // 
            this.OVERTIME.DataPropertyName = "O_T";
            this.OVERTIME.HeaderText = "OVERTIME";
            this.OVERTIME.Name = "OVERTIME";
            // 
            // TOTAL_ATTEND
            // 
            this.TOTAL_ATTEND.HeaderText = "TOTAL_ATTEND";
            this.TOTAL_ATTEND.Name = "TOTAL_ATTEND";
            // 
            // TOTAL_AOT
            // 
            this.TOTAL_AOT.DataPropertyName = "TOTAL_AOT";
            this.TOTAL_AOT.HeaderText = "TOTAL_AOT";
            this.TOTAL_AOT.Name = "TOTAL_AOT";
            // 
            // TOTAL_SALARY
            // 
            this.TOTAL_SALARY.DataPropertyName = "TOTAL_SALARY";
            this.TOTAL_SALARY.HeaderText = "TOTAL_SALARY";
            this.TOTAL_SALARY.Name = "TOTAL_SALARY";
            // 
            // TOTAL_EMP_SALARY
            // 
            this.TOTAL_EMP_SALARY.DataPropertyName = "TOTAL_EMP_SALARY";
            this.TOTAL_EMP_SALARY.HeaderText = "TOTAL_EMP_SALARY";
            this.TOTAL_EMP_SALARY.Name = "TOTAL_EMP_SALARY";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Teal;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(770, 174);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(135, 51);
            this.button2.TabIndex = 8;
            this.button2.Text = "SAVE";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Teal;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(975, 174);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(135, 51);
            this.button3.TabIndex = 9;
            this.button3.Text = "REFRESH";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(1063, 75);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(150, 22);
            this.textBox2.TabIndex = 11;
            // 
            // SalaryPart1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.CornflowerBlue;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1720, 710);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "SalaryPart1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SSSSSSSSSS";
            this.Load += new System.EventHandler(this.SalaryPart1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.BindingSource bindingSource2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn EMP_CODE;
        private System.Windows.Forms.DataGridViewTextBoxColumn EMPNAME;
        private System.Windows.Forms.DataGridViewTextBoxColumn SALARY;
        private System.Windows.Forms.DataGridViewTextBoxColumn HR_AL;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridViewTextBoxColumn emp_cod;
        private System.Windows.Forms.DataGridViewTextBoxColumn NAME;
        private System.Windows.Forms.DataGridViewTextBoxColumn BSAIC;
        private System.Windows.Forms.DataGridViewTextBoxColumn HR;
        private System.Windows.Forms.DataGridViewTextBoxColumn MEDICAL;
        private System.Windows.Forms.DataGridViewTextBoxColumn PF;
        private System.Windows.Forms.DataGridViewTextBoxColumn ESI;
        private System.Windows.Forms.DataGridViewTextBoxColumn OVERTIME;
        private System.Windows.Forms.DataGridViewTextBoxColumn TOTAL_ATTEND;
        private System.Windows.Forms.DataGridViewTextBoxColumn TOTAL_AOT;
        private System.Windows.Forms.DataGridViewTextBoxColumn TOTAL_SALARY;
        private System.Windows.Forms.DataGridViewTextBoxColumn TOTAL_EMP_SALARY;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox textBox2;
    }
}