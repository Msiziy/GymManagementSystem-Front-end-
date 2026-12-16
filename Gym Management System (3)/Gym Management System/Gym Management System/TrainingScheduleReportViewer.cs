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
	public partial class TrainingScheduleReportViewer : Form
	{
		public TrainingScheduleCrystalReport rpt;
		public DataTable reportTable;

		public string PrintedDate { get; set; }
		public string PrintedTime { get; set; }
		public string PrintedBy { get; set; }

		public TrainingScheduleReportViewer()
		{
			InitializeComponent();
		}

		private void TrainingScheduleReportViewer_Load(object sender, EventArgs e)
		{

			try
			{
				if (reportTable != null)
				{

					rpt = new TrainingScheduleCrystalReport();
					rpt.SetDataSource(reportTable);
					rpt.SetParameterValue("PrintedDate", PrintedDate);
					rpt.SetParameterValue("PrintedTime", PrintedTime);
					rpt.SetParameterValue("PrintedBy", PrintedBy);
					crystalReportViewer1.ReportSource = rpt;
				}
				else
				{
					MessageBox.Show("Can not access Customer details");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Encountered some issues with Crystal repport");
			}
		}

	}
}
