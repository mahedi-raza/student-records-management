using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using VPLAssistPlus.Models;
using VPLAssistPlus.Services;
using System.Windows.Forms;

namespace VPLAssistPlus
{
    public partial class MainForm : Form
    {

        private DataService dataService;
        private List<Student> students;
        private bool isEditMode = false;

        public MainForm()
        {
            InitializeComponent();
            dataService = new DataService();
            students = new List<Student>();
        }

        // Form Load Event
        private void MainForm_Load(object sender, EventArgs e)
        {
            InitializeDataGridView();
            LoadDataWithThread();
            txtID.Text = dataService.GetNextID().ToString();
        }


        // Initialize DataGridView Columns
        private void InitializeDataGridView()
        {
            dgvStudents.AutoGenerateColumns = false;
            dgvStudents.Columns.Clear();

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ID",
                HeaderText = "ID",
                Width = 50
            });

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Name",
                Width = 150
            });

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Email",
                HeaderText = "Email",
                Width = 200
            });

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Age",
                HeaderText = "Age",
                Width = 60
            });

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Marks",
                HeaderText = "Marks",
                Width = 80
            });

            dgvStudents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Course",
                HeaderText = "Course",
                Width = 200
            });

            // Add Grade column (calculated)
            DataGridViewTextBoxColumn gradeColumn = new DataGridViewTextBoxColumn
            {
                Name = "Grade",
                HeaderText = "Grade",
                Width = 80
            };
            dgvStudents.Columns.Add(gradeColumn);

            // Handle CellFormatting to show grade
            dgvStudents.CellFormatting += DgvStudents_CellFormatting;
        }


        // Cell Formatting to show calculated grade
        private void DgvStudents_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvStudents.Columns[e.ColumnIndex].Name == "Grade")
            {
                if (e.RowIndex >= 0 && e.RowIndex < students.Count)
                {
                    e.Value = students[e.RowIndex].GetGrade();
                }
            }
        }



        // MULTITHREADING: Load Data in Background Thread
        private void LoadDataWithThread()
        {
            lblStatus.Text = "Loading data...";
            lblStatus.ForeColor = Color.Orange;

            // Use Task to load data asynchronously
            Task.Run(() =>
            {
                // Simulate delay for demonstration
                Thread.Sleep(1000);

                try
                {
                    var loadedStudents = dataService.LoadStudents();

                    // Update UI on main thread
                    this.Invoke((MethodInvoker)delegate
                    {
                        students = loadedStudents;
                        RefreshDataGridView();
                        lblStatus.Text = $"Loaded {students.Count} students successfully";
                        lblStatus.ForeColor = Color.LightGreen;
                    });
                }
                catch (Exception ex)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        lblStatus.Text = "Error loading data";
                        lblStatus.ForeColor = Color.LightPink;
                        MessageBox.Show("Error: " + ex.Message, "Load Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    });
                }
            });
        }



        // Refresh DataGridView
        private void RefreshDataGridView()
        {
            try
            {
                // Clear the datasource
                dgvStudents.DataSource = null;

                // Re-bind with the updated list
                if (students != null && students.Count > 0)
                {
                    // Create a binding list for better refresh
                    dgvStudents.DataSource = new System.ComponentModel.BindingList<Student>(students);
                }

                // Refresh the display
                dgvStudents.Refresh();

                // Clear any selection
                dgvStudents.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error refreshing grid: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        // Add Button Click
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter student name", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Please enter email", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }

                if (!int.TryParse(txtAge.Text, out int age) || age < 15 || age > 100)
                {
                    MessageBox.Show("Please enter valid age (15-100)", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAge.Focus();
                    return;
                }

                if (!double.TryParse(txtMarks.Text, out double marks) || marks < 0 || marks > 100)
                {
                    MessageBox.Show("Please enter valid marks (0-100)", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMarks.Focus();
                    return;
                }

                if (cmbCourse.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a course", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbCourse.Focus();
                    return;
                }

                // Create new student
                Student newStudent = new Student
                {
                    ID = dataService.GetNextID(),
                    Name = txtName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Age = age,
                    Marks = marks,
                    Course = cmbCourse.SelectedItem.ToString()
                };

                // Add to data service
                dataService.AddStudent(newStudent);

                students = dataService.LoadStudents(); // Reload from file to ensure sync

                // Refresh UI
                RefreshDataGridView();
                ClearFields();
                txtID.Text = dataService.GetNextID().ToString();

                lblStatus.Text = $"Student '{newStudent.Name}' added successfully";
                lblStatus.ForeColor = Color.LightGreen;

                MessageBox.Show("Student added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding student: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Update Button Click
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that we have an ID (meaning a student is selected)
                if (string.IsNullOrWhiteSpace(txtID.Text))
                {
                    MessageBox.Show("Please select a student from the grid to update",
                        "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate all fields
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter student name", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Please enter email", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }

                if (!int.TryParse(txtAge.Text, out int age) || age < 15 || age > 100)
                {
                    MessageBox.Show("Please enter valid age (15-100)", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAge.Focus();
                    return;
                }

                if (!double.TryParse(txtMarks.Text, out double marks) || marks < 0 || marks > 100)
                {
                    MessageBox.Show("Please enter valid marks (0-100)", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMarks.Focus();
                    return;
                }

                if (cmbCourse.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a course", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbCourse.Focus();
                    return;
                }

                // Get the ID
                int id = int.Parse(txtID.Text);

                // Create updated student object
                Student updatedStudent = new Student
                {
                    ID = id,
                    Name = txtName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Age = age,
                    Marks = marks,
                    Course = cmbCourse.SelectedItem.ToString()
                };

                // Update in service
                dataService.UpdateStudent(updatedStudent);

                // Reload complete student list
                students = dataService.LoadStudents();

                // Refresh grid
                RefreshDataGridView();

                // Clear fields
                ClearFields();

                lblStatus.Text = $"Student '{updatedStudent.Name}' updated successfully";
                lblStatus.ForeColor = Color.LightBlue;

                MessageBox.Show($"Student '{updatedStudent.Name}' updated successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating student: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Delete Button Click
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if a row is selected
                if (dgvStudents.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a student to delete", "No Selection",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get the row index
                int rowIndex = dgvStudents.SelectedRows[0].Index;

                // Make sure index is valid
                if (rowIndex < 0 || rowIndex >= students.Count)
                {
                    MessageBox.Show("Invalid selection. Please try again.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get the student from the list
                Student studentToDelete = students[rowIndex];

                // Confirm deletion
                var confirmResult = MessageBox.Show(
                    $"Are you sure you want to delete:\n\n" +
                    $"Name: {studentToDelete.Name}\n" +
                    $"Email: {studentToDelete.Email}\n" +
                    $"Course: {studentToDelete.Course}",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    // Delete from service
                    dataService.DeleteStudent(studentToDelete.ID);

                    // Reload the complete list
                    students = dataService.LoadStudents();

                    // Refresh the grid
                    RefreshDataGridView();

                    // Clear the input fields
                    ClearFields();

                    lblStatus.Text = $"Student '{studentToDelete.Name}' deleted successfully";
                    lblStatus.ForeColor = Color.LightCoral;

                    MessageBox.Show($"Student '{studentToDelete.Name}' deleted successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting student: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // Clear Button Click
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }


        // Clear all input fields
        private void ClearFields()
        {
            try
            {
                // Get next available ID
                txtID.Text = dataService.GetNextID().ToString();

                // Clear all text fields
                txtName.Clear();
                txtEmail.Clear();
                txtAge.Clear();
                txtMarks.Clear();

                // Reset course dropdown
                cmbCourse.SelectedIndex = -1;

                // Disable edit mode
                isEditMode = false;

                // Clear grid selection
                if (dgvStudents.Rows.Count > 0)
                {
                    dgvStudents.ClearSelection();
                }

                // Update status
                lblStatus.Text = "Fields cleared - Ready to add new student";
                lblStatus.ForeColor = Color.LightGray;

                // Focus on name field
                txtName.Focus();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Clear error: " + ex.Message);
            }
        }



        // Load Button Click (Reload data with threading)
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadDataWithThread();
        }


        // Search Button Click
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtSearch.Text.Trim();

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    MessageBox.Show("Please enter a name to search", "Empty Search",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var results = dataService.SearchByName(searchTerm);

                if (results.Count == 0)
                {
                    MessageBox.Show($"No students found with name containing '{searchTerm}'",
                        "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = "No results found";
                    lblStatus.ForeColor = Color.LightYellow;
                }
                else
                {
                    dgvStudents.DataSource = null;
                    dgvStudents.DataSource = results;
                    lblStatus.Text = $"Found {results.Count} student(s)";
                    lblStatus.ForeColor = Color.LightGreen;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Show All Button Click
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            try
            {
                txtSearch.Clear();

                // Reload all students from file
                students = dataService.LoadStudents();

                // Refresh the grid
                RefreshDataGridView();

                lblStatus.Text = $"Showing all {students.Count} students";
                lblStatus.ForeColor = Color.LightBlue;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // Statistics Button Click
        private void btnStats_Click(object sender, EventArgs e)
        {
            try
            {
                if (students.Count == 0)
                {
                    MessageBox.Show("No students in the database", "No Data",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                double avgMarks = dataService.GetAverageMarks();
                Student topStudent = dataService.GetTopStudent();
                int totalStudents = students.Count;

                // Count students per grade
                int gradeA = students.Count(s => s.GetGrade() == "A");
                int gradeBPlus = students.Count(s => s.GetGrade() == "B+");
                int gradeB = students.Count(s => s.GetGrade() == "B");
                int gradeCPlus = students.Count(s => s.GetGrade() == "C+");
                int gradeC = students.Count(s => s.GetGrade() == "C");
                int gradeF = students.Count(s => s.GetGrade() == "F");

                string statsMessage = $"STUDENT STATISTICS\n\n" +
                                      $"Total Students: {totalStudents}\n" +
                                      $"Average Marks: {avgMarks:F2}%\n\n" +
                                      $"Top Student:\n" +
                                      $"   {topStudent.Name} - {topStudent.Marks}% ({topStudent.GetGrade()})\n\n" +
                                      $"Grade Distribution:\n" +
                                      $"   A  : {gradeA} students\n" +
                                      $"   B+ : {gradeBPlus} students\n" +
                                      $"   B  : {gradeB} students\n" +
                                      $"   C+ : {gradeCPlus} students\n" +
                                      $"   C  : {gradeC} students\n" +
                                      $"   F  : {gradeF} students";

                MessageBox.Show(statsMessage, "Statistics",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblStatus.Text = $"Average: {avgMarks:F2}% | Top: {topStudent.Name}";
                lblStatus.ForeColor = Color.LightGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating statistics: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        // DataGridView Selection Changed
        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                // Make sure we have a valid selection and data
                if (dgvStudents.SelectedRows.Count > 0 &&
                    dgvStudents.Rows.Count > 0 &&
                    students != null &&
                    students.Count > 0)
                {
                    var row = dgvStudents.SelectedRows[0];

                    // Get the row index
                    int rowIndex = row.Index;

                    // Make sure the index is valid
                    if (rowIndex >= 0 && rowIndex < students.Count)
                    {
                        // Get the student from the list directly
                        Student selectedStudent = students[rowIndex];

                        // Fill the form fields
                        txtID.Text = selectedStudent.ID.ToString();
                        txtName.Text = selectedStudent.Name;
                        txtEmail.Text = selectedStudent.Email;
                        txtAge.Text = selectedStudent.Age.ToString();
                        txtMarks.Text = selectedStudent.Marks.ToString();
                        cmbCourse.SelectedItem = selectedStudent.Course;

                        // Enable edit mode
                        isEditMode = true;

                        // Update status
                        lblStatus.Text = $"Selected: {selectedStudent.Name} - Ready to Update or Delete";
                        lblStatus.ForeColor = Color.LightBlue;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                System.Diagnostics.Debug.WriteLine("Selection error: " + ex.Message);
            }
        }
    }
}
