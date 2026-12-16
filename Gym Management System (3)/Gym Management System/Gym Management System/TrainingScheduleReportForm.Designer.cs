namespace Gym_Management_System
{
	partial class TrainingScheduleReportForm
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
			this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
			this.guna2GroupBox3 = new Guna.UI2.WinForms.Guna2GroupBox();
			this.trainingScheduleStatusComboBox = new Guna.UI2.WinForms.Guna2ComboBox();
			this.label3 = new System.Windows.Forms.Label();
			this.TrainingScheduleToDateTimePicker = new Guna.UI2.WinForms.Guna2DateTimePicker();
			this.TrainingScheduleFromDateTimePicker = new Guna.UI2.WinForms.Guna2DateTimePicker();
			this.label6 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.PrintReportButton = new Guna.UI2.WinForms.Guna2Button();
			this.TrainerSaveReportButton = new Guna.UI2.WinForms.Guna2Button();
			this.TrainingSchedulrGroupBox = new Guna.UI2.WinForms.Guna2GroupBox();
			this.TrainingScheduleDataGridView = new Guna.UI2.WinForms.Guna2DataGridView();
			this.staffFNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.staffLNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.sessionDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.startTimeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.endTimeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.availabilityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.trainingScheduleDataRptBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.groupWst23DataSet = new Gym_Management_System.GroupWst23DataSet();
			this.trainingScheduleDataRptTableAdapter = new Gym_Management_System.GroupWst23DataSetTableAdapters.TrainingScheduleDataRptTableAdapter();
			this.guna2Panel1.SuspendLayout();
			this.guna2GroupBox3.SuspendLayout();
			this.TrainingSchedulrGroupBox.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.TrainingScheduleDataGridView)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.trainingScheduleDataRptBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.groupWst23DataSet)).BeginInit();
			this.SuspendLayout();
			// 
			// guna2Panel1
			// 
			this.guna2Panel1.BackColor = System.Drawing.SystemColors.ScrollBar;
			this.guna2Panel1.Controls.Add(this.guna2GroupBox3);
			this.guna2Panel1.Controls.Add(this.PrintReportButton);
			this.guna2Panel1.Controls.Add(this.TrainerSaveReportButton);
			this.guna2Panel1.Controls.Add(this.TrainingSchedulrGroupBox);
			this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
			this.guna2Panel1.Name = "guna2Panel1";
			this.guna2Panel1.Size = new System.Drawing.Size(1585, 893);
			this.guna2Panel1.TabIndex = 0;
			this.guna2Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel1_Paint);
			// 
			// guna2GroupBox3
			// 
			this.guna2GroupBox3.Controls.Add(this.trainingScheduleStatusComboBox);
			this.guna2GroupBox3.Controls.Add(this.label3);
			this.guna2GroupBox3.Controls.Add(this.TrainingScheduleToDateTimePicker);
			this.guna2GroupBox3.Controls.Add(this.TrainingScheduleFromDateTimePicker);
			this.guna2GroupBox3.Controls.Add(this.label6);
			this.guna2GroupBox3.Controls.Add(this.label5);
			this.guna2GroupBox3.CustomBorderColor = System.Drawing.Color.Gray;
			this.guna2GroupBox3.FillColor = System.Drawing.Color.Silver;
			this.guna2GroupBox3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.guna2GroupBox3.ForeColor = System.Drawing.Color.Black;
			this.guna2GroupBox3.Location = new System.Drawing.Point(198, 24);
			this.guna2GroupBox3.Name = "guna2GroupBox3";
			this.guna2GroupBox3.Size = new System.Drawing.Size(1437, 223);
			this.guna2GroupBox3.TabIndex = 47;
			this.guna2GroupBox3.Text = "Training Schedule Report - filter";
			this.guna2GroupBox3.Click += new System.EventHandler(this.guna2GroupBox3_Click);
			// 
			// trainingScheduleStatusComboBox
			// 
			this.trainingScheduleStatusComboBox.AutoRoundedCorners = true;
			this.trainingScheduleStatusComboBox.BackColor = System.Drawing.Color.Transparent;
			this.trainingScheduleStatusComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.trainingScheduleStatusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.trainingScheduleStatusComboBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.trainingScheduleStatusComboBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.trainingScheduleStatusComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.trainingScheduleStatusComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
			this.trainingScheduleStatusComboBox.ItemHeight = 30;
			this.trainingScheduleStatusComboBox.Items.AddRange(new object[] {
            "All",
            "Available",
            "Not Available"});
			this.trainingScheduleStatusComboBox.Location = new System.Drawing.Point(1150, 85);
			this.trainingScheduleStatusComboBox.Name = "trainingScheduleStatusComboBox";
			this.trainingScheduleStatusComboBox.Size = new System.Drawing.Size(171, 36);
			this.trainingScheduleStatusComboBox.TabIndex = 30;
			this.trainingScheduleStatusComboBox.SelectedIndexChanged += new System.EventHandler(this.ReportMemberStatusComboBox_SelectedIndexChanged);
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(1162, 58);
			this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(101, 24);
			this.label3.TabIndex = 29;
			this.label3.Text = "Availability:";
			// 
			// TrainingScheduleToDateTimePicker
			// 
			this.TrainingScheduleToDateTimePicker.AutoRoundedCorners = true;
			this.TrainingScheduleToDateTimePicker.BackColor = System.Drawing.Color.Transparent;
			this.TrainingScheduleToDateTimePicker.Checked = true;
			this.TrainingScheduleToDateTimePicker.FillColor = System.Drawing.Color.White;
			this.TrainingScheduleToDateTimePicker.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.TrainingScheduleToDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Long;
			this.TrainingScheduleToDateTimePicker.Location = new System.Drawing.Point(594, 85);
			this.TrainingScheduleToDateTimePicker.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
			this.TrainingScheduleToDateTimePicker.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
			this.TrainingScheduleToDateTimePicker.Name = "TrainingScheduleToDateTimePicker";
			this.TrainingScheduleToDateTimePicker.Size = new System.Drawing.Size(264, 49);
			this.TrainingScheduleToDateTimePicker.TabIndex = 18;
			this.TrainingScheduleToDateTimePicker.Value = new System.DateTime(2026, 6, 10, 1, 42, 3, 273);
			// 
			// TrainingScheduleFromDateTimePicker
			// 
			this.TrainingScheduleFromDateTimePicker.AutoRoundedCorners = true;
			this.TrainingScheduleFromDateTimePicker.BackColor = System.Drawing.Color.Transparent;
			this.TrainingScheduleFromDateTimePicker.Checked = true;
			this.TrainingScheduleFromDateTimePicker.FillColor = System.Drawing.Color.White;
			this.TrainingScheduleFromDateTimePicker.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.TrainingScheduleFromDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Long;
			this.TrainingScheduleFromDateTimePicker.Location = new System.Drawing.Point(25, 85);
			this.TrainingScheduleFromDateTimePicker.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
			this.TrainingScheduleFromDateTimePicker.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
			this.TrainingScheduleFromDateTimePicker.Name = "TrainingScheduleFromDateTimePicker";
			this.TrainingScheduleFromDateTimePicker.Size = new System.Drawing.Size(264, 49);
			this.TrainingScheduleFromDateTimePicker.TabIndex = 17;
			this.TrainingScheduleFromDateTimePicker.Value = new System.DateTime(2026, 6, 10, 1, 42, 3, 273);
			this.TrainingScheduleFromDateTimePicker.ValueChanged += new System.EventHandler(this.ReportFromDateTimePicker_ValueChanged);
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
			this.label5.Location = new System.Drawing.Point(600, 58);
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
			this.PrintReportButton.Location = new System.Drawing.Point(403, 779);
			this.PrintReportButton.Name = "PrintReportButton";
			this.PrintReportButton.Size = new System.Drawing.Size(213, 67);
			this.PrintReportButton.TabIndex = 45;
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
			this.TrainerSaveReportButton.Location = new System.Drawing.Point(1131, 779);
			this.TrainerSaveReportButton.Name = "TrainerSaveReportButton";
			this.TrainerSaveReportButton.Size = new System.Drawing.Size(212, 67);
			this.TrainerSaveReportButton.TabIndex = 46;
			this.TrainerSaveReportButton.Text = "Export as PDF";
			this.TrainerSaveReportButton.Click += new System.EventHandler(this.TrainerSaveReportButton_Click);
			// 
			// TrainingSchedulrGroupBox
			// 
			this.TrainingSchedulrGroupBox.Controls.Add(this.TrainingScheduleDataGridView);
			this.TrainingSchedulrGroupBox.CustomBorderColor = System.Drawing.Color.Gray;
			this.TrainingSchedulrGroupBox.FillColor = System.Drawing.Color.Silver;
			this.TrainingSchedulrGroupBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.TrainingSchedulrGroupBox.ForeColor = System.Drawing.Color.Black;
			this.TrainingSchedulrGroupBox.Location = new System.Drawing.Point(198, 266);
			this.TrainingSchedulrGroupBox.Name = "TrainingSchedulrGroupBox";
			this.TrainingSchedulrGroupBox.Size = new System.Drawing.Size(1437, 473);
			this.TrainingSchedulrGroupBox.TabIndex = 0;
			this.TrainingSchedulrGroupBox.Text = "Training Schedule Report";
			// 
			// TrainingScheduleDataGridView
			// 
			dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
			this.TrainingScheduleDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
			this.TrainingScheduleDataGridView.AutoGenerateColumns = false;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.TrainingScheduleDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.TrainingScheduleDataGridView.ColumnHeadersHeight = 50;
			this.TrainingScheduleDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
			this.TrainingScheduleDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.staffFNameDataGridViewTextBoxColumn,
            this.staffLNameDataGridViewTextBoxColumn,
            this.sessionDateDataGridViewTextBoxColumn,
            this.startTimeDataGridViewTextBoxColumn,
            this.endTimeDataGridViewTextBoxColumn,
            this.availabilityDataGridViewTextBoxColumn});
			this.TrainingScheduleDataGridView.DataSource = this.trainingScheduleDataRptBindingSource;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.TrainingScheduleDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
			this.TrainingScheduleDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
			this.TrainingScheduleDataGridView.Location = new System.Drawing.Point(3, 53);
			this.TrainingScheduleDataGridView.Name = "TrainingScheduleDataGridView";
			this.TrainingScheduleDataGridView.RowHeadersVisible = false;
			this.TrainingScheduleDataGridView.RowHeadersWidth = 51;
			this.TrainingScheduleDataGridView.RowTemplate.Height = 24;
			this.TrainingScheduleDataGridView.Size = new System.Drawing.Size(1403, 417);
			this.TrainingScheduleDataGridView.TabIndex = 0;
			this.TrainingScheduleDataGridView.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
			this.TrainingScheduleDataGridView.ThemeStyle.AlternatingRowsStyle.Font = null;
			this.TrainingScheduleDataGridView.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
			this.TrainingScheduleDataGridView.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
			this.TrainingScheduleDataGridView.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
			this.TrainingScheduleDataGridView.ThemeStyle.BackColor = System.Drawing.Color.White;
			this.TrainingScheduleDataGridView.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
			this.TrainingScheduleDataGridView.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
			this.TrainingScheduleDataGridView.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
			this.TrainingScheduleDataGridView.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.TrainingScheduleDataGridView.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
			this.TrainingScheduleDataGridView.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
			this.TrainingScheduleDataGridView.ThemeStyle.HeaderStyle.Height = 50;
			this.TrainingScheduleDataGridView.ThemeStyle.ReadOnly = false;
			this.TrainingScheduleDataGridView.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
			this.TrainingScheduleDataGridView.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
			this.TrainingScheduleDataGridView.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.TrainingScheduleDataGridView.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
			this.TrainingScheduleDataGridView.ThemeStyle.RowsStyle.Height = 24;
			this.TrainingScheduleDataGridView.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
			this.TrainingScheduleDataGridView.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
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
			// availabilityDataGridViewTextBoxColumn
			// 
			this.availabilityDataGridViewTextBoxColumn.DataPropertyName = "Availability";
			this.availabilityDataGridViewTextBoxColumn.HeaderText = "Availability";
			this.availabilityDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.availabilityDataGridViewTextBoxColumn.Name = "availabilityDataGridViewTextBoxColumn";
			// 
			// trainingScheduleDataRptBindingSource
			// 
			this.trainingScheduleDataRptBindingSource.DataMember = "TrainingScheduleDataRpt";
			this.trainingScheduleDataRptBindingSource.DataSource = this.groupWst23DataSet;
			// 
			// groupWst23DataSet
			// 
			this.groupWst23DataSet.DataSetName = "GroupWst23DataSet";
			this.groupWst23DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
			// 
			// trainingScheduleDataRptTableAdapter
			// 
			this.trainingScheduleDataRptTableAdapter.ClearBeforeFill = true;
			// 
			// TrainingScheduleReportForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1585, 893);
			this.Controls.Add(this.guna2Panel1);
			this.Name = "TrainingScheduleReportForm";
			this.Text = "TrainingScheduleReportForm";
			this.Load += new System.EventHandler(this.TrainingScheduleReportForm_Load);
			this.guna2Panel1.ResumeLayout(false);
			this.guna2GroupBox3.ResumeLayout(false);
			this.guna2GroupBox3.PerformLayout();
			this.TrainingSchedulrGroupBox.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.TrainingScheduleDataGridView)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.trainingScheduleDataRptBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.groupWst23DataSet)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
		private Guna.UI2.WinForms.Guna2GroupBox TrainingSchedulrGroupBox;
		private Guna.UI2.WinForms.Guna2DataGridView TrainingScheduleDataGridView;
		private GroupWst23DataSet groupWst23DataSet;
		private System.Windows.Forms.BindingSource trainingScheduleDataRptBindingSource;
		private GroupWst23DataSetTableAdapters.TrainingScheduleDataRptTableAdapter trainingScheduleDataRptTableAdapter;
		private Guna.UI2.WinForms.Guna2Button PrintReportButton;
		private Guna.UI2.WinForms.Guna2Button TrainerSaveReportButton;
		private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox3;
		private Guna.UI2.WinForms.Guna2DateTimePicker TrainingScheduleToDateTimePicker;
		private Guna.UI2.WinForms.Guna2DateTimePicker TrainingScheduleFromDateTimePicker;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label5;
		private Guna.UI2.WinForms.Guna2ComboBox trainingScheduleStatusComboBox;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.DataGridViewTextBoxColumn staffFNameDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn staffLNameDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn sessionDateDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn startTimeDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn endTimeDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn availabilityDataGridViewTextBoxColumn;
	}
}