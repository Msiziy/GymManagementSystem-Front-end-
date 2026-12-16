using Gym_Management_System.GroupWst23DataSetTableAdapters;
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
	public partial class GymSessionScheduleReport : Form
	{
		public GymSessionScheduleReport()
		{
			InitializeComponent();
		}

		private void GymSessionScheduleReport_Load(object sender, EventArgs e)
		{
            // TODO: This line of code loads data into the 'groupWst23DataSet.GymSessionScheduleDataRpt' table. You can move, or remove it, as needed.
            this.gymSessionScheduleDataRptTableAdapter.FillGymSessionSchedule(this.groupWst23DataSet.GymSessionScheduleDataRpt);
			sessionScheduleStatusComboBox.Text = "All";


		}
		public DataTable reportTable;
		private void PrintReportButton_Click(object sender, EventArgs e)
		{
			DataTable dt = new DataTable();

			foreach (DataGridViewColumn col in GymSessionScheduleDataGridView.Columns)
				dt.Columns.Add(col.HeaderText);

			foreach (DataGridViewRow row in GymSessionScheduleDataGridView.Rows)
			{
				if (!row.IsNewRow)
				{
					DataRow dr = dt.NewRow();

					for (int i = 0; i < GymSessionScheduleDataGridView.Columns.Count; i++)
					{
						dr[i] = row.Cells[i].Value;
					}

					dt.Rows.Add(dr);
				}
			}

			GymSessionScheduleReportViewer frm = new GymSessionScheduleReportViewer();
			frm.reportTable = dt;
			frm.PrintedDate = DateTime.Now.ToString("yyyy-MM-dd");
			frm.PrintedTime = DateTime.Now.ToString("HH:mm:ss");
			frm.PrintedBy = UserSession.FirstName;
			GymSessionScheduleViewerConnector.CurrentViewer = frm;
			frm.Show();
		}

		private void TrainerSaveReportButton_Click(object sender, EventArgs e)
		{
			GymSessionScheduleViewerConnector.saveForm();
		}

		private void GymSessionPanel1_Paint(object sender, PaintEventArgs e)
		{

		}

		private void ReportFromDateTimePicker_ValueChanged(object sender, EventArgs e)
		{
			string startDate = sessionScheduleFromDateTimePicker.Value.ToShortDateString();
			string endDate = sessionScheduleToDateTimePicker.Value.ToShortDateString();

			gymSessionScheduleDataRptTableAdapter.FilterByGymSessionSchedule(groupWst23DataSet.GymSessionScheduleDataRpt, startDate, endDate);
		}

		private void ReportToDateTimePicker_ValueChanged(object sender, EventArgs e)
		{
		}

		private void ReportMemberStatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (sessionScheduleStatusComboBox.Text == "All")
			{
				gymSessionScheduleDataRptTableAdapter.FillByAllStatus(groupWst23DataSet.GymSessionScheduleDataRpt);
			}
			else
			{
				gymSessionScheduleDataRptTableAdapter.FilterByGymSessionScheduleStatus(groupWst23DataSet.GymSessionScheduleDataRpt, sessionScheduleStatusComboBox.SelectedItem.ToString());
			}
		}
	}
}
