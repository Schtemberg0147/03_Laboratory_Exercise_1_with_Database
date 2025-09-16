using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using _03_Laboratory_Exercise_1.Delegates;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data.SqlClient;

namespace _03_Laboratory_Exercise_1
{
    public partial class frmRegistration : Form
    {
        AllRecords records;
        // private variables declaration 
        private string _FullName;
        private int _Age;
        private long _ContactNo;
        private long _StudentNo;
        bool successful = false;

        public frmRegistration()
        {
            InitializeComponent();
            records = new AllRecords();
        }

        private void frmRegistration_Load(object sender, EventArgs e)
        {
            records.Show();
            string[] ListOfProgram = new string[] {
                "BS Information Technology",
                "BS Computer Science",
                "BS Information Systems",
                "BS in Accountancy",
                "BS in Hospitality Management",
                "BS in Tourism Management"
            };

            for (int i = 0; i < 6; i++)
            {
                cbPrograms.Items.Add(ListOfProgram[i].ToString());
            }

            string[] ListOfGender = new string[] {
                "Male",
                "Female",
                "Non-Binary"
            };

            for (int i = 0; i < 3;  i++)
            {
                cbGender.Items.Add(ListOfGender[i].ToString());
            }

        }

        public long StudentNumber(string studNum)
        {

            _StudentNo = long.Parse(studNum);

            return _StudentNo;
        }

        public long ContactNo(string Contact)
        {
            if (Regex.IsMatch(Contact, @"^9[0-9]{9}$"))
            {
                _ContactNo = long.Parse(Contact);
            }
            else
            {
                MessageBox.Show("Invalid Input. Please Try Again.");
            }

            return _ContactNo;
        }

        public string FullName(string LastName, string FirstName, string MiddleInitial)
        {
            if (Regex.IsMatch(LastName, @"^[a-zA-Z]+$") || Regex.IsMatch(FirstName, @"^[a-zA-Z]+$") || Regex.IsMatch(MiddleInitial, @"^[a-zA-Z]+$"))
            {
                _FullName = LastName + ", " + FirstName + ", " + MiddleInitial;
            }

            return _FullName;
        }

        public int Age(string age)
        {
            if (Regex.IsMatch(age, @"^[0-9]{1,3}$"))
            {
                _Age = Int32.Parse(age);
            }

            return _Age;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                StudentInformationClass.SetFullName = FullName(txtLastName.Text,
                txtFirstName.Text, txtMiddleInitial.Text);
                StudentInformationClass.SetStudentNo = (int)StudentNumber(txtStudentNo.Text);
                StudentInformationClass.SetProgram = cbPrograms.Text;
                StudentInformationClass.SetGender = cbGender.Text;
                StudentInformationClass.SetContactNo = ContactNo(txtContactNo.Text);
                StudentInformationClass.SetAge = Age(txtAge.Text);
                StudentInformationClass.SetBirthday = datePickerBirthday.Value.ToString("yyyy-MM-dd");
                successful = true;
            }
            catch (FormatException fe)
            {
                MessageBox.Show("Format Exception");
                successful = false;
            }
            catch (ArgumentNullException an)
            {
                MessageBox.Show("Argument Null Exception");
                successful = false;
            }
            catch (OverflowException of)
            {
                MessageBox.Show("Overflow Exception");
                successful = false;
            }

            if (successful)
            {
                frmConfirmation frm = new frmConfirmation();
                frm.ShowDialog();
            }
        }

        
    }
}
