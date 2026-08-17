using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PayRoll_Management_System
{
    public partial class Salary : Form
    {
        public Salary()
        {
            InitializeComponent();
            GetEmployees();
            GetAttendance();
            GETBonus();
            ShowSalary();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\anald\OneDrive\Documents\PayRollDB.mdf;Integrated Security=True;Connect Timeout=30");
        private void Clear()
        {
            EmpIdCb.Text = "";
            PresTb.Text = "";
            AbsTb.Text = "";
            ExcusedTb.Text = "";
            //Key = 0;
        }
        private void ShowSalary()
        {
            Con.Open();
            string Query = "select * from SalaryTb1";
            SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
            SqlCommandBuilder Builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            SalaryDGV.DataSource = ds.Tables[0];

            Con.Close();
        }
        private void GetEmployees()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("select * from EmployeeTb1", Con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("EmpId", typeof(int));
            dt.Load(Rdr);
            EmpIdCb.ValueMember = "EmpId";
            EmpIdCb.DataSource = dt;
            Con.Close();

        }
        private void GETBonus()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("select * from BonusTb1", Con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("BName", typeof(string));
            dt.Load(Rdr);
            BonusIdCb.ValueMember = "BName";
            BonusIdCb.DataSource = dt;
            Con.Close();

        }
        private void GetAttendance()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("select * from AttendanceTb1 where EmpId=" + EmpIdCb.SelectedValue.ToString() + "", Con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("AttNum", typeof(int));
            dt.Load(Rdr);
            AttNumCb.ValueMember = "AttNum";
            AttNumCb.DataSource = dt;
            Con.Close();

        }
        private void GetAttendanceData()
        {
            Con.Open();
            string Query = "select * from AttendanceTb1 where AttNum=" + AttNumCb.SelectedValue.ToString() + "";
            SqlCommand cmd = new SqlCommand(Query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                PresTb.Text = dr["DayPres"].ToString();
                AbsTb.Text = dr["DayAbs"].ToString();
                ExcusedTb.Text = dr["DayExcused"].ToString();
            }
            Con.Close();
        }
        private void GetEmployeeName()
        {
            Con.Open();
            string Query = "select * from EmployeeTb1 where EmpId=" + EmpIdCb.SelectedValue.ToString() + "";
            SqlCommand cmd = new SqlCommand(Query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                EmpNameTb.Text = dr["EmpName"].ToString();
                BaseSalaryTb.Text = dr["EmpBasSal"].ToString();
            }
            Con.Close();
        }
        private void GetBonusAmt()
        {
            Con.Open();
            string Query = "select * from BonusTb1 where BName='" + BonusIdCb.SelectedValue.ToString() + "'";
            SqlCommand cmd = new SqlCommand(Query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                BonusTb.Text = dr["BAmt"].ToString();
                BonusTb.Text = dr["BAmt"].ToString();
            }
            Con.Close();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (EmpNameTb.Text == "" || PresTb.Text == "" || AbsTb.Text == "" || ExcusedTb.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    string Period = SalDate.Value.Month + "-" + SalDate.Value.Year;
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("insert into SalaryTb1(EmpId,EmpName,EmpBasSal,EmpBonus,EmpAdvance,EmpTax,EmpBalance,SalPeriod)values(@EI,@EN,@EBS,@EBon,@EAd,@ETax,@EBalance,@SPer)", Con);
                    cmd.Parameters.AddWithValue("@EI", EmpIdCb.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@EN", EmpNameTb.Text);
                    cmd.Parameters.AddWithValue("@EBS", BaseSalaryTb.Text);
                    cmd.Parameters.AddWithValue("@EBon", BonusTb.Text);
                    cmd.Parameters.AddWithValue("@EAd", AdvanceTb.Text);
                    cmd.Parameters.AddWithValue("@ETax", TotTax);
                    cmd.Parameters.AddWithValue("@EBalance", GrdTot);
                    cmd.Parameters.AddWithValue("@SPer", Period);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Salary Saved");
                    Con.Close();
                    ShowSalary();
                    Clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void PresTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void EmpIdCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetEmployeeName();
            GetAttendance();
        }

        private void BonusIdCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetBonusAmt();
        }

        private void AttNumCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetAttendanceData();
        }
        int DailyBase = 0, Total = 0, Pres = 0, Abs = 0, Exc = 0;
        double GrdTot = 0, TotTax = 0;
        private void button2_Click(object sender, EventArgs e)
        {
            if (BaseSalaryTb.Text == "" || BonusTb.Text == "" || AdvanceTb.Text == "")
            {
                MessageBox.Show("Select The Employee");
            }
            else
            {
                Pres = Convert.ToInt32(PresTb.Text);
                Abs = Convert.ToInt32(AbsTb.Text);
                Exc = Convert.ToInt32(ExcusedTb.Text);
                DailyBase = Convert.ToInt32(BaseSalaryTb.Text) / 28;
                Total = ((DailyBase) * Pres) + ((DailyBase / 2) * Exc);
                double Tax = Total * 0.16;
                TotTax = Total - Tax;
                GrdTot = TotTax + Convert.ToInt32(BonusTb.Text);
                BalanceTb.Text = "Rs" + GrdTot;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void SalaryDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("pprnm", 500, 800);
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printDocument1_PrintPage_1(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString("A.B.ANALD CROOS", new Font("Averia", 12, FontStyle.Bold), Brushes.Red, new Point(160, 25));
            e.Graphics.DrawString("PayRoll Management System ", new Font("Averia", 12, FontStyle.Bold), Brushes.Black, new Point(125, 45));

            if (SalaryDGV.SelectedRows.Count > 0)
            {
                var row = SalaryDGV.SelectedRows[0];

                string SalNum = SalaryDGV.SelectedRows[0].Cells[0].Value?.ToString();
                string EmpId = SalaryDGV.SelectedRows[0].Cells[1].Value?.ToString();
                string EmpName = SalaryDGV.SelectedRows[0].Cells[2].Value?.ToString();
                string BasSal = SalaryDGV.SelectedRows[0].Cells[3].Value?.ToString();
                string Bonus = SalaryDGV.SelectedRows[0].Cells[4].Value?.ToString();
                string Advance = SalaryDGV.SelectedRows[0].Cells[5].Value?.ToString();
                string Tax = SalaryDGV.SelectedRows[0].Cells[6].Value?.ToString();
                string Balance = SalaryDGV.SelectedRows[0].Cells[7].Value?.ToString();
                string Period = SalaryDGV.SelectedRows[0].Cells[8].Value?.ToString();

                e.Graphics.DrawString("Salary Number : " + SalNum, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(50, 100));
                e.Graphics.DrawString("Employee ID : " + EmpId, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(50, 150));
                e.Graphics.DrawString("Employee Name : " + EmpName, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(250, 150));
                e.Graphics.DrawString("Base Salary : " + BasSal, new Font("Bellota", 10, FontStyle.Bold), Brushes.Blue, new Point(50, 180));
                e.Graphics.DrawString("Bonus : Rs " + Bonus, new Font("Bellota", 8, FontStyle.Bold), Brushes.Blue, new Point(50, 210));
                e.Graphics.DrawString("Advance On Salary: Rs " + Advance, new Font("Bellota", 8, FontStyle.Bold), Brushes.Blue, new Point(50, 240));
                e.Graphics.DrawString("Tax : Rs " + Tax, new Font("Bellota", 8, FontStyle.Bold), Brushes.Blue, new Point(50, 270));
                e.Graphics.DrawString("Total : Rs " + Balance, new Font("Bellota", 8, FontStyle.Bold), Brushes.Blue, new Point(50, 300));
                e.Graphics.DrawString("Period : " + Period, new Font("Bellota", 8, FontStyle.Bold), Brushes.Blue, new Point(50, 330));

                e.Graphics.DrawString("A.B.ANALD CROOS", new Font("Bellota", 12, FontStyle.Bold), Brushes.Crimson, new Point(150, 420));
            }
            else
            {
                MessageBox.Show("Please select a salary record before printing.");
            }

        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {

        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void Salary_Load(object sender, EventArgs e)
        {

        }
    }
}
