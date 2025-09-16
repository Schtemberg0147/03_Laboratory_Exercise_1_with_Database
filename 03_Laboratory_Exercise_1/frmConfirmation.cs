using _03_Laboratory_Exercise_1.Delegates;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03_Laboratory_Exercise_1
{
    public partial class frmConfirmation : Form 
    {
        bool successful = false;
        public frmConfirmation()
        {
            InitializeComponent();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Once submit is clicked, all data from the student information class will be inserted to the database
            AddStudentRecordsToDatabase(StudentInformationClass.SetStudentNo, StudentInformationClass.SetProgram, StudentInformationClass.SetFullName,
                StudentInformationClass.SetAge, StudentInformationClass.SetGender.ToString(), StudentInformationClass.SetBirthday, 
                $"+63{StudentInformationClass.SetContactNo.ToString()}");
        }

        private void frmConfirmation_Load(object sender, EventArgs e)
        {
            lblStudentNo.Text = StudentInformationClass.SetStudentNo.ToString();
            lblName.Text = StudentInformationClass.SetFullName;
            lblProgram.Text = StudentInformationClass.SetProgram;
            lblAge.Text = StudentInformationClass.SetAge.ToString();
            lblBirthday.Text = StudentInformationClass.SetBirthday;
            lblGender.Text = StudentInformationClass.SetGender.ToString();
            lblContactNo.Text = $"+63{StudentInformationClass.SetContactNo.ToString()}";
        }

        public void AddStudentRecordsToDatabase(int studentNo, string program, string fullName, int age, string gender, string birthday, string contactNo)
        {
            //Connecting the to the Students Table from server DESKTOP-4NE9TPC 
            string connectionstring = "data source=DESKTOP-4NE9TPC; initial catalog=StudentRegistration; Integrated Security=True";

            //Query for inserting data from c# to sql server database
            string query = "INSERT INTO Students (StudentNum, Program, FullName, Age, Gender, Birthday, ContactNo) " +
                "VALUES (@studentnum, @program, @fullname, @age, @gender, @birthday, @contactno)";

            using (SqlConnection connection = new SqlConnection(connectionstring))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    successful = true;
                    command.Parameters.AddWithValue("@studentnum", studentNo.ToString());
                    command.Parameters.AddWithValue("@program", program);
                    command.Parameters.AddWithValue("@fullname", fullName);
                    command.Parameters.AddWithValue("@age", age);
                    command.Parameters.AddWithValue("@gender", gender);
                    command.Parameters.AddWithValue("@birthday", birthday);
                    command.Parameters.AddWithValue("@contactno", contactNo);

                    connection.Open();
                    //Runs insert command
                    command.ExecuteNonQuery();
                    connection.Close();
                }
                catch (SqlException sqle) //This handles the duplicate student number error
                {
                    successful = false;
                    MessageBox.Show("Student number already exists.");
                }
            }
            //If the submission is successful then this message will pop up to notify the user
            if (successful)
            {
                MessageBox.Show("Registration Successful!");
            }
        }
    }
}
