namespace Huerto_Activity3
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.cboProgram = new System.Windows.Forms.ComboBox();
            this.dtpDateEnrolled = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtStudentNo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cboYearLevel = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cboScholar = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cboMode = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtTotalCredUnits = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtTotalTuitionFee = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtMiscFees = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtComLabFee = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtSapFee = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtCiscoLabFee = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtExamBookletFee = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtTotalOtherFee = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtTotalTuitionAndFees = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtDisplayMode = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.txtInstallmentCharge = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtDownpayment = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txt1stInstallment = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txt2ndInstallment = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.txt3rdInstallment = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtAmountDue = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.txtGrandTotal = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.btnCompute = new System.Windows.Forms.Button();
            this.btnClearStudent = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnClearSchedule = new System.Windows.Forms.Button();
            this.txtCourse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtSec = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LecUnits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LabUnits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CredUnits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Student Name:";
            // 
            // txtStudentName
            // 
            this.txtStudentName.Location = new System.Drawing.Point(105, 22);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(165, 20);
            this.txtStudentName.TabIndex = 1;
            // 
            // cboProgram
            // 
            this.cboProgram.FormattingEnabled = true;
            this.cboProgram.Location = new System.Drawing.Point(105, 48);
            this.cboProgram.Name = "cboProgram";
            this.cboProgram.Size = new System.Drawing.Size(165, 21);
            this.cboProgram.TabIndex = 2;
            // 
            // dtpDateEnrolled
            // 
            this.dtpDateEnrolled.Location = new System.Drawing.Point(105, 75);
            this.dtpDateEnrolled.Name = "dtpDateEnrolled";
            this.dtpDateEnrolled.Size = new System.Drawing.Size(165, 20);
            this.dtpDateEnrolled.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Program:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Date Enrolled:";
            // 
            // txtStudentNo
            // 
            this.txtStudentNo.Location = new System.Drawing.Point(390, 22);
            this.txtStudentNo.Name = "txtStudentNo";
            this.txtStudentNo.Size = new System.Drawing.Size(165, 20);
            this.txtStudentNo.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(306, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Student No.:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(306, 51);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Year Level:";
            // 
            // cboYearLevel
            // 
            this.cboYearLevel.FormattingEnabled = true;
            this.cboYearLevel.Location = new System.Drawing.Point(390, 48);
            this.cboYearLevel.Name = "cboYearLevel";
            this.cboYearLevel.Size = new System.Drawing.Size(165, 21);
            this.cboYearLevel.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(306, 77);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(46, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Scholar:";
            // 
            // cboScholar
            // 
            this.cboScholar.FormattingEnabled = true;
            this.cboScholar.Location = new System.Drawing.Point(390, 74);
            this.cboScholar.Name = "cboScholar";
            this.cboScholar.Size = new System.Drawing.Size(165, 21);
            this.cboScholar.TabIndex = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(584, 77);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "Mode:";
            // 
            // cboMode
            // 
            this.cboMode.FormattingEnabled = true;
            this.cboMode.Location = new System.Drawing.Point(627, 74);
            this.cboMode.Name = "cboMode";
            this.cboMode.Size = new System.Drawing.Size(47, 21);
            this.cboMode.TabIndex = 12;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtCourse,
            this.txtSec,
            this.txtDesc,
            this.LecUnits,
            this.LabUnits,
            this.CredUnits,
            this.txtTime,
            this.txtDay,
            this.txtRoom});
            this.dataGridView1.Location = new System.Drawing.Point(12, 132);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(927, 292);
            this.dataGridView1.TabIndex = 14;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // txtTotalCredUnits
            // 
            this.txtTotalCredUnits.Location = new System.Drawing.Point(555, 430);
            this.txtTotalCredUnits.Name = "txtTotalCredUnits";
            this.txtTotalCredUnits.Size = new System.Drawing.Size(83, 20);
            this.txtTotalCredUnits.TabIndex = 16;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(463, 433);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(86, 13);
            this.label8.TabIndex = 15;
            this.label8.Text = "Total Cred Units:";
            // 
            // txtTotalTuitionFee
            // 
            this.txtTotalTuitionFee.Location = new System.Drawing.Point(163, 458);
            this.txtTotalTuitionFee.Name = "txtTotalTuitionFee";
            this.txtTotalTuitionFee.Size = new System.Drawing.Size(149, 20);
            this.txtTotalTuitionFee.TabIndex = 18;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(42, 461);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(90, 13);
            this.label9.TabIndex = 17;
            this.label9.Text = "Total Tuition Fee:";
            // 
            // txtMiscFees
            // 
            this.txtMiscFees.Location = new System.Drawing.Point(163, 484);
            this.txtMiscFees.Name = "txtMiscFees";
            this.txtMiscFees.Size = new System.Drawing.Size(149, 20);
            this.txtMiscFees.TabIndex = 20;
            this.txtMiscFees.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(42, 487);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(104, 13);
            this.label10.TabIndex = 19;
            this.label10.Text = "MIscellaneous Fees:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(42, 512);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(112, 13);
            this.label11.TabIndex = 21;
            this.label11.Text = "Other School Fees";
            // 
            // txtComLabFee
            // 
            this.txtComLabFee.Location = new System.Drawing.Point(163, 533);
            this.txtComLabFee.Name = "txtComLabFee";
            this.txtComLabFee.Size = new System.Drawing.Size(149, 20);
            this.txtComLabFee.TabIndex = 23;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(42, 536);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(79, 13);
            this.label12.TabIndex = 22;
            this.label12.Text = "Com. Lab. Fee:";
            // 
            // txtSapFee
            // 
            this.txtSapFee.Location = new System.Drawing.Point(163, 559);
            this.txtSapFee.Name = "txtSapFee";
            this.txtSapFee.Size = new System.Drawing.Size(149, 20);
            this.txtSapFee.TabIndex = 25;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(42, 562);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(52, 13);
            this.label13.TabIndex = 24;
            this.label13.Text = "SAP Fee:";
            // 
            // txtCiscoLabFee
            // 
            this.txtCiscoLabFee.Location = new System.Drawing.Point(163, 585);
            this.txtCiscoLabFee.Name = "txtCiscoLabFee";
            this.txtCiscoLabFee.Size = new System.Drawing.Size(149, 20);
            this.txtCiscoLabFee.TabIndex = 27;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(42, 588);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(78, 13);
            this.label14.TabIndex = 26;
            this.label14.Text = "Cisco Lab Fee:";
            // 
            // txtExamBookletFee
            // 
            this.txtExamBookletFee.Location = new System.Drawing.Point(163, 611);
            this.txtExamBookletFee.Name = "txtExamBookletFee";
            this.txtExamBookletFee.Size = new System.Drawing.Size(149, 20);
            this.txtExamBookletFee.TabIndex = 29;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(42, 614);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(96, 13);
            this.label15.TabIndex = 28;
            this.label15.Text = "Exam Booklet Fee:";
            // 
            // txtTotalOtherFee
            // 
            this.txtTotalOtherFee.Location = new System.Drawing.Point(124, 637);
            this.txtTotalOtherFee.Name = "txtTotalOtherFee";
            this.txtTotalOtherFee.Size = new System.Drawing.Size(188, 20);
            this.txtTotalOtherFee.TabIndex = 31;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(42, 640);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(76, 13);
            this.label16.TabIndex = 30;
            this.label16.Text = "Total 0th. Fee:";
            // 
            // txtTotalTuitionAndFees
            // 
            this.txtTotalTuitionAndFees.Location = new System.Drawing.Point(522, 458);
            this.txtTotalTuitionAndFees.Name = "txtTotalTuitionAndFees";
            this.txtTotalTuitionAndFees.Size = new System.Drawing.Size(149, 20);
            this.txtTotalTuitionAndFees.TabIndex = 33;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(368, 461);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(148, 13);
            this.label17.TabIndex = 32;
            this.label17.Text = "TOTAL TUITION AND FEES:";
            // 
            // txtDisplayMode
            // 
            this.txtDisplayMode.Location = new System.Drawing.Point(522, 484);
            this.txtDisplayMode.Name = "txtDisplayMode";
            this.txtDisplayMode.Size = new System.Drawing.Size(149, 20);
            this.txtDisplayMode.TabIndex = 35;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(396, 487);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(93, 13);
            this.label18.TabIndex = 34;
            this.label18.Text = "Mode of Payment:";
            // 
            // txtInstallmentCharge
            // 
            this.txtInstallmentCharge.Location = new System.Drawing.Point(522, 510);
            this.txtInstallmentCharge.Name = "txtInstallmentCharge";
            this.txtInstallmentCharge.Size = new System.Drawing.Size(149, 20);
            this.txtInstallmentCharge.TabIndex = 37;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(392, 513);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(97, 13);
            this.label19.TabIndex = 36;
            this.label19.Text = "Installment Charge:";
            // 
            // txtDownpayment
            // 
            this.txtDownpayment.Location = new System.Drawing.Point(522, 536);
            this.txtDownpayment.Name = "txtDownpayment";
            this.txtDownpayment.Size = new System.Drawing.Size(149, 20);
            this.txtDownpayment.TabIndex = 39;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(411, 539);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(78, 13);
            this.label20.TabIndex = 38;
            this.label20.Text = "Downpayment:";
            // 
            // txt1stInstallment
            // 
            this.txt1stInstallment.Location = new System.Drawing.Point(522, 562);
            this.txt1stInstallment.Name = "txt1stInstallment";
            this.txt1stInstallment.Size = new System.Drawing.Size(149, 20);
            this.txt1stInstallment.TabIndex = 41;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(412, 565);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(77, 13);
            this.label21.TabIndex = 40;
            this.label21.Text = "1st Installment:";
            // 
            // txt2ndInstallment
            // 
            this.txt2ndInstallment.Location = new System.Drawing.Point(522, 588);
            this.txt2ndInstallment.Name = "txt2ndInstallment";
            this.txt2ndInstallment.Size = new System.Drawing.Size(149, 20);
            this.txt2ndInstallment.TabIndex = 43;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(408, 591);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(81, 13);
            this.label22.TabIndex = 42;
            this.label22.Text = "2nd Installment:";
            // 
            // txt3rdInstallment
            // 
            this.txt3rdInstallment.Location = new System.Drawing.Point(522, 614);
            this.txt3rdInstallment.Name = "txt3rdInstallment";
            this.txt3rdInstallment.Size = new System.Drawing.Size(149, 20);
            this.txt3rdInstallment.TabIndex = 45;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(411, 617);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(78, 13);
            this.label23.TabIndex = 44;
            this.label23.Text = "3rd Installment:";
            // 
            // txtAmountDue
            // 
            this.txtAmountDue.Location = new System.Drawing.Point(457, 640);
            this.txtAmountDue.Name = "txtAmountDue";
            this.txtAmountDue.Size = new System.Drawing.Size(217, 20);
            this.txtAmountDue.TabIndex = 47;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(368, 643);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(83, 13);
            this.label24.TabIndex = 46;
            this.label24.Text = "AMOUNT DUE:";
            // 
            // txtGrandTotal
            // 
            this.txtGrandTotal.Location = new System.Drawing.Point(457, 666);
            this.txtGrandTotal.Name = "txtGrandTotal";
            this.txtGrandTotal.Size = new System.Drawing.Size(217, 20);
            this.txtGrandTotal.TabIndex = 49;
            this.txtGrandTotal.TextChanged += new System.EventHandler(this.textBox19_TextChanged);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(364, 669);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(87, 13);
            this.label25.TabIndex = 48;
            this.label25.Text = "GRAND TOTAL:";
            this.label25.Click += new System.EventHandler(this.label25_Click);
            // 
            // txtDiscount
            // 
            this.txtDiscount.Location = new System.Drawing.Point(457, 692);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(217, 20);
            this.txtDiscount.TabIndex = 51;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(399, 695);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(52, 13);
            this.label26.TabIndex = 50;
            this.label26.Text = "Discount:";
            // 
            // btnCompute
            // 
            this.btnCompute.Location = new System.Drawing.Point(44, 663);
            this.btnCompute.Name = "btnCompute";
            this.btnCompute.Size = new System.Drawing.Size(110, 40);
            this.btnCompute.TabIndex = 52;
            this.btnCompute.Text = "COMPUTER FEES";
            this.btnCompute.UseVisualStyleBackColor = true;
            this.btnCompute.Click += new System.EventHandler(this.btnCompute_Click);
            // 
            // btnClearStudent
            // 
            this.btnClearStudent.Location = new System.Drawing.Point(163, 663);
            this.btnClearStudent.Name = "btnClearStudent";
            this.btnClearStudent.Size = new System.Drawing.Size(149, 40);
            this.btnClearStudent.TabIndex = 53;
            this.btnClearStudent.Text = "CLEAR STUDENT INFORMATION";
            this.btnClearStudent.UseVisualStyleBackColor = true;
            this.btnClearStudent.Click += new System.EventHandler(this.btnClearStudent_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(45, 709);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(110, 40);
            this.btnExit.TabIndex = 54;
            this.btnExit.Text = "EXIT";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnClearSchedule
            // 
            this.btnClearSchedule.Location = new System.Drawing.Point(163, 709);
            this.btnClearSchedule.Name = "btnClearSchedule";
            this.btnClearSchedule.Size = new System.Drawing.Size(149, 40);
            this.btnClearSchedule.TabIndex = 55;
            this.btnClearSchedule.Text = "CLEAR SCHEDULE OF COURSES";
            this.btnClearSchedule.UseVisualStyleBackColor = true;
            this.btnClearSchedule.Click += new System.EventHandler(this.btnClearSchedule_Click);
            // 
            // txtCourse
            // 
            this.txtCourse.HeaderText = "Course Code:";
            this.txtCourse.Name = "txtCourse";
            // 
            // txtSec
            // 
            this.txtSec.HeaderText = "Section:";
            this.txtSec.Name = "txtSec";
            // 
            // txtDesc
            // 
            this.txtDesc.HeaderText = "Description:";
            this.txtDesc.Name = "txtDesc";
            // 
            // LecUnits
            // 
            this.LecUnits.HeaderText = "Lec Units:";
            this.LecUnits.Name = "LecUnits";
            // 
            // LabUnits
            // 
            this.LabUnits.HeaderText = "Lab Units:";
            this.LabUnits.Name = "LabUnits";
            // 
            // CredUnits
            // 
            this.CredUnits.HeaderText = "Cred Units:";
            this.CredUnits.Name = "CredUnits";
            this.CredUnits.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.CredUnits.Width = 84;
            // 
            // txtTime
            // 
            this.txtTime.HeaderText = "Time:";
            this.txtTime.Name = "txtTime";
            this.txtTime.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.txtTime.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // txtDay
            // 
            this.txtDay.HeaderText = "Day:";
            this.txtDay.Name = "txtDay";
            this.txtDay.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.txtDay.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // txtRoom
            // 
            this.txtRoom.HeaderText = "Room:";
            this.txtRoom.Name = "txtRoom";
            this.txtRoom.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.txtRoom.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(972, 776);
            this.Controls.Add(this.btnClearSchedule);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnClearStudent);
            this.Controls.Add(this.btnCompute);
            this.Controls.Add(this.txtDiscount);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.txtGrandTotal);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.txtAmountDue);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.txt3rdInstallment);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.txt2ndInstallment);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.txt1stInstallment);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.txtDownpayment);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.txtInstallmentCharge);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.txtDisplayMode);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.txtTotalTuitionAndFees);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.txtTotalOtherFee);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.txtExamBookletFee);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txtCiscoLabFee);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtSapFee);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txtComLabFee);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtMiscFees);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtTotalTuitionFee);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtTotalCredUnits);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cboMode);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cboScholar);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cboYearLevel);
            this.Controls.Add(this.txtStudentNo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpDateEnrolled);
            this.Controls.Add(this.cboProgram);
            this.Controls.Add(this.txtStudentName);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.ComboBox cboProgram;
        private System.Windows.Forms.DateTimePicker dtpDateEnrolled;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtStudentNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboYearLevel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cboScholar;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cboMode;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtTotalCredUnits;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtTotalTuitionFee;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtMiscFees;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtComLabFee;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtSapFee;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtCiscoLabFee;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtExamBookletFee;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtTotalOtherFee;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtTotalTuitionAndFees;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtDisplayMode;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtInstallmentCharge;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtDownpayment;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txt1stInstallment;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txt2ndInstallment;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox txt3rdInstallment;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtAmountDue;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txtGrandTotal;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Button btnCompute;
        private System.Windows.Forms.Button btnClearStudent;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnClearSchedule;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtCourse;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtSec;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn LecUnits;
        private System.Windows.Forms.DataGridViewTextBoxColumn LabUnits;
        private System.Windows.Forms.DataGridViewTextBoxColumn CredUnits;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtDay;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRoom;
    }
}

