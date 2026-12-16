using Gym_Management_System.GroupWst23DataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gym_Management_System
{
	public partial class ComplaintReport : Form
	{
		private string complaintStatus = "All";
		private const int extraRow = 1;
		private int NumberOfComplaints = 0;
		public ComplaintReport()
		{
			InitializeComponent();
		}

		private void ComplaintReport_Load(object sender, EventArgs e)
		{
			// TODO: This line of code loads data into the 'groupWst23DataSet.Complaints' table. You can move, or remove it, as needed.
			this.complaintsTableAdapter.Fill(this.groupWst23DataSet.Complaints);
			ComplaintsStatusComboBox.Text = "All";
			NumberOfComplaints = ComplaintsDataGridView.RowCount - extraRow;
			TotalComplaints();

		}

		private void ReportFromDateTimePicker_ValueChanged(object sender, EventArgs e)
		{
			//WHERE Submitted_At >= @StartDate;

			string submittedAt = ReportFromDateTimePicker.Value.ToShortDateString();
			complaintsTableAdapter.FilterByComplaintDate(groupWst23DataSet.Complaints, submittedAt);
			TotalComplaints();
		}

		private void ReportToDateTimePicker_ValueChanged(object sender, EventArgs e)
		{
			string updatedAt = ReportFromDateTimePicker.Value.ToShortDateString();
			complaintsTableAdapter.FilterByComplaintDate(groupWst23DataSet.Complaints, updatedAt);
			TotalComplaints();
		}

		private void ReportMemberGenderComboBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (ComplaintsStatusComboBox.Text == "All")
			{
				this.complaintsTableAdapter.Fill(this.groupWst23DataSet.Complaints);
			}
			else
			{
				complaintsTableAdapter.FilterByComplaintStatus(groupWst23DataSet.Complaints, ComplaintsStatusComboBox.SelectedItem.ToString());
			}
			complaintStatus = ComplaintsStatusComboBox.SelectedItem.ToString();
			TotalComplaints();

		}


		private int TotalNumberOfComplaints()
		{
			int additionalRow = 1;
			int totalComplaints = ComplaintsDataGridView.RowCount - additionalRow;
			NumberOfTotalComplaintsLabel.Text = totalComplaints.ToString();
			return NumberOfTotalComplaintsLabel.Text != null ? Convert.ToInt32(NumberOfTotalComplaintsLabel.Text) : 0;
		}

		private int SubmittedComplaints()
		{
			//ComplaintsDataGridView
			int count = 0;

			for (int i = 0; i < ComplaintsDataGridView.RowCount - 1; i++)
			{
				if (ComplaintsDataGridView.Rows[i].Cells[9].Value.ToString() != null)
				{
					count++;
				}
			}

			SubmittedComplaintsLabel.Text = count.ToString();
			return SubmittedComplaintsLabel.Text != null ? Convert.ToInt32(SubmittedComplaintsLabel.Text) : 0;
		}

		private int ResolvedComplaints()
		{
			int count = 0;
			for (int i = 0; i < ComplaintsDataGridView.RowCount - 1; i++)
			{
				if (ComplaintsDataGridView.Rows[i].Cells[8].Value.ToString() == "Resolved")
				{
					count++;
				}
			}
			ResolvedComplaintsLabel.Text = count.ToString();
			return ResolvedComplaintsLabel.Text != null ? Convert.ToInt32(ResolvedComplaintsLabel.Text) : 0;
		}

		private void TotalComplaints()
		{
			TotalNumberOfComplaints();
			SubmittedComplaints();
			ResolvedComplaints();
		}

		public DataTable reportTable;
		private void PrintReportButton_Click(object sender, EventArgs e)
		{
			DataTable dt = new DataTable();

			foreach (DataGridViewColumn col in ComplaintsDataGridView.Columns)
				dt.Columns.Add(col.HeaderText);

			foreach (DataGridViewRow row in ComplaintsDataGridView.Rows)
			{
				if (!row.IsNewRow)
				{
					DataRow dr = dt.NewRow();

					for (int i = 0; i < ComplaintsDataGridView.Columns.Count; i++)
					{
						dr[i] = row.Cells[i].Value;
					}

					dt.Rows.Add(dr);
				}
			}
			ComplaintCrystalReportViewer frm = new ComplaintCrystalReportViewer();
			frm.reportTable = dt;
			frm.SubmittedAt = ReportFromDateTimePicker.Value.ToShortDateString();
			frm.UpdatedAt = ReportToDateTimePicker.Value.ToShortDateString();
			frm.ComplaintStatus = complaintStatus;
			frm.RecordCount = (ComplaintsDataGridView.RowCount - 1) + " of " + NumberOfComplaints;
			frm.TotalNumberOfComplaints = TotalNumberOfComplaints().ToString();
			frm.SubmittedComplaints = SubmittedComplaints().ToString();
			frm.ResolvedComplaints = ResolvedComplaints().ToString();
			frm.PrintedDate = DateTime.Now.ToString("yyyy-MM-dd");
			frm.PrintedTime = DateTime.Now.ToString("HH:mm:ss");
			frm.PrintedBy = UserSession.FirstName;
			ComplaintReportViewerConnector.CurrentViewer = frm;
			frm.Show();
		}

		private void TrainerSaveReportButton_Click(object sender, EventArgs e)
		{
			ComplaintReportViewerConnector.saveForm();

		}
	}
}
