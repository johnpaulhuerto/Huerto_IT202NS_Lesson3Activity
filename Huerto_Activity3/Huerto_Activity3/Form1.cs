using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Huerto_Activity3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboProgram.Items.AddRange(new string[] { "BSIT", "BSCS", "BSECE", "BSEE", "BSME", "BSIE" });
            cboMode.Items.AddRange(new string[] { "Cash", "Installment" });
            cboMode.SelectedItem = "Installment"; 

            cboScholar.Items.Add("None");
            cboScholar.Items.Add("Full Scholar");
            cboScholar.Items.Add("Partial Scholar");
            cboScholar.SelectedIndex = 0; 

          
            cboYearLevel.Items.AddRange(new string[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
              
                const double LEC_RATE = 1500.00;
                const double LAB_RATE = 2500.00;
                const double CISCO_FEE = 4500.00;
                const double SAP_FEE = 2000.00;
                const double EXAM_BOOKLET = 450.00;
                const double DOWNPAYMENT_AMT = 8000.00;
                const double INSTALLMENT_FEE = 500.00; 

                double totalLec = 0;
                double totalLab = 0;
                double totalCredits = 0;

                
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (!row.IsNewRow && row.Cells["LecUnits"].Value != null && row.Cells["LabUnits"].Value != null)
                    {
                        double lec = Convert.ToDouble(row.Cells["LecUnits"].Value);
                        double lab = Convert.ToDouble(row.Cells["LabUnits"].Value);

                        totalLec += lec;
                        totalLab += lab;
                        totalCredits += (lec + lab);
                    }
                }

                
                double tuitionFee = totalLec * LEC_RATE;
                double computerLabFee = totalLab * LAB_RATE;
                double otherFees = computerLabFee + SAP_FEE + CISCO_FEE + EXAM_BOOKLET;
                double totalTuitionAndFees = tuitionFee + otherFees;

                
                double discount = 0;
                if (cboScholar.Text == "Full Scholar")
                    discount = tuitionFee;
                else if (cboScholar.Text == "Partial Scholar")
                    discount = tuitionFee * 0.50;

                
                double currentInstallCharge = 0;
                if (cboMode.Text == "Installment")
                {
                    currentInstallCharge = INSTALLMENT_FEE;
                }

                
                double grandTotal = (totalTuitionAndFees - discount) + currentInstallCharge;

               

                
                txtTotalCredUnits.Text = totalCredits.ToString();

                
                txtTotalTuitionFee.Text = tuitionFee.ToString("N2");
                txtComLabFee.Text = computerLabFee.ToString("N2");
                txtSapFee.Text = SAP_FEE.ToString("N2");
                txtCiscoLabFee.Text = CISCO_FEE.ToString("N2");
                txtExamBookletFee.Text = EXAM_BOOKLET.ToString("N2");
                txtTotalOtherFee.Text = otherFees.ToString("N2");
                txtMiscFees.Text = otherFees.ToString("N2");

                
                txtTotalTuitionAndFees.Text = totalTuitionAndFees.ToString("N2");
                txtDisplayMode.Text = cboMode.Text;
                txtInstallmentCharge.Text = currentInstallCharge.ToString("N2"); 
                txtDiscount.Text = discount.ToString("N2");
                txtGrandTotal.Text = grandTotal.ToString("N2");
                txtAmountDue.Text = grandTotal.ToString("N2");

                
                txtDownpayment.Text = DOWNPAYMENT_AMT.ToString("N2");
                double balance = grandTotal - DOWNPAYMENT_AMT;
                double perInstallment = (balance > 0) ? balance / 3 : 0;

                txt1stInstallment.Text = perInstallment.ToString("N2");
                txt2ndInstallment.Text = perInstallment.ToString("N2");
                txt3rdInstallment.Text = perInstallment.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: Please check your unit entries. " + ex.Message);
            }
        } 


        private void btnClearStudent_Click(object sender, EventArgs e)
        {
            txtStudentName.Clear();
            txtStudentNo.Clear();
            cboProgram.SelectedIndex = -1;
            cboYearLevel.SelectedIndex = -1;
            cboScholar.SelectedIndex = -1;
            cboMode.SelectedIndex = -1;
        }

        private void btnClearSchedule_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox) { ((TextBox)c).Clear(); }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox19_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
