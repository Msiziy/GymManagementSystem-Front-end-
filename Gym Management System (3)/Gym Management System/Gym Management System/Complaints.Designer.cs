namespace Gym_Management_System
{
    partial class Complaints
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
			this.totalComplaints = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
			this.ComplaintListSearchDataGrid = new Guna.UI2.WinForms.Guna2DataGridView();
			this.complaintIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.categoryDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.locationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.descriptionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.submittedAtDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.isAnonymousDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.memberIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.staffIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.complaintsBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.groupWst23DataSet1 = new Gym_Management_System.GroupWst23DataSet();
			this.CompliantListSearchTextBox = new Guna.UI2.WinForms.Guna2TextBox();
			this.RefreshTableBtn = new Guna.UI2.WinForms.Guna2Button();
			this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
			this.guna2GroupBox3 = new Guna.UI2.WinForms.Guna2GroupBox();
			this.label10 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.SubmitNotificationBtn = new Guna.UI2.WinForms.Guna2Button();
			this.ReceiptientGroupComboBox = new Guna.UI2.WinForms.Guna2ComboBox();
			this.MessageTextBox = new System.Windows.Forms.TextBox();
			this.guna2GroupBox2 = new Guna.UI2.WinForms.Guna2GroupBox();
			this.label8 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.DescriptionTextBox = new System.Windows.Forms.TextBox();
			this.MemberTextBox = new Guna.UI2.WinForms.Guna2TextBox();
			this.LocationTextBox = new Guna.UI2.WinForms.Guna2TextBox();
			this.ComplaintIDTextBox = new Guna.UI2.WinForms.Guna2TextBox();
			this.IsAnonymousTextBox = new Guna.UI2.WinForms.Guna2TextBox();
			this.SubmittedAtTextBox = new Guna.UI2.WinForms.Guna2TextBox();
			this.CategoryTextBox = new Guna.UI2.WinForms.Guna2TextBox();
			this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
			this.label1 = new System.Windows.Forms.Label();
			this.complaintsTableAdapter1 = new Gym_Management_System.GroupWst23DataSetTableAdapters.ComplaintsTableAdapter();
			this.panel1 = new System.Windows.Forms.Panel();
			this.guna2Panel2.SuspendLayout();
			this.guna2GroupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.ComplaintListSearchDataGrid)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.complaintsBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.groupWst23DataSet1)).BeginInit();
			this.guna2Panel3.SuspendLayout();
			this.guna2GroupBox3.SuspendLayout();
			this.guna2GroupBox2.SuspendLayout();
			this.guna2Panel1.SuspendLayout();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// guna2Panel2
			// 
			this.guna2Panel2.Controls.Add(this.totalComplaints);
			this.guna2Panel2.Controls.Add(this.label11);
			this.guna2Panel2.Controls.Add(this.guna2GroupBox1);
			this.guna2Panel2.Controls.Add(this.RefreshTableBtn);
			this.guna2Panel2.Controls.Add(this.guna2Panel3);
			this.guna2Panel2.Location = new System.Drawing.Point(0, 68);
			this.guna2Panel2.Name = "guna2Panel2";
			this.guna2Panel2.Size = new System.Drawing.Size(1921, 984);
			this.guna2Panel2.TabIndex = 6;
			this.guna2Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel2_Paint);
			// 
			// totalComplaints
			// 
			this.totalComplaints.AutoSize = true;
			this.totalComplaints.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.totalComplaints.ForeColor = System.Drawing.Color.Black;
			this.totalComplaints.Location = new System.Drawing.Point(955, 588);
			this.totalComplaints.Name = "totalComplaints";
			this.totalComplaints.Size = new System.Drawing.Size(45, 23);
			this.totalComplaints.TabIndex = 8;
			this.totalComplaints.Text = "total";
			// 
			// label11
			// 
			this.label11.AutoSize = true;
			this.label11.BackColor = System.Drawing.Color.Transparent;
			this.label11.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label11.ForeColor = System.Drawing.Color.Black;
			this.label11.Location = new System.Drawing.Point(809, 588);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(151, 23);
			this.label11.TabIndex = 7;
			this.label11.Text = "Total Complaints : ";
			// 
			// guna2GroupBox1
			// 
			this.guna2GroupBox1.Controls.Add(this.ComplaintListSearchDataGrid);
			this.guna2GroupBox1.Controls.Add(this.CompliantListSearchTextBox);
			this.guna2GroupBox1.CustomBorderColor = System.Drawing.Color.Gray;
			this.guna2GroupBox1.FillColor = System.Drawing.Color.Silver;
			this.guna2GroupBox1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.guna2GroupBox1.ForeColor = System.Drawing.Color.Black;
			this.guna2GroupBox1.Location = new System.Drawing.Point(809, 23);
			this.guna2GroupBox1.Name = "guna2GroupBox1";
			this.guna2GroupBox1.Size = new System.Drawing.Size(1112, 547);
			this.guna2GroupBox1.TabIndex = 4;
			this.guna2GroupBox1.Text = "Complaints List";
			// 
			// ComplaintListSearchDataGrid
			// 
			this.ComplaintListSearchDataGrid.AllowUserToAddRows = false;
			this.ComplaintListSearchDataGrid.AllowUserToDeleteRows = false;
			this.ComplaintListSearchDataGrid.AllowUserToResizeRows = false;
			dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
			dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
			this.ComplaintListSearchDataGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
			this.ComplaintListSearchDataGrid.AutoGenerateColumns = false;
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(134)))), ((int)(((byte)(143)))));
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(134)))), ((int)(((byte)(143)))));
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.ComplaintListSearchDataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.ComplaintListSearchDataGrid.ColumnHeadersHeight = 22;
			this.ComplaintListSearchDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
			this.ComplaintListSearchDataGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.complaintIDDataGridViewTextBoxColumn,
            this.categoryDataGridViewTextBoxColumn,
            this.locationDataGridViewTextBoxColumn,
            this.descriptionDataGridViewTextBoxColumn,
            this.submittedAtDataGridViewTextBoxColumn,
            this.isAnonymousDataGridViewTextBoxColumn,
            this.memberIDDataGridViewTextBoxColumn,
            this.staffIDDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn});
			this.ComplaintListSearchDataGrid.DataSource = this.complaintsBindingSource;
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.ComplaintListSearchDataGrid.DefaultCellStyle = dataGridViewCellStyle3;
			this.ComplaintListSearchDataGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
			this.ComplaintListSearchDataGrid.Location = new System.Drawing.Point(33, 145);
			this.ComplaintListSearchDataGrid.Name = "ComplaintListSearchDataGrid";
			this.ComplaintListSearchDataGrid.ReadOnly = true;
			this.ComplaintListSearchDataGrid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
			dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.White;
			dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.ComplaintListSearchDataGrid.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			this.ComplaintListSearchDataGrid.RowHeadersVisible = false;
			this.ComplaintListSearchDataGrid.RowHeadersWidth = 51;
			this.ComplaintListSearchDataGrid.RowTemplate.Height = 24;
			this.ComplaintListSearchDataGrid.Size = new System.Drawing.Size(1034, 380);
			this.ComplaintListSearchDataGrid.TabIndex = 9;
			this.ComplaintListSearchDataGrid.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
			this.ComplaintListSearchDataGrid.ThemeStyle.AlternatingRowsStyle.Font = null;
			this.ComplaintListSearchDataGrid.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
			this.ComplaintListSearchDataGrid.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
			this.ComplaintListSearchDataGrid.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
			this.ComplaintListSearchDataGrid.ThemeStyle.BackColor = System.Drawing.Color.White;
			this.ComplaintListSearchDataGrid.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
			this.ComplaintListSearchDataGrid.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
			this.ComplaintListSearchDataGrid.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
			this.ComplaintListSearchDataGrid.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.ComplaintListSearchDataGrid.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
			this.ComplaintListSearchDataGrid.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
			this.ComplaintListSearchDataGrid.ThemeStyle.HeaderStyle.Height = 22;
			this.ComplaintListSearchDataGrid.ThemeStyle.ReadOnly = true;
			this.ComplaintListSearchDataGrid.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
			this.ComplaintListSearchDataGrid.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
			this.ComplaintListSearchDataGrid.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.ComplaintListSearchDataGrid.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
			this.ComplaintListSearchDataGrid.ThemeStyle.RowsStyle.Height = 24;
			this.ComplaintListSearchDataGrid.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
			this.ComplaintListSearchDataGrid.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
			this.ComplaintListSearchDataGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ComplaintListSearchDataGrid_CellClick_1);
			// 
			// complaintIDDataGridViewTextBoxColumn
			// 
			this.complaintIDDataGridViewTextBoxColumn.DataPropertyName = "Complaint_ID";
			this.complaintIDDataGridViewTextBoxColumn.HeaderText = "Complaint_ID";
			this.complaintIDDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.complaintIDDataGridViewTextBoxColumn.Name = "complaintIDDataGridViewTextBoxColumn";
			this.complaintIDDataGridViewTextBoxColumn.ReadOnly = true;
			// 
			// categoryDataGridViewTextBoxColumn
			// 
			this.categoryDataGridViewTextBoxColumn.DataPropertyName = "Category";
			this.categoryDataGridViewTextBoxColumn.HeaderText = "Category";
			this.categoryDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.categoryDataGridViewTextBoxColumn.Name = "categoryDataGridViewTextBoxColumn";
			this.categoryDataGridViewTextBoxColumn.ReadOnly = true;
			// 
			// locationDataGridViewTextBoxColumn
			// 
			this.locationDataGridViewTextBoxColumn.DataPropertyName = "Location";
			this.locationDataGridViewTextBoxColumn.HeaderText = "Location";
			this.locationDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.locationDataGridViewTextBoxColumn.Name = "locationDataGridViewTextBoxColumn";
			this.locationDataGridViewTextBoxColumn.ReadOnly = true;
			// 
			// descriptionDataGridViewTextBoxColumn
			// 
			this.descriptionDataGridViewTextBoxColumn.DataPropertyName = "Description";
			this.descriptionDataGridViewTextBoxColumn.HeaderText = "Description";
			this.descriptionDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.descriptionDataGridViewTextBoxColumn.Name = "descriptionDataGridViewTextBoxColumn";
			this.descriptionDataGridViewTextBoxColumn.ReadOnly = true;
			// 
			// submittedAtDataGridViewTextBoxColumn
			// 
			this.submittedAtDataGridViewTextBoxColumn.DataPropertyName = "Submitted_At";
			this.submittedAtDataGridViewTextBoxColumn.HeaderText = "Submitted_At";
			this.submittedAtDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.submittedAtDataGridViewTextBoxColumn.Name = "submittedAtDataGridViewTextBoxColumn";
			this.submittedAtDataGridViewTextBoxColumn.ReadOnly = true;
			// 
			// isAnonymousDataGridViewTextBoxColumn
			// 
			this.isAnonymousDataGridViewTextBoxColumn.DataPropertyName = "Is_Anonymous";
			this.isAnonymousDataGridViewTextBoxColumn.HeaderText = "Is_Anonymous";
			this.isAnonymousDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.isAnonymousDataGridViewTextBoxColumn.Name = "isAnonymousDataGridViewTextBoxColumn";
			this.isAnonymousDataGridViewTextBoxColumn.ReadOnly = true;
			// 
			// memberIDDataGridViewTextBoxColumn
			// 
			this.memberIDDataGridViewTextBoxColumn.DataPropertyName = "Member_ID";
			this.memberIDDataGridViewTextBoxColumn.HeaderText = "Member_ID";
			this.memberIDDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.memberIDDataGridViewTextBoxColumn.Name = "memberIDDataGridViewTextBoxColumn";
			this.memberIDDataGridViewTextBoxColumn.ReadOnly = true;
			// 
			// staffIDDataGridViewTextBoxColumn
			// 
			this.staffIDDataGridViewTextBoxColumn.DataPropertyName = "Staff_ID";
			this.staffIDDataGridViewTextBoxColumn.HeaderText = "Staff_ID";
			this.staffIDDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.staffIDDataGridViewTextBoxColumn.Name = "staffIDDataGridViewTextBoxColumn";
			this.staffIDDataGridViewTextBoxColumn.ReadOnly = true;
			// 
			// statusDataGridViewTextBoxColumn
			// 
			this.statusDataGridViewTextBoxColumn.DataPropertyName = "Status";
			this.statusDataGridViewTextBoxColumn.HeaderText = "Status";
			this.statusDataGridViewTextBoxColumn.MinimumWidth = 6;
			this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
			this.statusDataGridViewTextBoxColumn.ReadOnly = true;
			// 
			// complaintsBindingSource
			// 
			this.complaintsBindingSource.DataMember = "Complaints";
			this.complaintsBindingSource.DataSource = this.groupWst23DataSet1;
			// 
			// groupWst23DataSet1
			// 
			this.groupWst23DataSet1.DataSetName = "GroupWst23DataSet";
			this.groupWst23DataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
			// 
			// CompliantListSearchTextBox
			// 
			this.CompliantListSearchTextBox.AutoRoundedCorners = true;
			this.CompliantListSearchTextBox.BorderColor = System.Drawing.Color.Black;
			this.CompliantListSearchTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.CompliantListSearchTextBox.DefaultText = "";
			this.CompliantListSearchTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
			this.CompliantListSearchTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
			this.CompliantListSearchTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.CompliantListSearchTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.CompliantListSearchTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.CompliantListSearchTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.CompliantListSearchTextBox.ForeColor = System.Drawing.Color.Black;
			this.CompliantListSearchTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.CompliantListSearchTextBox.Location = new System.Drawing.Point(33, 63);
			this.CompliantListSearchTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.CompliantListSearchTextBox.Name = "CompliantListSearchTextBox";
			this.CompliantListSearchTextBox.PlaceholderText = "Search by ID ,member, or description...";
			this.CompliantListSearchTextBox.SelectedText = "";
			this.CompliantListSearchTextBox.Size = new System.Drawing.Size(446, 43);
			this.CompliantListSearchTextBox.TabIndex = 8;
			this.CompliantListSearchTextBox.TextChanged += new System.EventHandler(this.CompliantListSearchTextBox_TextChanged);
			// 
			// RefreshTableBtn
			// 
			this.RefreshTableBtn.Animated = true;
			this.RefreshTableBtn.AutoRoundedCorners = true;
			this.RefreshTableBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
			this.RefreshTableBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
			this.RefreshTableBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
			this.RefreshTableBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
			this.RefreshTableBtn.FillColor = System.Drawing.Color.Gray;
			this.RefreshTableBtn.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.RefreshTableBtn.ForeColor = System.Drawing.Color.White;
			this.RefreshTableBtn.Location = new System.Drawing.Point(1738, 588);
			this.RefreshTableBtn.Name = "RefreshTableBtn";
			this.RefreshTableBtn.Size = new System.Drawing.Size(180, 45);
			this.RefreshTableBtn.TabIndex = 3;
			this.RefreshTableBtn.Text = "Refresh";
			this.RefreshTableBtn.Click += new System.EventHandler(this.RefreshTableBtn_Click);
			// 
			// guna2Panel3
			// 
			this.guna2Panel3.Controls.Add(this.guna2GroupBox3);
			this.guna2Panel3.Controls.Add(this.guna2GroupBox2);
			this.guna2Panel3.Location = new System.Drawing.Point(0, 3);
			this.guna2Panel3.Name = "guna2Panel3";
			this.guna2Panel3.Size = new System.Drawing.Size(787, 966);
			this.guna2Panel3.TabIndex = 0;
			// 
			// guna2GroupBox3
			// 
			this.guna2GroupBox3.BackColor = System.Drawing.Color.Transparent;
			this.guna2GroupBox3.Controls.Add(this.label10);
			this.guna2GroupBox3.Controls.Add(this.label9);
			this.guna2GroupBox3.Controls.Add(this.SubmitNotificationBtn);
			this.guna2GroupBox3.Controls.Add(this.ReceiptientGroupComboBox);
			this.guna2GroupBox3.Controls.Add(this.MessageTextBox);
			this.guna2GroupBox3.CustomBorderColor = System.Drawing.Color.Gray;
			this.guna2GroupBox3.FillColor = System.Drawing.Color.Silver;
			this.guna2GroupBox3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.guna2GroupBox3.ForeColor = System.Drawing.Color.Black;
			this.guna2GroupBox3.Location = new System.Drawing.Point(12, 498);
			this.guna2GroupBox3.Name = "guna2GroupBox3";
			this.guna2GroupBox3.Size = new System.Drawing.Size(748, 407);
			this.guna2GroupBox3.TabIndex = 11;
			this.guna2GroupBox3.Text = "Manager Response";
			// 
			// label10
			// 
			this.label10.AutoSize = true;
			this.label10.Location = new System.Drawing.Point(49, 141);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(155, 23);
			this.label10.TabIndex = 16;
			this.label10.Text = "Manager Response";
			// 
			// label9
			// 
			this.label9.AutoSize = true;
			this.label9.Location = new System.Drawing.Point(49, 69);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(56, 23);
			this.label9.TabIndex = 15;
			this.label9.Text = "Status";
			// 
			// SubmitNotificationBtn
			// 
			this.SubmitNotificationBtn.Animated = true;
			this.SubmitNotificationBtn.AutoRoundedCorners = true;
			this.SubmitNotificationBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
			this.SubmitNotificationBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
			this.SubmitNotificationBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
			this.SubmitNotificationBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
			this.SubmitNotificationBtn.FillColor = System.Drawing.Color.Gray;
			this.SubmitNotificationBtn.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.SubmitNotificationBtn.ForeColor = System.Drawing.Color.White;
			this.SubmitNotificationBtn.Location = new System.Drawing.Point(477, 332);
			this.SubmitNotificationBtn.Name = "SubmitNotificationBtn";
			this.SubmitNotificationBtn.Size = new System.Drawing.Size(180, 48);
			this.SubmitNotificationBtn.TabIndex = 14;
			this.SubmitNotificationBtn.Text = "Update Response";
			this.SubmitNotificationBtn.Click += new System.EventHandler(this.SubmitNotificationBtn_Click);
			// 
			// ReceiptientGroupComboBox
			// 
			this.ReceiptientGroupComboBox.AutoRoundedCorners = true;
			this.ReceiptientGroupComboBox.BackColor = System.Drawing.Color.Transparent;
			this.ReceiptientGroupComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.ReceiptientGroupComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.ReceiptientGroupComboBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.ReceiptientGroupComboBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.ReceiptientGroupComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.ReceiptientGroupComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
			this.ReceiptientGroupComboBox.ItemHeight = 30;
			this.ReceiptientGroupComboBox.Items.AddRange(new object[] {
            "Resolved",
            "Pending"});
			this.ReceiptientGroupComboBox.Location = new System.Drawing.Point(116, 69);
			this.ReceiptientGroupComboBox.Name = "ReceiptientGroupComboBox";
			this.ReceiptientGroupComboBox.Size = new System.Drawing.Size(368, 36);
			this.ReceiptientGroupComboBox.TabIndex = 13;
			// 
			// MessageTextBox
			// 
			this.MessageTextBox.Location = new System.Drawing.Point(45, 176);
			this.MessageTextBox.Multiline = true;
			this.MessageTextBox.Name = "MessageTextBox";
			this.MessageTextBox.Size = new System.Drawing.Size(612, 141);
			this.MessageTextBox.TabIndex = 11;
			// 
			// guna2GroupBox2
			// 
			this.guna2GroupBox2.Controls.Add(this.label8);
			this.guna2GroupBox2.Controls.Add(this.label7);
			this.guna2GroupBox2.Controls.Add(this.label6);
			this.guna2GroupBox2.Controls.Add(this.label5);
			this.guna2GroupBox2.Controls.Add(this.label4);
			this.guna2GroupBox2.Controls.Add(this.label3);
			this.guna2GroupBox2.Controls.Add(this.label2);
			this.guna2GroupBox2.Controls.Add(this.DescriptionTextBox);
			this.guna2GroupBox2.Controls.Add(this.MemberTextBox);
			this.guna2GroupBox2.Controls.Add(this.LocationTextBox);
			this.guna2GroupBox2.Controls.Add(this.ComplaintIDTextBox);
			this.guna2GroupBox2.Controls.Add(this.IsAnonymousTextBox);
			this.guna2GroupBox2.Controls.Add(this.SubmittedAtTextBox);
			this.guna2GroupBox2.Controls.Add(this.CategoryTextBox);
			this.guna2GroupBox2.CustomBorderColor = System.Drawing.Color.Gray;
			this.guna2GroupBox2.FillColor = System.Drawing.Color.Silver;
			this.guna2GroupBox2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.guna2GroupBox2.ForeColor = System.Drawing.Color.Black;
			this.guna2GroupBox2.Location = new System.Drawing.Point(12, 20);
			this.guna2GroupBox2.Name = "guna2GroupBox2";
			this.guna2GroupBox2.Size = new System.Drawing.Size(748, 452);
			this.guna2GroupBox2.TabIndex = 10;
			this.guna2GroupBox2.Text = "Complaint Details";
			this.guna2GroupBox2.Click += new System.EventHandler(this.guna2GroupBox2_Click);
			// 
			// label8
			// 
			this.label8.AutoSize = true;
			this.label8.BackColor = System.Drawing.Color.Transparent;
			this.label8.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label8.ForeColor = System.Drawing.Color.Black;
			this.label8.Location = new System.Drawing.Point(369, 172);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(123, 23);
			this.label8.TabIndex = 43;
			this.label8.Text = "is_Anonymous:";
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.BackColor = System.Drawing.Color.Transparent;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label7.ForeColor = System.Drawing.Color.Black;
			this.label7.Location = new System.Drawing.Point(369, 114);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(115, 23);
			this.label7.TabIndex = 42;
			this.label7.Text = "Submitted At:";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.BackColor = System.Drawing.Color.Transparent;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.ForeColor = System.Drawing.Color.Black;
			this.label6.Location = new System.Drawing.Point(369, 54);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(83, 23);
			this.label6.TabIndex = 41;
			this.label6.Text = "Category:";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.Color.Black;
			this.label5.Location = new System.Drawing.Point(26, 254);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(100, 23);
			this.label5.TabIndex = 40;
			this.label5.Text = "Description:";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.Color.Black;
			this.label4.Location = new System.Drawing.Point(32, 172);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(78, 23);
			this.label4.TabIndex = 39;
			this.label4.Text = "Member:";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.Color.Black;
			this.label3.Location = new System.Drawing.Point(32, 114);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(79, 23);
			this.label3.TabIndex = 38;
			this.label3.Text = "Location:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.Black;
			this.label2.Location = new System.Drawing.Point(28, 55);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(115, 23);
			this.label2.TabIndex = 37;
			this.label2.Text = "Complaint ID:";
			// 
			// DescriptionTextBox
			// 
			this.DescriptionTextBox.Location = new System.Drawing.Point(26, 291);
			this.DescriptionTextBox.Multiline = true;
			this.DescriptionTextBox.Name = "DescriptionTextBox";
			this.DescriptionTextBox.Size = new System.Drawing.Size(570, 67);
			this.DescriptionTextBox.TabIndex = 35;
			// 
			// MemberTextBox
			// 
			this.MemberTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.MemberTextBox.DefaultText = "";
			this.MemberTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
			this.MemberTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
			this.MemberTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.MemberTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.MemberTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.MemberTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.MemberTextBox.ForeColor = System.Drawing.Color.Black;
			this.MemberTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.MemberTextBox.Location = new System.Drawing.Point(26, 196);
			this.MemberTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.MemberTextBox.Name = "MemberTextBox";
			this.MemberTextBox.PlaceholderText = "";
			this.MemberTextBox.SelectedText = "";
			this.MemberTextBox.Size = new System.Drawing.Size(229, 27);
			this.MemberTextBox.TabIndex = 32;
			// 
			// LocationTextBox
			// 
			this.LocationTextBox.AutoRoundedCorners = true;
			this.LocationTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.LocationTextBox.DefaultText = "";
			this.LocationTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
			this.LocationTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
			this.LocationTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.LocationTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.LocationTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.LocationTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F);
			this.LocationTextBox.ForeColor = System.Drawing.Color.Black;
			this.LocationTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.LocationTextBox.Location = new System.Drawing.Point(26, 137);
			this.LocationTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.LocationTextBox.Name = "LocationTextBox";
			this.LocationTextBox.PlaceholderText = "";
			this.LocationTextBox.SelectedText = "";
			this.LocationTextBox.Size = new System.Drawing.Size(229, 27);
			this.LocationTextBox.TabIndex = 31;
			// 
			// ComplaintIDTextBox
			// 
			this.ComplaintIDTextBox.AutoRoundedCorners = true;
			this.ComplaintIDTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.ComplaintIDTextBox.DefaultText = "";
			this.ComplaintIDTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
			this.ComplaintIDTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
			this.ComplaintIDTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.ComplaintIDTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.ComplaintIDTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.ComplaintIDTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F);
			this.ComplaintIDTextBox.ForeColor = System.Drawing.Color.Black;
			this.ComplaintIDTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.ComplaintIDTextBox.Location = new System.Drawing.Point(26, 78);
			this.ComplaintIDTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.ComplaintIDTextBox.Name = "ComplaintIDTextBox";
			this.ComplaintIDTextBox.PlaceholderText = "";
			this.ComplaintIDTextBox.SelectedText = "";
			this.ComplaintIDTextBox.Size = new System.Drawing.Size(229, 28);
			this.ComplaintIDTextBox.TabIndex = 30;
			// 
			// IsAnonymousTextBox
			// 
			this.IsAnonymousTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.IsAnonymousTextBox.DefaultText = "";
			this.IsAnonymousTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
			this.IsAnonymousTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
			this.IsAnonymousTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.IsAnonymousTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.IsAnonymousTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.IsAnonymousTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.IsAnonymousTextBox.ForeColor = System.Drawing.Color.Black;
			this.IsAnonymousTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.IsAnonymousTextBox.Location = new System.Drawing.Point(367, 196);
			this.IsAnonymousTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.IsAnonymousTextBox.Name = "IsAnonymousTextBox";
			this.IsAnonymousTextBox.PlaceholderText = "";
			this.IsAnonymousTextBox.SelectedText = "";
			this.IsAnonymousTextBox.Size = new System.Drawing.Size(229, 27);
			this.IsAnonymousTextBox.TabIndex = 26;
			// 
			// SubmittedAtTextBox
			// 
			this.SubmittedAtTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.SubmittedAtTextBox.DefaultText = "";
			this.SubmittedAtTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
			this.SubmittedAtTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
			this.SubmittedAtTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.SubmittedAtTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.SubmittedAtTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.SubmittedAtTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.SubmittedAtTextBox.ForeColor = System.Drawing.Color.Black;
			this.SubmittedAtTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.SubmittedAtTextBox.Location = new System.Drawing.Point(367, 137);
			this.SubmittedAtTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.SubmittedAtTextBox.Name = "SubmittedAtTextBox";
			this.SubmittedAtTextBox.PlaceholderText = "";
			this.SubmittedAtTextBox.SelectedText = "";
			this.SubmittedAtTextBox.Size = new System.Drawing.Size(229, 27);
			this.SubmittedAtTextBox.TabIndex = 25;
			// 
			// CategoryTextBox
			// 
			this.CategoryTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.CategoryTextBox.DefaultText = "";
			this.CategoryTextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
			this.CategoryTextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
			this.CategoryTextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.CategoryTextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.CategoryTextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.CategoryTextBox.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.CategoryTextBox.ForeColor = System.Drawing.Color.Black;
			this.CategoryTextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.CategoryTextBox.Location = new System.Drawing.Point(367, 78);
			this.CategoryTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.CategoryTextBox.Name = "CategoryTextBox";
			this.CategoryTextBox.PlaceholderText = "";
			this.CategoryTextBox.SelectedText = "";
			this.CategoryTextBox.Size = new System.Drawing.Size(229, 28);
			this.CategoryTextBox.TabIndex = 24;
			// 
			// guna2Panel1
			// 
			this.guna2Panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
			this.guna2Panel1.Controls.Add(this.label1);
			this.guna2Panel1.Location = new System.Drawing.Point(0, 3);
			this.guna2Panel1.Name = "guna2Panel1";
			this.guna2Panel1.Size = new System.Drawing.Size(1921, 68);
			this.guna2Panel1.TabIndex = 7;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.label1.Location = new System.Drawing.Point(101, 21);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(351, 32);
			this.label1.TabIndex = 0;
			this.label1.Text = "Complaints Management";
			// 
			// complaintsTableAdapter1
			// 
			this.complaintsTableAdapter1.ClearBeforeFill = true;
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.SystemColors.ScrollBar;
			this.panel1.Controls.Add(this.guna2Panel1);
			this.panel1.Controls.Add(this.guna2Panel2);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(1924, 1055);
			this.panel1.TabIndex = 7;
			// 
			// Complaints
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1924, 1055);
			this.Controls.Add(this.panel1);
			this.Name = "Complaints";
			this.Text = "Complaints";
			this.Load += new System.EventHandler(this.Complaints_Load);
			this.guna2Panel2.ResumeLayout(false);
			this.guna2Panel2.PerformLayout();
			this.guna2GroupBox1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.ComplaintListSearchDataGrid)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.complaintsBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.groupWst23DataSet1)).EndInit();
			this.guna2Panel3.ResumeLayout(false);
			this.guna2GroupBox3.ResumeLayout(false);
			this.guna2GroupBox3.PerformLayout();
			this.guna2GroupBox2.ResumeLayout(false);
			this.guna2GroupBox2.PerformLayout();
			this.guna2Panel1.ResumeLayout(false);
			this.guna2Panel1.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private Guna.UI2.WinForms.Guna2DataGridView ComplaintListSearchDataGrid;
        private Guna.UI2.WinForms.Guna2TextBox CompliantListSearchTextBox;
        private Guna.UI2.WinForms.Guna2Button RefreshTableBtn;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox3;
        private Guna.UI2.WinForms.Guna2Button SubmitNotificationBtn;
        private Guna.UI2.WinForms.Guna2ComboBox ReceiptientGroupComboBox;
        private System.Windows.Forms.TextBox MessageTextBox;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox2;
        private System.Windows.Forms.TextBox DescriptionTextBox;
        private Guna.UI2.WinForms.Guna2TextBox MemberTextBox;
        private Guna.UI2.WinForms.Guna2TextBox LocationTextBox;
        private Guna.UI2.WinForms.Guna2TextBox ComplaintIDTextBox;
        private Guna.UI2.WinForms.Guna2TextBox IsAnonymousTextBox;
        private Guna.UI2.WinForms.Guna2TextBox SubmittedAtTextBox;
        private Guna.UI2.WinForms.Guna2TextBox CategoryTextBox;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label label1;
        private GroupWst23DataSetTableAdapters.ComplaintsTableAdapter complaintsTableAdapter1;
        private GroupWst23DataSet groupWst23DataSet1;
        private System.Windows.Forms.DataGridViewTextBoxColumn complaintIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn categoryDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn locationDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn submittedAtDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn isAnonymousDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn memberIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn staffIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource complaintsBindingSource;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label totalComplaints;
		private System.Windows.Forms.Label label11;
		private System.Windows.Forms.Panel panel1;
		private Guna.UI2.WinForms.Guna2DataGridViewStyler guna2DataGridViewStyler1;
	}
}