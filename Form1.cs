using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace CASIANO_IT201WM_LESSON3ACTIVITY
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            programComboBox.Items.Add("BS Information Technology");
            programComboBox.Items.Add("BS Computer Engineering ");
            programComboBox.Items.Add("BS Electrical Engineering");
            programComboBox.Items.Add("BS Computer Science");
            programComboBox.Items.Add("BS Mechanical Engineering");
            programComboBox.Items.Add("BS Industrial Engineering");
        }

        private void txtTotalTuition_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnComputeFees_Click(object sender, EventArgs e)
        {
            double LEC_RATE = 1500.00;
            double LAB_RATE = 2500.00;
            double CISCO_VAL = 4500.00, SAP_VAL = 2000.00, BOOKLET_VAL = 450.00;
            double DOWN_PAY = 8000.00;
           
            double GetVal(TextBox tb)
            {
                if (double.TryParse(tb.Text, out double val)) return val;
                return 0;
            }

            
            double totalLec = GetVal(txtLecUnit1) + GetVal(txtLecUnit2) + GetVal(txtLecUnit3) + GetVal(txtLecUnit4) +
                              GetVal(txtLecUnit5) + GetVal(txtLecUnit6) + GetVal(txtLecUnit7);

            double totalLab = GetVal(txtLabUnit1) + GetVal(txtLabUnit2) + GetVal(txtLabUnit3) + GetVal(txtLabUnit4) +
                              GetVal(txtLabUnit5) + GetVal(txtLabUnit6) + GetVal(txtLabUnit7);
            txtCredUnit1.Text = (GetVal(txtLecUnit1) + GetVal(txtLabUnit1)).ToString();
            txtCredUnit2.Text = (GetVal(txtLecUnit2) + GetVal(txtLabUnit2)).ToString();
            txtCredUnit3.Text = (GetVal(txtLecUnit3) + GetVal(txtLabUnit3)).ToString();
            txtCredUnit4.Text = (GetVal(txtLecUnit4) + GetVal(txtLabUnit4)).ToString();
            txtCredUnit5.Text = (GetVal(txtLecUnit5) + GetVal(txtLabUnit5)).ToString();
            txtCredUnit6.Text = (GetVal(txtLecUnit6) + GetVal(txtLabUnit6)).ToString();
            txtCredUnit7.Text = (GetVal(txtLecUnit7) + GetVal(txtLabUnit7)).ToString();

            double tuitionTotal = totalLec * LEC_RATE;
            double compLabTotal = totalLab * LAB_RATE;
            double miscTotal = CISCO_VAL + SAP_VAL + BOOKLET_VAL;
            double totalOtherFees = compLabTotal + miscTotal;
            double grandTotal = tuitionTotal + totalOtherFees;
            double totalTuitionAndFees = tuitionTotal + compLabTotal + miscTotal;

            double amountDue = grandTotal - DOWN_PAY;
            double perInstallment = amountDue / 3;
            
            txtTotalCreditUnit.Text = (totalLec + totalLab).ToString();
            txtTotalOtherFee.Text = tuitionTotal.ToString("N2");
            txtComLabFee.Text = compLabTotal.ToString("N2");
            txtSapFee.Text = SAP_VAL.ToString("N2");
            txtCiscoFee.Text = CISCO_VAL.ToString("N2");
            txtBooklet.Text = BOOKLET_VAL.ToString("N2");
            txtTotalOtherFee.Text = totalOtherFees.ToString("N2");
            txtGrandFee.Text = grandTotal.ToString("N2");
            txtAmountDue.Text = amountDue.ToString("N2");
            txtTotalTuitionFee.Text = tuitionTotal.ToString("N2");
            txtMiscFee.Text = miscTotal.ToString("N2");
            txtDownpayment.Text = DOWN_PAY.ToString("N2");
            txtTotalTuitionAndFees.Text = totalTuitionAndFees.ToString("N2");
            txtInstallment1.Text = perInstallment.ToString("N2");
            txtInstallment2.Text = perInstallment.ToString("N2");
            txtInstallment3.Text = perInstallment.ToString("N2");
            txtTotalOtherFee.Text = totalOtherFees.ToString("N2");
            txtGrandFee.Text = grandTotal.ToString("N2");
        }

        private void btnClearStudInfo_Click(object sender, EventArgs e)
        {

            foreach (Control c in panel1.Controls)
            {
                if (c is TextBox tb)
                {
                    tb.Clear();
                }
            }

            txtTotalCreditUnit.Clear();
            txtGrandFee.Clear();

        }

        private void btnClearSchedOfCourses_Click(object sender, EventArgs e)
        {
            
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void grpSchedule_Enter(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox60_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox41_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void lblStudentName_Click(object sender, EventArgs e)
        {

        }
    }
}
