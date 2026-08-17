using Microsoft.Data.SqlClient;
using System.Data;

namespace PayRoll_Management_System
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
            CountEmployees();
            CountManagers();
            SumSalary();
            SumBonus();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\anald\OneDrive\Documents\PayRollDB.mdf;Integrated Security=True;Connect Timeout=30");
        private void CountEmployees()
        {
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select count(*) from EmployeeTb1", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            EmpLbl.Text = dt.Rows[0][0].ToString();
            Con.Close();
        }
        private void CountManagers()
        {
            string Pos = "Manager";
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select count(*) from EmployeeTb1 where EmpPos='" + Pos + "'", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ManagerLbl.Text = dt.Rows[0][0].ToString();
            Con.Close();
        }
        private void SumSalary()
        { 
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select Sum(EmpBalance) from SalaryTb1", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            SalaryLbl.Text = "Rs "+ dt.Rows[0][0].ToString();
            Con.Close();
        }

        private void SumBonus()
        {
            Con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select Sum(EmpBonus) from SalaryTb1", Con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            BonusLbl.Text = "Rs "+dt.Rows[0][0].ToString();
            Con.Close();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
