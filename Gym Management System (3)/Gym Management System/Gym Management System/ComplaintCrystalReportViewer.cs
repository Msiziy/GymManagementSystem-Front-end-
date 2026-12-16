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
using System.Xml.Linq;

namespace Gym_Management_System
{
	public partial class ComplaintCrystalReportViewer : Form
	{
		public ComplaintCrystalReport rpt;
		public DataTable reportTable;
		public string SubmittedAt { get; set; }
		public string UpdatedAt { get; set; }
		public string ComplaintStatus { get; set; }
		public string RecordCount { get; set; }
		public string TotalNumberOfComplaints { get; set; }
		public string SubmittedComplaints { get; set; }
		public string ResolvedComplaints { get; set; }
		public string PrintedDate { get; set; }
		public string PrintedTime { get; set; }
		public string PrintedBy { get; set; }
		public ComplaintCrystalReportViewer()
		{
			InitializeComponent();
		}

		private void ComplaintCrystalReportViewer_Load(object sender, EventArgs e)
		{
			try
			{
				if (reportTable != null)
				{
					rpt = new ComplaintCrystalReport();
					rpt.SetDataSource(reportTable);
					rpt.SetParameterValue("SubmittedAt", SubmittedAt);
					rpt.SetParameterValue("UpdatedAt", UpdatedAt);
					rpt.SetParameterValue("ComplaintStatus", ComplaintStatus);
					rpt.SetParameterValue("RecordCount", RecordCount);
					rpt.SetParameterValue("TotalNumberOfComplaints", TotalNumberOfComplaints);
					rpt.SetParameterValue("SubmittedComplaints", SubmittedComplaints);
					rpt.SetParameterValue("ResolvedComplaints", ResolvedComplaints);
					rpt.SetParameterValue("PrintedDate", PrintedDate);
					rpt.SetParameterValue("PrintedTime", PrintedTime);
					rpt.SetParameterValue("PrintedBy", PrintedBy);
					//rpt.SetParameterValue("TotalMembers", TotalMembers);
					crystalReportViewer1.ReportSource = rpt;
				}
				else
				{
					MessageBox.Show("Cannot access complaint details");
				}
			}
			catch (Exception ex)
			{
				//MessageBox.Show("Encountered some issues with Crystal report");
				MessageBox.Show(ex.ToString(), "Crystal Report Error");

			}
		}

	}
}
