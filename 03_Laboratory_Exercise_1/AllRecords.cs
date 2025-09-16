using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace _03_Laboratory_Exercise_1
{
    public partial class AllRecords : Form
    {
        public AllRecords()
        {
            InitializeComponent();
        }

        private void AllRecords_Load(object sender, EventArgs e)
        {
            FetchAllDataFromTheTable();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FetchAllDataFromTheTable();
        }

        private void FetchAllDataFromTheTable()
        {
            string connectionstring = "data source=DESKTOP-4NE9TPC; initial catalog=StudentRegistration; Integrated Security=True";
            string query = "Select * From Students;";
            SqlConnection connection = new SqlConnection(connectionstring);
            SqlDataAdapter dataadapter = new SqlDataAdapter(query, connection);
            DataSet ds = new DataSet();
            connection.Open();
            dataadapter.Fill(ds);
            connection.Close();

            dataGridView1.DataSource = ds.Tables[0];
        }
    }
}
