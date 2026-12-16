
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Gym_Management_System
{
	public partial class TrainerReport : Form
	{
		private string TrainerStatus = "All";
		private string TrainerGender = "All";

		private int NumberOfTotalRows = 0;

		private bool isLoading = true;

		public TrainerReport()
		{
			InitializeComponent();
		}

		// Load Trainer Report
		private void TrainerReport_Load(object sender, EventArgs e)
		{
			isLoading = true;

			// Set default filter selections
			TrainerReportStatusComboBox.Text = "All";
			TrainerReportTypeComboBox.Text = "All";

			isLoading = false;

			// Load all trainers using the combined filter
			ApplyTrainerFilters();

			// Store the original number of trainers
			NumberOfTotalRows = TrainerReportDataGridView.Rows
				.Cast<DataGridViewRow>()
				.Count(row => !row.IsNewRow);
		}

		// Apply both Trainer Status and Gender filters
		private void ApplyTrainerFilters()
		{
			if (isLoading)
				return;

			// Get current filter selections
			TrainerStatus = string.IsNullOrWhiteSpace(
				TrainerReportStatusComboBox.Text)
				? "All"
				: TrainerReportStatusComboBox.Text.Trim();

			TrainerGender = string.IsNullOrWhiteSpace(
				TrainerReportTypeComboBox.Text)
				? "All"
				: TrainerReportTypeComboBox.Text.Trim();

			// Apply both filters together
			staffTableAdapter.TrainerReportCombinedFilter(
				groupWst23DataSet1.Staff,
				TrainerStatus,
				TrainerGender
			);

			// Update report totals
			MemberReportTotals();
		}

		// Filter Trainer Report by Status
		private void TrainerReportStatusComboBox_SelectedIndexChanged_1(
			object sender, EventArgs e)
		{
			ApplyTrainerFilters();
		}

		// Filter Trainer Report by Gender
		private void TrainerReportTypeComboBox_SelectedIndexChanged_1(
			object sender, EventArgs e)
		{
			ApplyTrainerFilters();
		}

		// Calculate Total Number of Trainers
		private int TotalNumberOfTrainer()
		{
			int totalUsers = TrainerReportDataGridView.Rows
				.Cast<DataGridViewRow>()
				.Count(row => !row.IsNewRow);

			NumberOfTotalTrainerLabel.Text = totalUsers.ToString();

			return totalUsers;
		}

		// Calculate Total Number of Active Trainers
		private int TotalNumberOfActiveTrainer()
		{
			int activeCount = 0;

			foreach (DataGridViewRow row in TrainerReportDataGridView.Rows)
			{
				if (row.IsNewRow)
					continue;

				if (row.Cells[9].Value != null &&
					row.Cells[9].Value.ToString() == "Active")
				{
					activeCount++;
				}
			}

			TotalNumberOfActiveTrainerLabel.Text = activeCount.ToString();

			return activeCount;
		}

		// Calculate Total Number of Inactive Trainers
		private int TotalNumberOfInactiveTrainer()
		{
			int inactiveCount = 0;

			foreach (DataGridViewRow row in TrainerReportDataGridView.Rows)
			{
				if (row.IsNewRow)
					continue;

				if (row.Cells[9].Value != null &&
					row.Cells[9].Value.ToString() == "Inactive")
				{
					inactiveCount++;
				}
			}

			TotalNumberOfInactiveTrainers.Text = inactiveCount.ToString();

			return inactiveCount;
		}

		// Update all report totals
		private void MemberReportTotals()
		{
			TotalNumberOfTrainer();
			TotalNumberOfActiveTrainer();
			TotalNumberOfInactiveTrainer();
		}

		public DataTable reportTable;

		// Print Trainer Report
		private void PrintReportButton_Click(object sender, EventArgs e)
		{
			DataTable dt = new DataTable();

			// Create DataTable columns
			foreach (DataGridViewColumn col in TrainerReportDataGridView.Columns)
			{
				dt.Columns.Add(col.HeaderText);
			}

			// Copy DataGridView records into DataTable
			foreach (DataGridViewRow row in TrainerReportDataGridView.Rows)
			{
				if (!row.IsNewRow)
				{
					DataRow dr = dt.NewRow();

					for (int i = 0; i < TrainerReportDataGridView.Columns.Count; i++)
					{
						dr[i] = row.Cells[i].Value ?? DBNull.Value;
					}

					dt.Rows.Add(dr);
				}
			}

			// Open Crystal Report Viewer
			TrainerCrystalReportViewer frm = new TrainerCrystalReportViewer();

			frm.reportTable = dt;

			// Pass current filter selections
			frm.TrainerStatus = TrainerStatus;
			frm.TrainerGender = TrainerGender;

			// Pass report totals
			frm.NumberOfTotalTrainers = TotalNumberOfTrainer().ToString();

			frm.NumberOfActiveTrainers =
				TotalNumberOfActiveTrainer().ToString();

			frm.NumberOfInactiveTrainers =
				TotalNumberOfInactiveTrainer().ToString();

			// Pass record count
			frm.RecordCount =
				TotalNumberOfTrainer() + " of " + NumberOfTotalRows;

			// Pass printing information
			frm.PrintedDate = DateTime.Now.ToString("yyyy-MM-dd");
			frm.PrintedTime = DateTime.Now.ToString("HH:mm:ss");
			frm.PrintedBy = UserSession.FirstName;

			TrainerReportViewerConnector.CurrentViewer = frm;

			frm.Show();
		}

		// Navigate back to Manager Form
		private void ReportHomeButton_Click(object sender, EventArgs e)
		{
			ManagerForm managerForm = new ManagerForm();

			managerForm.Show();

			this.Hide();
		}

		// Save Trainer Report
		private void SaveReportButton1_Click(object sender, EventArgs e)
		{
			TrainerReportViewerConnector.saveForm();
		}

		private void guna2GroupBox2_Click(object sender, EventArgs e)
		{

		}
	}
}
