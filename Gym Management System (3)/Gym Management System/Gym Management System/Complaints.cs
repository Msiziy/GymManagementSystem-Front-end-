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
    public partial class Complaints : Form
    {
        public Complaints()
        {
            InitializeComponent();

		}

        private void CompliantListSearchTextBox_TextChanged(object sender, EventArgs e)
        {
            this.complaintsTableAdapter1.FilterByID(this.groupWst23DataSet1.Complaints, CompliantListSearchTextBox.Text, CompliantListSearchTextBox.Text);
        }

        private void Complaints_Load(object sender, EventArgs e)
        {
            this.complaintsTableAdapter1.Fill(this.groupWst23DataSet1.Complaints);
            TotalComplaintsCount();

		}
        private void ComplaintListSearchDataGrid_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore clicks on the column headers
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                ComplaintListSearchDataGrid.Rows[e.RowIndex];

            ComplaintIDTextBox.Text =
                GetCellValue(row, "Complaint_ID");

            CategoryTextBox.Text =
                GetCellValue(row, "Category");

            LocationTextBox.Text =
                GetCellValue(row, "Location");

            SubmittedAtTextBox.Text =
                GetCellValue(row, "Submitted_At");

            MemberTextBox.Text =
                GetCellValue(row, "Member_ID");

            IsAnonymousTextBox.Text =
                GetCellValue(row, "Is_Anonymous");

            DescriptionTextBox.Text =
                GetCellValue(row, "Description");
        }

        private string GetCellValue(
            DataGridViewRow row, string columnName)
        {
            foreach (DataGridViewColumn column
                in ComplaintListSearchDataGrid.Columns)
            {
                if (column.Name.Equals(
                        columnName, StringComparison.OrdinalIgnoreCase) ||
                    column.DataPropertyName.Equals(
                        columnName, StringComparison.OrdinalIgnoreCase))
                {
                    object value = row.Cells[column.Index].Value;

                    if (value == null || value == DBNull.Value)
                        return "";

                    return Convert.ToString(value);
                }
            }

            return "";
        }


		private void SubmitNotificationBtn_Click(object sender, EventArgs e)
		{
			string status = ReceiptientGroupComboBox.SelectedItem?.ToString();
			string managerResponse = MessageTextBox.Text;
			DateTime updatedAt = DateTime.Now;

			// Check whether the Complaint ID is a valid integer
			if (!int.TryParse(ComplaintIDTextBox.Text, out int complaintID))
			{
				MessageBox.Show("Please enter a valid Complaint ID.",
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			// Require at least a status or a manager response
			if (string.IsNullOrWhiteSpace(status) &&
				string.IsNullOrWhiteSpace(managerResponse))
			{
				MessageBox.Show("Please provide a status or manager response.",
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			this.complaintsTableAdapter1.UpdateComplaint(
				status,
				managerResponse,
				updatedAt.ToString(),
				complaintID
			);

			MessageBox.Show("Updated successfully.",
				"Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}


		public void TotalComplaintsCount()
        {
			totalComplaints.Text = ComplaintListSearchDataGrid.Rows.Count.ToString();
		}

		private void RefreshTableBtn_Click(object sender, EventArgs e)
		{
			this.complaintsTableAdapter1.Fill(this.groupWst23DataSet1.Complaints);
			TotalComplaintsCount();
		}

		private void TotalComplaintHtmlLabel_Click(object sender, EventArgs e)
		{

		}

		private void guna2HtmlLabel7_Click(object sender, EventArgs e)
		{

		}

		private void guna2GroupBox2_Click(object sender, EventArgs e)
		{

		}

		private void guna2Panel2_Paint(object sender, PaintEventArgs e)
		{

		}
	}
}
