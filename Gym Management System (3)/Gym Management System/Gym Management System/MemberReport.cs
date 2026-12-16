
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Gym_Management_System
{
	public partial class MemberReport : Form
	{
		private string memberStatus = "All";
		private string memberType = "All";
		private string memberGender = "All";

		private int NumberOfMembers = 0;
		private const int extraRow = 1;

		private bool isLoading = true;

		public MemberReport()
		{
			InitializeComponent();
		}

		private void MemberReport_Load(object sender, EventArgs e)
		{
			isLoading = true;

			// Set default filter selections
			ReportMemberStatusComboBox.Text = "All";
			ReportMemberTypeComboBox.Text = "All";
			ReportMemberGenderComboBox.Text = "All";

			// Load all members initially
			memberTableAdapter.Fill(groupWst23DataSet.Member);

			NumberOfMembers = MemberReportDataGridView.Rows
				.Cast<DataGridViewRow>()
				.Count(row => !row.IsNewRow);

			isLoading = false;

			// Apply default filters
			ApplyMemberFilters();
		}

		// Apply all three member filters together
		private void ApplyMemberFilters()
		{
			if (isLoading)
				return;

			// Get current selections from all ComboBoxes
			memberStatus = string.IsNullOrWhiteSpace(ReportMemberStatusComboBox.Text)
				? "All"
				: ReportMemberStatusComboBox.Text;

			memberType = string.IsNullOrWhiteSpace(ReportMemberTypeComboBox.Text)
				? "All"
				: ReportMemberTypeComboBox.Text;

			memberGender = string.IsNullOrWhiteSpace(ReportMemberGenderComboBox.Text)
				? "All"
				: ReportMemberGenderComboBox.Text;

			// Apply all filters together
			memberTableAdapter.memberFilters(
				groupWst23DataSet.Member,
				memberStatus,
				memberType,
				memberGender
			);

			// Update report totals
			MemberReportTotals();
		}

		// Filter Member Report Data by Member Status
		private void ReportMemberStatusComboBox_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			ApplyMemberFilters();
		}

		// Filter Member Report Data by Member Type
		private void ReportMemberTypeComboBox_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			ApplyMemberFilters();
		}

		// Filter Member Report Data by Member Gender
		private void ReportMemberGenderComboBox_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			ApplyMemberFilters();
		}

		// Total Members in the DataGridView
		private int NumberOfTotalMembers()
		{
			int totalUsers = MemberReportDataGridView.Rows
				.Cast<DataGridViewRow>()
				.Count(row => !row.IsNewRow);

			NumberOfTotalMembersLabel.Text = totalUsers.ToString();

			return totalUsers;
		}

		// Total Active Members in the DataGridView
		private int ReportTotalActiveUsers()
		{
			int activeCount = 0;

			foreach (DataGridViewRow row in MemberReportDataGridView.Rows)
			{
				if (row.IsNewRow)
					continue;

				if (row.Cells[14].Value != null &&
					row.Cells[14].Value.ToString() == "Active")
				{
					activeCount++;
				}
			}

			ReportTotalActiveUsersLabel.Text = activeCount.ToString();

			return activeCount;
		}

		// Total Paid Members in the DataGridView
		private int ReportTotalPaidMembers()
		{
			int count = 0;

			foreach (DataGridViewRow row in MemberReportDataGridView.Rows)
			{
				if (row.IsNewRow)
					continue;

				if (row.Cells[14].Value != null &&
					row.Cells[14].Value.ToString() == "Active")
				{
					count++;
				}
			}

			ReportTotalPaidMembersLabel.Text = count.ToString();

			return count;
		}

		// Update form details when filtering
		private void MemberReportTotals()
		{
			NumberOfTotalMembers();
			ReportTotalActiveUsers();
			ReportTotalPaidMembers();
		}

		public DataTable reportTable;

		// Print the report using Crystal Report Viewer
		private void PrintReportButton_Click(object sender, EventArgs e)
		{
			DataTable dt = new DataTable();

			foreach (DataGridViewColumn col in MemberReportDataGridView.Columns)
			{
				dt.Columns.Add(col.HeaderText);
			}

			foreach (DataGridViewRow row in MemberReportDataGridView.Rows)
			{
				if (!row.IsNewRow)
				{
					DataRow dr = dt.NewRow();

					for (int i = 0; i < MemberReportDataGridView.Columns.Count; i++)
					{
						dr[i] = row.Cells[i].Value ?? DBNull.Value;
					}

					dt.Rows.Add(dr);
				}
			}

			MemberCrystalReportViewer frm = new MemberCrystalReportViewer();

			frm.reportTable = dt;

			// Pass the current filter selections
			frm.MemberStatus = memberStatus;
			frm.MemberType = memberType;
			frm.MemberGender = memberGender;

			frm.RecordCount =
				NumberOfTotalMembers() + " of " + NumberOfMembers;

			frm.NumberOfTotalMembers =
				NumberOfTotalMembers().ToString();

			frm.ReportTotalActiveUsers =
				ReportTotalActiveUsers().ToString();

			frm.ReportTotalPaidMembers =
				ReportTotalPaidMembers().ToString();

			frm.PrintedDate = DateTime.Now.ToString("yyyy-MM-dd");
			frm.PrintedTime = DateTime.Now.ToString("HH:mm:ss");
			frm.PrintedBy = UserSession.FirstName;

			MemberReportViewerConnector.CurrentViewer = frm;

			frm.Show();
		}

		// Navigate back to Manager Form
		private void ReportHomeButton_Click(object sender, EventArgs e)
		{
			ManagerForm managerForm = new ManagerForm();

			managerForm.Show();

			this.Hide();
		}

		// Save the report using Crystal Report Viewer
		private void TrainerSaveReportButton_Click(object sender, EventArgs e)
		{
			MemberReportViewerConnector.saveForm();
		}

		private void label3_Click(object sender, EventArgs e)
		{

		}

		private void guna2Panel1_Paint(object sender, PaintEventArgs e)
		{

		}

		private void label2_Click(object sender, EventArgs e)
		{

		}

		private void NumberOfTotalMembersLabel_Click(object sender, EventArgs e)
		{

		}

		private void TotalMembersLabel_Click(object sender, EventArgs e)
		{

		}

		private void guna2GroupBox1_Click(object sender, EventArgs e)
		{

		}

		private void ReportTotalPaidMembersLabel_Click(object sender, EventArgs e)
		{

		}

		private void TotalPaidMembersLabel_Click(object sender, EventArgs e)
		{

		}
	}
}
