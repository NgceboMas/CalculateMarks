using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace STUDENT_MARKS_MANAGER
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblExam_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Check if the listbox is empty
            if(listBox1.Items.Count == 0)
            {
                MessageBox.Show("Theres nothing/ no information");
                return;
            }

            // Display Save As dialog box
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Creating StreamWriter object
                StreamWriter outputFile;

                // open the selesectrd file
                outputFile = File.CreateText(saveFileDialog1.FileName);

                // writing ListBox info
                foreach(var item in listBox1.Items)
                {
                    outputFile.WriteLine(item.ToString());
                }

                // closing
                outputFile.Close();

                MessageBox.Show("Student information saved successfully");

            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // claring textboxes
            txtName.Clear();
            txtAssignment.Clear();
            txtExam.Clear();
            txtNumber.Clear();
            txtTest.Clear();

            // clearing radio buttons
            rdoNormal.Checked = false;
            rdoWeighted.Checked = false;

            // clearing checkboxes
            cbIncludeAss.Checked = false;

            // clearing list box
            listBox1.Items.Clear();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void bntCalculate_Click(object sender, EventArgs e)
        {
            // now doing the magic
            try
            {
                string name = txtName.Text;
                // using tryparse
                if (!(double.TryParse(txtNumber.Text, out double num)))
                {
                    MessageBox.Show("Please enter a valid number");
                    return;
                }

                if (!double.TryParse(txtTest.Text, out double test))
                {
                    MessageBox.Show("Please enter a valid test score");
                    return;
                }

                if (test < 0 || test > 100)
                {
                    MessageBox.Show("Please enter a valid test score between 0 and 100");
                    return;
                }


                // Validate assignment if included
                double assignment = 0;

                if (cbIncludeAss.Checked)
                {
                    if (!double.TryParse(txtAssignment.Text, out assignment))
                    {
                        MessageBox.Show("Please enter a valid assignment score");
                        return;
                    }

                    if (assignment < 0 || assignment > 100)
                    {
                        MessageBox.Show("Please enter a valid assignment score between 0 and 100");
                        return;
                    }
                }


                // Validate exam
                if (!double.TryParse(txtExam.Text, out double exam))
                {
                    MessageBox.Show("Please enter a valid exam score");
                    return;
                }

                if (exam < 0 || exam > 100)
                {
                    MessageBox.Show("Please enter a valid exam score between 0 and 100");
                    return;
                }

                // variables
                const double TEST_WEIGHT = 0.30;
                const double ASSIGNMENT_WEIGHT = 0.20;
                const double EXAM_WEIGHT = 0.50;

                // calculating the final
                // if the assignmnet box is ticked
                // Check calculation method
                if (!rdoNormal.Checked && !rdoWeighted.Checked)
                {
                    MessageBox.Show("Please select a calculation method");
                    return;
                }

                double final_Mark;

                // Calculate final mark
                if (cbIncludeAss.Checked)
                {
                    if (rdoNormal.Checked)
                    {
                        final_Mark = (test * TEST_WEIGHT) +
                                     (assignment * ASSIGNMENT_WEIGHT) +
                                     (exam * EXAM_WEIGHT);
                    }
                    else
                    {
                        final_Mark = (test * 0.40) +
                                     (assignment * 0.20) +
                                     (exam * 0.40);
                    }
                }
                else
                {
                    // Test + exam = 100%
                    if (rdoNormal.Checked)
                    {
                        final_Mark = (test * 0.40) +
                                     (exam * 0.60);
                    }
                    else
                    {
                        final_Mark = (test * 0.50) +
                                     (exam * 0.50);
                    }
                }

                // Determine grade
                string grade;

                if (final_Mark >= 80)
                {
                    grade = "A";
                }
                else if (final_Mark >= 70)
                {
                    grade = "B";
                }
                else if (final_Mark >= 60)
                {
                    grade = "C";
                }
                else if (final_Mark >= 50)
                {
                    grade = "D";
                }
                else
                {
                    grade = "F";
                }

                // Display result
                listBox1.Items.Add(
                    "Name: " + name +
                    "| Final Mark: " + final_Mark.ToString("F2") +
                    "|Grade: " + grade
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);

            }

        }

        private void btnEExit_Click(object sender, EventArgs e)
        {
            // exiting..
            this.Close();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            // Display the Open File dialog
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Create a StreamReader
                    StreamReader inputFile;

                    // Open the selected file
                    inputFile = File.OpenText(openFileDialog1.FileName);

                    // Clear the current ListBox
                    listBox1.Items.Clear();

                    // Read the file until the end
                    while (!inputFile.EndOfStream)
                    {
                        // Read one line
                        string line = inputFile.ReadLine();

                        // Add the line to the ListBox
                        listBox1.Items.Add(line);
                    }

                    // Close the file
                    inputFile.Close();

                    MessageBox.Show("Student information loaded successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while loading: " + ex.Message);
                }
            }
        }

    }
}