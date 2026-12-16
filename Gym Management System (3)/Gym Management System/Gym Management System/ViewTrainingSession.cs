using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gym_Management_System
{
    public partial class ViewTrainingSession : Form
    {
        // =========================================================
        // VALUES FROM THE SELECTED DATAGRIDVIEW ROW
        // =========================================================

        private string selectedMemberID;
        private string selectedTimeID;
        private DateTime originalSessionDate;


        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public ViewTrainingSession()
        {
            InitializeComponent();
        }


        // =========================================================
        // FORM LOAD
        // =========================================================

        private void ViewTrainingSession_Load(object sender, EventArgs e)
        {
            // Load Time Slot table
            this.time_SlotTableAdapter.Fill(
                this.groupWst23DataSet.Time_Slot);

            // Load Member table
            this.memberTableAdapter.Fill(
                this.groupWst23DataSet.Member);

            // Load Training Session table
            this.training_SessionTableAdapter.Fill(
                this.groupWst23DataSet.Training_Session);

            // Clear validation when user changes fields
            SessionIDtxt.TextChanged += ClearError;
            AttendanceCb.SelectedIndexChanged += ClearComboError;
            SessionStatusCb.SelectedIndexChanged += ClearComboError;
        }


        // =========================================================
        // DATAGRIDVIEW ROW CLICK
        // =========================================================

        private void guna2DataGridView1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            // Ignore header clicks
            if (e.RowIndex < 0)
                return;

            if (guna2DataGridView1.CurrentRow == null)
                return;

            try
            {
                DataGridViewRow row =
                    guna2DataGridView1.Rows[e.RowIndex];


                // =================================================
                // SESSION ID
                // Column 0 = Session_ID
                // =================================================

                if (row.Cells[0].Value == null ||
                    string.IsNullOrWhiteSpace(
                        row.Cells[0].Value.ToString()))
                {
                    MessageBox.Show(
                        "Selected row has no Session ID.",
                        "Invalid Selection",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                SessionIDtxt.Text =
                    row.Cells[0].Value.ToString();


                // =================================================
                // MEMBER ID
                // Column 1 = Member_ID
                // =================================================

                if (row.Cells[1].Value != null)
                {
                    selectedMemberID =
                        row.Cells[1].Value.ToString();

                    // Display Member ID in your textbox
                    guna2TextBox1.Text =
                        selectedMemberID;
                }
                else
                {
                    selectedMemberID = string.Empty;
                    guna2TextBox1.Clear();
                }


                // =================================================
                // TIME ID
                // Column 3 = Time_ID
                // =================================================

                if (row.Cells[3].Value != null)
                {
                    selectedTimeID =
                        row.Cells[3].Value.ToString();
                }
                else
                {
                    selectedTimeID = string.Empty;
                }


                // =================================================
                // ORIGINAL SESSION DATE
                // Column 5 = Session_Date
                // =================================================

                if (row.Cells[5].Value != null &&
                    DateTime.TryParse(
                        row.Cells[5].Value.ToString(),
                        out DateTime sessionDate))
                {
                    // Save the ORIGINAL date.
                    // This is important because the user might
                    // change the date before clicking Update.

                    originalSessionDate = sessionDate;

                    // Display date in DateTimePicker
                    SessionDateTxt.Value = sessionDate;
                }


                // =================================================
                // STAFF ATTENDANCE
                // Column 6 = Staff_Attendance
                // =================================================

                if (row.Cells[6].Value != null)
                {
                    AttendanceCb.Text =
                        row.Cells[6].Value.ToString();
                }
                else
                {
                    AttendanceCb.Text = string.Empty;
                }


                // =================================================
                // SESSION STATUS
                // Column 10 = Session_Status
                // =================================================

                if (row.Cells[10].Value != null)
                {
                    SessionStatusCb.Text =
                        row.Cells[10].Value.ToString();
                }
                else
                {
                    SessionStatusCb.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error selecting row: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // =========================================================
        // UPDATE BUTTON
        // =========================================================

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            // Remove previous validation errors
            ClearValidationErrors();

            bool isValid = true;

            int sessionID;


            // =================================================
            // VALIDATE SESSION ID
            // =================================================

            if (!int.TryParse(
                SessionIDtxt.Text,
                out sessionID))
            {
                ShowError(
                    SessionIDtxt,
                    "Please select a valid Session ID.");

                isValid = false;
            }


            // =================================================
            // VALIDATE MEMBER ID
            // =================================================

            if (string.IsNullOrWhiteSpace(selectedMemberID))
            {
                ShowError(
                    guna2TextBox1,
                    "Please select a training session.");

                isValid = false;
            }


            // =================================================
            // VALIDATE TIME ID
            // =================================================

            if (string.IsNullOrWhiteSpace(selectedTimeID))
            {
                MessageBox.Show(
                    "The selected session does not have a valid Time ID.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                isValid = false;
            }


            // =================================================
            // VALIDATE ATTENDANCE
            // =================================================

            if (AttendanceCb.SelectedIndex == -1)
            {
                ShowError(
                    AttendanceCb,
                    "Please select Attendance.");

                isValid = false;
            }


            // =================================================
            // VALIDATE SESSION STATUS
            // =================================================

            if (SessionStatusCb.SelectedIndex == -1)
            {
                ShowError(
                    SessionStatusCb,
                    "Please select Session Status.");

                isValid = false;
            }


            // =================================================
            // STOP IF VALIDATION FAILED
            // =================================================

            if (!isValid)
            {
                return;
            }


            // =================================================
            // UPDATE DATABASE
            // =================================================

            try
            {
                this.training_SessionTableAdapter.UpdateTrainingSession(
                     SessionDateTxt.Value.ToString("yyyy-MM-dd"),
                     AttendanceCb.Text,
                     SessionStatusCb.Text,
                     sessionID.ToString(),
                     selectedMemberID,
                     selectedTimeID,
                     originalSessionDate.ToString("yyyy-MM-dd")
);


                // Reload the DataGridView
                this.training_SessionTableAdapter.Fill(
                    this.groupWst23DataSet.Training_Session);


                MessageBox.Show(
                    "Training session updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);


                ClearValidationErrors();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating training session:\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // =========================================================
        // SHOW ERROR
        // =========================================================

        private void ShowError(
            Control control,
            string message)
        {
            errorProvider1.SetError(
                control,
                message);


            if (control is Guna.UI2.WinForms.Guna2TextBox txt)
            {
                txt.BorderColor = Color.Red;
            }
            else if (control is ComboBox cb)
            {
                cb.BackColor = Color.MistyRose;
            }
        }


        // =========================================================
        // CLEAR ALL VALIDATION ERRORS
        // =========================================================

        private void ClearValidationErrors()
        {
            errorProvider1.Clear();

            SessionIDtxt.BorderColor =
                Color.Silver;

            guna2TextBox1.BorderColor =
                Color.Silver;

            AttendanceCb.BackColor =
                Color.White;

            SessionStatusCb.BackColor =
                Color.White;
        }


        // =========================================================
        // CLEAR TEXTBOX ERROR
        // =========================================================

        private void ClearError(
            object sender,
            EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2TextBox txt)
            {
                txt.BorderColor =
                    Color.Silver;

                errorProvider1.SetError(
                    txt,
                    "");
            }
        }


        // =========================================================
        // CLEAR COMBOBOX ERROR
        // =========================================================

        private void ClearComboError(
            object sender,
            EventArgs e)
        {
            if (sender is ComboBox cb)
            {
                cb.BackColor =
                    Color.White;

                errorProvider1.SetError(
                    cb,
                    "");
            }
        }


        // =========================================================
        // CLEAR BUTTON
        // =========================================================

        private void clearSessionBtn_Click(
            object sender,
            EventArgs e)
        {
            SessionIDtxt.Clear();

            guna2TextBox1.Clear();

            AttendanceCb.SelectedIndex = -1;

            SessionStatusCb.SelectedIndex = -1;

            // Reset stored values
            selectedMemberID = string.Empty;

            selectedTimeID = string.Empty;

            originalSessionDate = DateTime.MinValue;

            ClearValidationErrors();
        }


        // =========================================================
        // MEMBER SEARCH
        // =========================================================

        private void guna2TextBox1_TextChanged(
            object sender,
            EventArgs e)
        {
            this.memberTableAdapter.MemberSearchByNameOrID(
                this.groupWst23DataSet.Member,
                guna2TextBox1.Text,
                guna2TextBox1.Text);

            this.training_SessionTableAdapter.FillByMemberID(
                this.groupWst23DataSet.Training_Session,
                guna2TextBox1.Text);
        }
    }
}