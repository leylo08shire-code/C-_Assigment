using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Students
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                string fullname = txtFullname.Text.Trim();

                if (fullname.Any(char.IsDigit))
                {
                    MessageBox.Show("Only letters are accepted");
                    return;
                }

                if (!char.IsUpper(fullname[0])) 
                {
                    MessageBox.Show("First letter must be uppercase");
                    return;
                }

                if (fullname.Length < 12)
                {
                    MessageBox.Show("Please insert fullname");
                    return;
                }
            }


            try
            {
                // Reading three marks
                // Create a variable to store marks
                double Programming, database, networking;

                // Convert string into double using parse method
                Programming = double.Parse(txtProgramming.Text);
                database = double.Parse(txtDatabase.Text);
                networking = double.Parse(txtNetworking.Text);

                // Reading student name
                // Creating variable to store (fullname)
                string fullName;
                fullName = txtStudentName.Text.Trim();

                // Checking fullname is empty
                if (fullName == "")
                {
                    MessageBox.Show("Fadlan soo gali magacada");
                    return;
                }

                // Check if the student name contains numbers.
                // Reject the name if it contains any numbers.
                if (fullName.Any(char.IsDigit))
                {
                    MessageBox.Show("Fullname is not allowed numbers");
                    return;
                }

                if (!char.IsUpper(fullName[0]))
                {
                    MessageBox.Show("First letter is uppercase");
                    return;
                }

                // Check if the student name contains at least 12 characters.
                // Reject the name if it contains fewer than 12 characters.
                if (fullName.Length < 12)
                {
                    MessageBox.Show("Please insert fullname");
                    return;
                }

                if (!validatemarks(Programming, database, networking))
                {
                    MessageBox.Show("Marks input between(1 ilaa 100)");
                    return;
                }

                // Calling the sum function
                double sumsmarks;
                sumsmarks = Sum(Programming, database, networking);
                // Display the label
                lblTotal.Text = sumsmarks.ToString();

                // Calling the function - average
                double Avg;
                Avg = Averaga(sumsmarks);
                // Display the results using label
                lblAverage.Text = Avg.ToString("f2");

                // Calling function grades
                string gradess;
                gradess = grades(Avg);
                lblgrade.Text = gradess;

                // Calling function status
                string statuss;
                statuss = status(Avg);
                lblstatus.Text = statuss;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("Marks Waxa loo ogolyahay double kaliya");
            }
        } // End of button


        // Create function is used (validate marks)
        public bool validatemarks(double p, double d, double n)
        {
            if (p < 0 || p > 100 || d < 0 || d > 100 || n < 0 || n > 100)
            {
                return false;
            }
            return true;
        }

        // Create function is used Sum
        public double Sum(double p, double d, double n)
        {
            // Create local variable is used marks
            double sum = p + d + n;
            return sum;
        }

        // Create function to calculate average marks
        public double Averaga(double total)
        {
            // Create local variable to store average
            double avg;
            avg = total / 3;
            return avg;
        }

        // Create function using grades
        public string grades(double grade)
        {
            if (grade >= 90)
            {
                return "A";
            }
            else if (grade >= 80)
            {
                return "B";
            }
            else
            {
                return "Fail";
            }
        }

        public string status(double status)
        {
            if (status >= 50)
            {
                return "Pass";
            }
            else
            {
                return "Fail";
            }
        }
    }
}
        








