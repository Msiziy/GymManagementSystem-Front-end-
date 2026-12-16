namespace Gym_Management_System
{
	partial class GymSessionScheduleReport
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			this.GymSessionPanel1 = new Guna.UI2.WinForms.Guna2Panel();
			this.guna2GroupBox3 = new Guna.UI2.WinForms.Guna2GroupBox();
			this.sessionScheduleStatusComboBox = new Guna.UI2.WinForms.Guna2ComboBox();
			this.label3 = new System.Windows.Forms.Label();
			this.sessionScheduleToDateTimePicker = new Guna.UI2.WinForms.Guna2DateTimePicker();
			this.sessionScheduleFromDateTimePicker = new Guna.UI2.WinForms.Guna2DateTimePicker();
			this.label6 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.PrintReportButton = new Guna.UI2.WinForms.Guna2Button();
			this.TrainerSaveReportButton = new Guna.UI2.WinForms.Guna2Button();
			this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
			this.GymSessionScheduleDataGridView = new Guna.UI2.WinForms.Guna2DataGridView();
			this.sessionTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.sessionDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.startTimeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.endTimeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.staffFNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.staffLNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.sessionCapacityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.sessionStatusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.gymSessionScheduleDataRptBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.groupWst23DataSet = new Gym_Management_System.GroupWst23DataSet();
			this.gymSessionScheduleDataRptTableAdapter = new Gym_Management_System.GroupWst23DataSetTableAdapters.GymSessionScheduleDataRptTableAdapter();
			this.GymSessionPanel1.SuspendLayout();
			this.guna2GroupBox3.SuspendLayout();
			this.guna2GroupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.GymSessionScheduleDataGridView)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.gymSessionScheduleDataRptBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.groupWst23DataSet)).BeginInit();
			this.SuspendLayout();
			// 
			// GymSessionPanel1
			// 
			this.GymSessionPanel1.BackColor = System.Drawing.SystemColors.ScrollBar;
			this.GymSessionPanel1.Controls.Add(this.guna2GroupBox3);
			this.GymSessionPanel1.Controls.Add(this.PrintReportButton);
			this.GymSessionPanel1.Controls.Add(this.TrainerSaveReportButton);
			this.GymSessionPanel1.Controls.Add(this.guna2GroupBox1);
			this.GymSessionPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.GymSessionPanel1.Location = new System.Drawing.Point(0, 0);
			this.GymSessionPanel1.Name = "GymSessionPanel1";
			this.GymSessionPanel1.Size = new System.Drawing.Size(1584, 927);
			this.GymSessionPanel1.TabIndex = 0;
			this.GymSessionPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.GymSessionPanel1_Paint);
			// 
			// guna2GroupBox3
			// 
			this.guna2GroupBox3.Controls.Add(this.sessionScheduleStatusComboBox);
			this.guna2GroupBox3.Controls.Add(this.label3);
			this.guna2GroupBox3.Controls.Add(this.sessionScheduleToDateTimePicker);
			this.guna2GroupBox3.Controls.Add(this.sessionScheduleFromDateTimePicker);
			this.guna2GroupBox3.Controls.Add(this.label6);
			this.guna2GroupBox3.Controls.Add(this.label5);
			this.guna2GroupBox3.CustomBorderColor = System.Drawing.Color.Gray;
			this.guna2GroupBox3.FillColor = System.Drawing.Color.Silver;
			this.guna2GroupBox3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.guna2GroupBox3.ForeColor = System.Drawing.Color.Black;
			this.guna2GroupBox3.Location = new System.Drawing.Point(212, 36);
			this.guna2GroupBox3.Name = "guna2GroupBox3";
			this.guna2GroupBox3.Size = new System.Drawing.Size(1347, 215);
			this.guna2GroupBox3.TabIndex = 49;
			this.guna2GroupBox3.Text = "Gym Session Schedule Report - filter";
			// 
			// sessionScheduleStatusComboBox
			// 
			this.sessionScheduleStatusComboBox.AutoRoundedCorners = true;
			this.sessionScheduleStatusComboBox.BackColor = System.Drawing.Color.Transparent;
			this.sessionScheduleStatusComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.sessionScheduleStatusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.sessionScheduleStatusComboBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.sessionScheduleStatusComboBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.sessionScheduleStatusComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.sessionScheduleStatusComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
			this.sessionScheduleStatusComboBox.ItemHeight = 30;
			this.sessionScheduleStatusComboBox.Items.AddRange(new object[] {
            "All",
            "Completed",
            "Pending"});
			this.sessionScheduleStatusComboBox.Location = new System.Drawing.Point(1114, 94);
			this.sessionScheduleStatusComboBox.Name = "sessionScheduleStatusComboBox";
			this.sessionScheduleStatusComboBox.Size = new System.Drawing.Size(171, 36);
			this.sessionScheduleStatusComboBox.TabIndex = 30;
			this.sessionScheduleStatusComboBox.SelectedIndexChanged += new System.EventHandler(this.ReportMemberStatusComboBox_SelectedIndexChanged);
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(1126, 67);
			this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(65, 24);
			this.label3.TabIndex = 29;
			this.label3.Text = "Status:";
			// 
			// sessionScheduleToDateTimePicker
			// 
			this.sessionScheduleToDateTimePicker.AutoRoundedCorners = true;
			this.sessionScheduleToDateTimePicker.BackColor = System.Drawing.Color.Transparent;
			this.sessionScheduleToDateTimePicker.Checked = true;
			this.sessionScheduleToDateTimePicker.FillColor = System.Drawing.Color.White;
			this.sessionScheduleToDateTimePicker.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.sessionScheduleToDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Long;
			this.sessionScheduleToDateTimePicker.Location = new System.Drawing.Point(561, 85);
			this.sessionScheduleToDateTimePicker.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
			this.sessionScheduleToDateTimePicker.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
			this.sessionScheduleToDateTimePicker.Name = "sessionScheduleToDateTimePicker";
			this.sessionScheduleToDateTimePicker.Size = new System.Drawing.Size(264, 49);
			this.sessionScheduleToDateTimePicker.TabIndex = 18;
			this.sessionScheduleToDateTimePicker.Value = new System.DateTime(2026, 6, 10, 1, 42, 3, 273);
			this.sessionScheduleToDateTimePicker.ValueChanged += new System.EventHandler(this.ReportToDateTimePicker_ValueChanged);
			// 
			// sessionScheduleFromDateTimePicker
			// 
			this.sessionScheduleFromDateTimePicker.AutoRoundedCorners = true;
			this.sessionScheduleFromDateTimePicker.BackColor = System.Drawing.Color.Transparent;
			this.sessionScheduleFromDateTimePicker.Checked = true;
			this.sessionScheduleFromDateTimePicker.FillColor = System.Drawing.Color.White;
			this.sessionScheduleFromDateTimePicker.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.sessionScheduleFromDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Long;
			this.sessionScheduleFromDateTimePicker.Location = new System.Drawing.Point(25, 85);
			this.sessionScheduleFromDateTimePicker.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
			this.sessionScheduleFromDateTimePicker.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
			this.sessionScheduleFromDateTimePicker.Name = "sessionScheduleFromDateTimePicker";
			this.sessionScheduleFromDateTimePicker.Size = new System.Drawing.Size(264, 49);
			this.sessionScheduleFromDateTimePicker.TabIndex = 17;
			this.sessionScheduleFromDateTimePicker.Value = new System.DateTime(2026, 6, 10, 1, 42, 3, 273);
			this.sessionScheduleFromDateTimePicker.ValueChanged += new System.EventHandler(this.ReportFromDateTimePicker_ValueChanged);
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.BackColor = System.Drawing.Color.Transparent;
			this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.Location = new System.Drawing.Point(21, 58);
			this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(95, 24);
			this.label6.TabIndex = 12;
			this.label6.Text = "Date from:";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.Location = new System.Drawing.Point(567, 58);
			this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(73, 24);
			this.label5.TabIndex = 13;
			this.label5.Text = "Date to:";
			// 
			// PrintReportButton
			// 
			this.PrintReportButton.Animated = true;
			this.PrintReportButton.AutoRoundedCorners = true;
			this.PrintReportButton.BackColor = System.Drawing.Color.Transparent;
			this.PrintReportButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.PrintReportButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
			this.PrintReportButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
			this.PrintReportButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
			this.PrintReportButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
			this.PrintReportButton.FillColor = System.Drawing.Color.Gray;
			this.PrintReportButton.Font = new System.Drawing.Font("Segoe UI", 10.8F);
			this.PrintReportButton.ForeColor = System.Drawing.Color.White;
			this.PrintReportButton.Location = new System.Drawing.Point(387, 814);
			this.PrintReportButton.Name = "PrintReportButton";
			this.PrintReportButton.Size = new System.Drawing.Size(213, 67);
			this.PrintReportButton.TabIndex = 47;
			this.PrintReportButton.Text = "Generate Report";
			this.PrintReportButton.Click += new System.EventHandler(this.PrintReportButton_Click);
			// 
			// TrainerSaveReportButton
			// 
			this.TrainerSaveReportButton.AutoRoundedCorners = true;
			this.TrainerSaveReportButton.BackColor = System.Drawing.Color.Transparent;
			this.TrainerSaveReportButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.TrainerSaveReportButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
			this.TrainerSaveReportButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
			this.TrainerSaveReportButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
			this.TrainerSaveReportButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
			this.TrainerSaveReportButton.FillColor = System.Drawing.Color.Gray;
			this.TrainerSaveReportButton.Font = new System.Drawing.Font("Segoe UI", 10.8F);
			this.TrainerSaveReportButton.ForeColor = System.Drawing.Color.White;
			this.TrainerSaveReportButton.Location = new System.Drawing.Point(1132, 814);
			this.TrainerSaveReportButton.Name = "TrainerSaveReportButton";
			this.TrainerSaveReportButton.Size = new System.Drawing.Size(212, 67);
			this.TrainerSaveReportButton.TabIndex = 48;
			this.TrainerSaveReportButton.Text = "Export as PDF";
			this.TrainerSaveReportButton.Click += new System.EventHandler(this.TrainerSaveReportButton_Click);
			// 
			// guna2GroupBox1
			// 
			this.guna2GroupBox1.Controls.Add(this.GymSessionScheduleDataGridView);
			this.guna2GroupBox1.CustomBorderColor = System.Drawing.Color.Gray;
			this.guna2GroupBox1.FillColor = System.Drawing.Color.Silver;
			this.guna2GroupBox1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.guna2GroupBox1.ForeColor = System.Drawing.Color.Black;
			this.guna2GroupBox1.Location = new System.Drawing.Point(209, 275);
			this.guna2GroupBox1.Name = "guna2GroupBox1";
			this.guna2GroupBox1.Size = new System.Drawing.Size(1350, 494);
			this.guna2GroupBox1.TabIndex = 0;
			this.guna2GroupBox1.Text = "Gym Session Schedule Report";
			// 
			// GymSessionScheduleDataGridView
			// 
			dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
			this.GymSessionScheduleDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
			this.GymSessionScheduleDataGridView.AutoGenerateColumns = false;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.GymSessionScheduleDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.GymSessionScheduleDataGridView.ColumnHeadersHeight = 50;
			this.GymSessionScheduleDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
			this.GymSessionScheduleDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.sessionTypeDataGridViewTextBoxColumn,
            this.sessionDateDataGridViewTextBoxColumn,
            this.startTimeDataGridViewTextBoxColumn,
            this.endTimeDataGridViewTextBoxColumn,
            this.staffFNameDataGridViewTextBoxColumn,
            this.staffLNameDataGridViewTextBoxColumn,
            this.sessionCapacityDataGridViewTextBoxColumn,
            this.sessionStatusDataGridViewTextBoxColumn});
			this.GymSessionScheduleDataGridView.DataSource = this.gymSessionScheduleDataRptBindingSource;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.GymSessionScheduleDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
			this.GymSessionScheduleDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
			this.GymSessionScheduleDataGridView.Location = new System.Drawing.Point(3, 56);
			this.GymSessionScheduleDataGridView.Name = "GymSessionScheduleDataGridView";
			this.GymSessionScheduleDataGridView.RowHeadersVisible = false;
			this.GymSessionScheduleDataGridView.RowHeadersWidth = 51;
			this.GymSessionScheduleDataGridView.RowTemplate.Height = 24;
			this.GymSessionScheduleDataGridView.Size = new System.Drawing.Size(1344, 435);
			this.GymSessionScheduleDataGridView.TabIndex = 0;
			this.GymSessionScheduleDataGridView.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
			this.GymSessionScheduleDataGridView.ThemeStyle.AlternatingRowsStyle.Font = null;
			this.GymSessionScheduleDataGridView.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
			this.GymSessionScheduleDataGridView.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
			this.GymSessionScheduleDataGridView.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
			this.GymSessionScheduleDataGridView.ThemeStyle.BackColor = System.Drawing.Color.White;
			this.GymSessionScheduleDataGridView.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
			this.GymSessionScheduleDataGridView.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
			this.GymSessionScheduleDataGridView.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
			this.GymSessionScheduleDataGridView.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.GymSessionScheduleDataGridView.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
			this.GymSessionScheduleDataGridView.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
			this.GymSessionScheduleDataGridView.ThemeStyle.HeaderStyle.Height = 50;
			this.GymSessionScheduleDataGridView.ThemeStyle.ReadOnly = false;
			this.GymSessionScheduleDataGridView.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
			this.GymSessionScheduleDataGridView.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
			this.GymSessionScheduleDataGridView.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.GymSessionScheduleDataGridView.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
			this.GymSessionScheduleDataGridView.ThemeStyle.RowsStyle.Height = 24;
			this.GymSessionScheduleDataGridView.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
			this.GymSessionScheduleDataGridView.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
			// 
			// sessionTypeDataGridViewTextBoxColumn
			// 
			this.sessionTypeDataGridViewTextBoxColumn.DataPropertyName = "Session_Type";
			this.sessionTypeDataGridViewTextBoxColumn.HeaderText = "Session_Type";
			this.sessionTypeDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.sessionTypeDataGridViewTextBoxColumn.Name = "sessionTypeDataGridViewTextBoxColumn";
			// 
			// sessionDateDataGridViewTextBoxColumn
			// 
			this.sessionDateDataGridViewTextBoxColumn.DataPropertyName = "Session_Date";
			this.sessionDateDataGridViewTextBoxColumn.HeaderText = "Session_Date";
			this.sessionDateDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.sessionDateDataGridViewTextBoxColumn.Name = "sessionDateDataGridViewTextBoxColumn";
			// 
			// startTimeDataGridViewTextBoxColumn
			// 
			this.startTimeDataGridViewTextBoxColumn.DataPropertyName = "Start_Time";
			this.startTimeDataGridViewTextBoxColumn.HeaderText = "Start_Time";
			this.startTimeDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.startTimeDataGridViewTextBoxColumn.Name = "startTimeDataGridViewTextBoxColumn";
			// 
			// endTimeDataGridViewTextBoxColumn
			// 
			this.endTimeDataGridViewTextBoxColumn.DataPropertyName = "End_Time";
			this.endTimeDataGridViewTextBoxColumn.HeaderText = "End_Time";
			this.endTimeDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.endTimeDataGridViewTextBoxColumn.Name = "endTimeDataGridViewTextBoxColumn";
			// 
			// staffFNameDataGridViewTextBoxColumn
			// 
			this.staffFNameDataGridViewTextBoxColumn.DataPropertyName = "Staff_FName";
			this.staffFNameDataGridViewTextBoxColumn.HeaderText = "Staff_FName";
			this.staffFNameDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.staffFNameDataGridViewTextBoxColumn.Name = "staffFNameDataGridViewTextBoxColumn";
			// 
			// staffLNameDataGridViewTextBoxColumn
			// 
			this.staffLNameDataGridViewTextBoxColumn.DataPropertyName = "Staff_LName";
			this.staffLNameDataGridViewTextBoxColumn.HeaderText = "Staff_LName";
			this.staffLNameDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.staffLNameDataGridViewTextBoxColumn.Name = "staffLNameDataGridViewTextBoxColumn";
			// 
			// sessionCapacityDataGridViewTextBoxColumn
			// 
			this.sessionCapacityDataGridViewTextBoxColumn.DataPropertyName = "Session_Capacity";
			this.sessionCapacityDataGridViewTextBoxColumn.HeaderText = "Session_Capacity";
			this.sessionCapacityDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.sessionCapacityDataGridViewTextBoxColumn.Name = "sessionCapacityDataGridViewTextBoxColumn";
			// 
			// sessionStatusDataGridViewTextBoxColumn
			// 
			this.sessionStatusDataGridViewTextBoxColumn.DataPropertyName = "Session_Status";
			this.sessionStatusDataGridViewTextBoxColumn.HeaderText = "Session_Status";
			this.sessionStatusDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.sessionStatusDataGridViewTextBoxColumn.Name = "sessionStatusDataGridViewTextBoxColumn";
			// 
			// gymSessionScheduleDataRptBindingSource
			// 
			this.gymSessionScheduleDataRptBindingSource.DataMember = "GymSessionScheduleDataRpt";
			this.gymSessionScheduleDataRptBindingSource.DataSource = this.groupWst23DataSet;
			// 
			// groupWst23DataSet
			// 
			this.groupWst23DataSet.DataSetName = "GroupWst23DataSet";
			this.groupWst23DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
			// 
			// gymSessionScheduleDataRptTableAdapter
			// 
			this.gymSessionScheduleDataRptTableAdapter.ClearBeforeFill = true;
			// 
			// GymSessionScheduleReport
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1584, 927);
			this.Controls.Add(this.GymSessionPanel1);
			this.Name = "GymSessionScheduleReport";
			this.Text = "GymSessionScheduleReport";
			this.Load += new System.EventHandler(this.GymSessionScheduleReport_Load);
			this.GymSessionPanel1.ResumeLayout(false);
			this.guna2GroupBox3.ResumeLayout(false);
			this.guna2GroupBox3.PerformLayout();
			this.guna2GroupBox1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.GymSessionScheduleDataGridView)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.gymSessionScheduleDataRptBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.groupWst23DataSet)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private Guna.UI2.WinForms.Guna2Panel GymSessionPanel1;
		private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
		private Guna.UI2.WinForms.Guna2DataGridView GymSessionScheduleDataGridView;
		private GroupWst23DataSet groupWst23DataSet;
		private System.Windows.Forms.BindingSource gymSessionScheduleDataRptBindingSource;
		private GroupWst23DataSetTableAdapters.GymSessionScheduleDataRptTableAdapter gymSessionScheduleDataRptTableAdapter;
		private System.Windows.Forms.DataGridViewTextBoxColumn sessionTypeDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn sessionDateDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn startTimeDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn endTimeDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn staffFNameDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn staffLNameDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn sessionCapacityDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn sessionStatusDataGridViewTextBoxColumn;
		private Guna.UI2.WinForms.Guna2Button PrintReportButton;
		private Guna.UI2.WinForms.Guna2Button TrainerSaveReportButton;
		private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox3;
		private Guna.UI2.WinForms.Guna2DateTimePicker sessionScheduleToDateTimePicker;
		private Guna.UI2.WinForms.Guna2DateTimePicker sessionScheduleFromDateTimePicker;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label5;
		private Guna.UI2.WinForms.Guna2ComboBox sessionScheduleStatusComboBox;
		private System.Windows.Forms.Label label3;
	}
}