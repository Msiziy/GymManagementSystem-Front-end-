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
	public partial class TrainingScheduleReportForm : Form
	{
		public TrainingScheduleReportForm()
		{
			InitializeComponent();
		}

		private void TrainingScheduleReportForm_Load(object sender, EventArgs e)
		{
            // TODO: This line of code loads data into the 'groupWst23DataSet.TrainingScheduleDataRpt' table. You can move, or remove it, as needed.
            this.trainingScheduleDataRptTableAdapter.FillTrainingScheduleData(this.groupWst23DataSet.TrainingScheduleDataRpt);
			trainingScheduleStatusComboBox.Text = "All";


		}

		public DataTable reportTable;

		private void PrintReportButton_Click(object sender, EventArgs e)
		{
			DataTable dt = new DataTable();

			foreach (DataGridViewColumn col in TrainingScheduleDataGridView.Columns)
				dt.Columns.Add(col.HeaderText);

			foreach (DataGridViewRow row in TrainingScheduleDataGridView.Rows)
			{
				if (!row.IsNewRow)
				{
					DataRow dr = dt.NewRow();

					for (int i = 0; i < TrainingScheduleDataGridView.Columns.Count; i++)
					{
						dr[i] = row.Cells[i].Value;
					}

					dt.Rows.Add(dr);
				}
			}

			TrainingScheduleReportViewer frm = new TrainingScheduleReportViewer();
			frm.reportTable = dt;
			frm.PrintedDate = DateTime.Now.ToString("yyyy-MM-dd");
			frm.PrintedTime = DateTime.Now.ToString("HH:mm:ss");
			frm.PrintedBy = UserSession.FirstName;
			TrainingScheduleViewerConnector.CurrentViewer = frm;
			frm.Show();
		}

		private void TrainerSaveReportButton_Click(object sender, EventArgs e)
		{
			TrainingScheduleViewerConnector.saveForm();
		}

		private void guna2Panel1_Paint(object sender, PaintEventArgs e)
		{

		}

		private void guna2GroupBox3_Click(object sender, EventArgs e)
		{

		}

		private void ReportFromDateTimePicker_ValueChanged(object sender, EventArgs e)
		{
			string startDate = TrainingScheduleFromDateTimePicker.Value.ToShortDateString();
			string endDate = TrainingScheduleToDateTimePicker.Value.ToShortDateString();

			//this.FilterByTrainingScheduleDate(groupWst23DataSet.TrainingScheduleDataRpt, startDate, endDate);
			this.trainingScheduleDataRptTableAdapter.FilterByTrainingScheduleDate(this.groupWst23DataSet.TrainingScheduleDataRpt, startDate, endDate);
		}

		private void ReportMemberStatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (trainingScheduleStatusComboBox.Text == "All")
			{
				trainingScheduleDataRptTableAdapter.FillByAllStatus(groupWst23DataSet.TrainingScheduleDataRpt);
			}
			else
			{
				trainingScheduleDataRptTableAdapter.FilterByTrainingScheduleStatus(groupWst23DataSet.TrainingScheduleDataRpt, trainingScheduleStatusComboBox.SelectedItem.ToString());
			}
		}
	}
}
