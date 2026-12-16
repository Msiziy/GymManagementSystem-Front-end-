using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Gym_Management_System
{
    public partial class NotifyMembers : Form
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings[
                "Gym_Management_System.Properties.Settings.GroupWst23ConnectionString"
            ].ConnectionString;

        private Label lblSelectedCount;
        private DataTable recipientsTable;

        public NotifyMembers()
        {
            InitializeComponent();

            ConfigureRecipientTable();
            ConfigureSelectionCount();

            ReceiptientGroupComboBox.SelectedIndexChanged +=
                guna2ComboBox1_SelectedIndexChanged;

            DisplayMemberDataGrid.CurrentCellDirtyStateChanged +=
                guna2DataGridView1_CurrentCellDirtyStateChanged;

            DisplayMemberDataGrid.CellValueChanged +=
                guna2DataGridView1_CellValueChanged;

            SearchMembertextBox.TextChanged +=
                SearchMembertextBox_TextChanged;

            Load += NotifyMembers_Load;
        }

        private void NotifyMembers_Load(object sender, EventArgs e)
        {
            RefreshNotificationHistory(false);

            if (ReceiptientGroupComboBox.Items.Count > 0)
                ReceiptientGroupComboBox.SelectedIndex = 0;

            LoadRecipients();
        }

        private void ConfigureRecipientTable()
        {
            DisplayMemberDataGrid.AutoGenerateColumns = false;
            DisplayMemberDataGrid.AllowUserToAddRows = false;
            DisplayMemberDataGrid.AllowUserToDeleteRows = false;
            DisplayMemberDataGrid.RowHeadersVisible = false;
            DisplayMemberDataGrid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            DisplayMemberDataGrid.MultiSelect = false;
            DisplayMemberDataGrid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            DisplayMemberDataGrid.Columns.Clear();

            DisplayMemberDataGrid.Columns.Add(
                new DataGridViewCheckBoxColumn
                {
                    Name = "SelectRecipient",
                    HeaderText = "Select",
                    DataPropertyName = "IsSelected",
                    FillWeight = 20
                });

            DisplayMemberDataGrid.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "RecipientID",
                    HeaderText = "ID",
                    DataPropertyName = "RecipientID",
                    ReadOnly = true,
                    FillWeight = 35
                });

            DisplayMemberDataGrid.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "RecipientName",
                    HeaderText = "Name",
                    DataPropertyName = "RecipientName",
                    ReadOnly = true,
                    FillWeight = 65
                });

            DisplayMemberDataGrid.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "RecipientType",
                    HeaderText = "Type",
                    DataPropertyName = "RecipientType",
                    ReadOnly = true,
                    Visible = false
                });
        }

        private void ConfigureSelectionCount()
        {
            lblSelectedCount = new Label
            {
                Name = "lblSelectedCount",
                Text = "Selected: 0",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                BackColor = Color.Transparent,
                Location = new Point(
                    DisplayMemberDataGrid.Left,
                    DisplayMemberDataGrid.Bottom + 10)
            };

            guna2Panel3.Controls.Add(lblSelectedCount);
            lblSelectedCount.BringToFront();

            DisplayMemberDataGrid.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right |
                AnchorStyles.Bottom;
        }

        private void guna2ComboBox1_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadRecipients();
        }

        private void LoadRecipients()
        {
            if (ReceiptientGroupComboBox.SelectedItem == null)
                return;

            string selectedGroup =
                ReceiptientGroupComboBox.SelectedItem.ToString();

            try
            {
                DataTable recipients = new DataTable();

                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    string query;

                    if (selectedGroup.Equals(
                        "Member", StringComparison.OrdinalIgnoreCase))
                    {
                        query = @"
                            SELECT
                                CAST(Member_ID AS NVARCHAR(50)) AS RecipientID,
                                CONCAT(Member_FName, ' ', Member_LName) AS RecipientName,
                                CAST('Member' AS NVARCHAR(20)) AS RecipientType
                            FROM Member
                            ORDER BY Member_FName, Member_LName;";
                    }
                    else if (selectedGroup.Equals(
                        "Trainer", StringComparison.OrdinalIgnoreCase))
                    {
                        query = @"
                            SELECT
                                CAST(Staff_ID AS NVARCHAR(50)) AS RecipientID,
                                CONCAT(Staff_FName, ' ', Staff_LName) AS RecipientName,
                                CAST('Trainer' AS NVARCHAR(20)) AS RecipientType
                            FROM Staff
                            WHERE Staff_Role = 'Trainer'
                            ORDER BY Staff_FName, Staff_LName;";
                    }
                    else if (selectedGroup.Equals(
                        "Manager", StringComparison.OrdinalIgnoreCase))
                    {
                        query = @"
                            SELECT
                                CAST(Staff_ID AS NVARCHAR(50)) AS RecipientID,
                                CONCAT(Staff_FName, ' ', Staff_LName) AS RecipientName,
                                CAST('Manager' AS NVARCHAR(20)) AS RecipientType
                            FROM Staff
                            WHERE Staff_Role = 'Manager'
                            ORDER BY Staff_FName, Staff_LName;";
                    }
                    else if (selectedGroup.Equals(
                        "Everyone", StringComparison.OrdinalIgnoreCase) ||
                        selectedGroup.Equals(
                        "All", StringComparison.OrdinalIgnoreCase))
                    {
                        query = @"
                            SELECT
                                CAST(Member_ID AS NVARCHAR(50)) AS RecipientID,
                                CONCAT(Member_FName, ' ', Member_LName) AS RecipientName,
                                CAST('Member' AS NVARCHAR(20)) AS RecipientType
                            FROM Member

                            UNION ALL

                            SELECT
                                CAST(Staff_ID AS NVARCHAR(50)) AS RecipientID,
                                CONCAT(Staff_FName, ' ', Staff_LName) AS RecipientName,
                                CAST(Staff_Role AS NVARCHAR(20)) AS RecipientType
                            FROM Staff
                            WHERE Staff_Role IN ('Manager', 'Trainer')

                            ORDER BY RecipientName;";
                    }
                    else
                    {
                        DisplayMemberDataGrid.DataSource = null;
                        recipientsTable = null;
                        UpdateSelectionCount();
                        return;
                    }

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(recipients);
                    }
                }

                if (!recipients.Columns.Contains("IsSelected"))
                    recipients.Columns.Add("IsSelected", typeof(bool));

                foreach (DataRow row in recipients.Rows)
                    row["IsSelected"] = false;

                recipientsTable = recipients;

                DisplayMemberDataGrid.DataSource = recipientsTable;

                ApplyRecipientSearch();
                UpdateSelectionCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load " + selectedGroup +
                    " recipients.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void guna2DataGridView1_CurrentCellDirtyStateChanged(
            object sender, EventArgs e)
        {
            if (DisplayMemberDataGrid.IsCurrentCellDirty)
            {
                DisplayMemberDataGrid.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        private void guna2DataGridView1_CellValueChanged(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                DisplayMemberDataGrid.Columns[e.ColumnIndex].Name ==
                "SelectRecipient")
            {
                UpdateSelectionCount();
            }
        }

        private void UpdateSelectionCount()
        {
            if (lblSelectedCount == null)
                return;

            int selectedCount = 0;
            int totalCount = recipientsTable == null
                ? 0
                : recipientsTable.Rows.Count;

            if (recipientsTable != null)
            {
                foreach (DataRow row in recipientsTable.Rows)
                {
                    if (row["IsSelected"] != DBNull.Value &&
                        Convert.ToBoolean(row["IsSelected"]))
                    {
                        selectedCount++;
                    }
                }
            }

            lblSelectedCount.Text =
                "Selected: " + selectedCount + " / " + totalCount;
        }

        private void guna2RadioButton2_CheckedChanged(
            object sender, EventArgs e)
        {
            if (guna2RadioButton2.Checked)
                SetAllRecipientCheckboxes(true);
        }

        private void ClearAllCheckBtn_CheckedChanged(
            object sender, EventArgs e)
        {
            if (ClearAllCheckBtn.Checked)
                SetAllRecipientCheckboxes(false);
        }

        private void SetAllRecipientCheckboxes(bool isChecked)
        {
            if (recipientsTable == null)
            {
                UpdateSelectionCount();
                return;
            }

            foreach (DataRow row in recipientsTable.Rows)
                row["IsSelected"] = isChecked;

            DisplayMemberDataGrid.Refresh();
            UpdateSelectionCount();
        }

        private void SearchMembertextBox_TextChanged(
            object sender, EventArgs e)
        {
            ApplyRecipientSearch();
        }

        private void ApplyRecipientSearch()
        {
            if (recipientsTable == null)
                return;

            string searchText = SearchMembertextBox.Text.Trim();

            try
            {
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    recipientsTable.DefaultView.RowFilter = "";
                }
                else
                {
                    string escaped = searchText
                        .Replace("'", "''")
                        .Replace("[", "[[]")
                        .Replace("%", "[%]")
                        .Replace("*", "[*]");

                    recipientsTable.DefaultView.RowFilter =
                        "RecipientID LIKE '%" + escaped +
                        "%' OR RecipientName LIKE '%" + escaped + "%'";
                }

                UpdateSelectionCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Search failed.\n\n" + ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void guna2DataGridView2_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }

        private void ReceiptientGroupComboBox_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadRecipients();
        }

        private void MessageTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private void NotificationTitleTextBox_TextChanged(
            object sender, EventArgs e)
        {
        }

        // Refresh button
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            RefreshNotificationHistory(true);
        }

        private void RefreshNotificationHistory(bool showMessage)
        {
            try
            {
                notificationsTableAdapter.Fill(
                    groupWst23DataSet.Notifications);

                NotificationTableDataGridView.Refresh();

                if (showMessage)
                {
                    MessageBox.Show(
                        "Notification history refreshed.",
                        "Refresh",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not refresh notification history.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Submit button
        private void SubmitNotificationBtn_Click(
            object sender, EventArgs e)
        {
            SubmitNotification();
        }

        private void SubmitNotification()
        {
            string title = NotificationTitleTextBox.Text.Trim();
            string message = MessageTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a notification title.");
                NotificationTitleTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show("Please enter a notification message.");
                MessageTextBox.Focus();
                return;
            }

            if (ReceiptientGroupComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a recipient group.");
                return;
            }

            string group = ReceiptientGroupComboBox.SelectedItem.ToString();

            bool sendToAll =
                group.Equals("All", StringComparison.OrdinalIgnoreCase) ||
                group.Equals("Everyone", StringComparison.OrdinalIgnoreCase);

            // Notification_Target currently supports members only.
            if (group.Equals("Trainer", StringComparison.OrdinalIgnoreCase) ||
                group.Equals("Manager", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Your Notification_Target table currently supports Member_ID only. " +
                    "Trainer and manager delivery requires a database schema change.",
                    "Recipient Limitation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // Identify the currently logged-in user.
            // Created_By currently references Staff.Staff_ID, so only a Staff_ID
            // can be saved until the database schema is changed to support members.
            string createdBy;
            string creatorType;

            if (!string.IsNullOrWhiteSpace(UserSession.StaffID))
            {
                createdBy = UserSession.StaffID.Trim();
                creatorType = "Staff";
            }
            else if (!string.IsNullOrWhiteSpace(UserSession.MemberID))
            {
                createdBy = UserSession.MemberID.Trim();
                creatorType = "Member";
            }
            else
            {
                MessageBox.Show(
                    "The logged-in user could not be identified. Neither Staff ID nor Member ID is available. " +
                    "Please check that your login code sets UserSession.StaffID or UserSession.MemberID.",
                    "Missing User ID",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (creatorType == "Member")
            {
                MessageBox.Show(
                    "A Member ID was found, but Notifications.Created_By currently references Staff.Staff_ID. " +
                    "A member ID cannot be saved in this column until the database schema is changed. " +
                    "Please log in with a staff account or update the notification creator relationship.",
                    "Database Schema Limitation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (createdBy.Length > 6)
            {
                MessageBox.Show(
                    "The logged-in Staff ID exceeds the allowed 6 characters.",
                    "Invalid Staff ID",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            List<string> memberIDs = new List<string>();

            if (recipientsTable != null)
            {
                foreach (DataRow row in recipientsTable.Rows)
                {
                    if (row["IsSelected"] == DBNull.Value ||
                        !Convert.ToBoolean(row["IsSelected"]))
                        continue;

                    if (string.Equals(
                        Convert.ToString(row["RecipientType"]),
                        "Member",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        memberIDs.Add(
                            Convert.ToString(row["RecipientID"]));
                    }
                }
            }

            if (!sendToAll && memberIDs.Count == 0)
            {
                MessageBox.Show(
                    "Please select at least one member.",
                    "No Recipients",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                "Submit this notification?",
                "Confirm Notification",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        int notificationID;

                        string insertNotification = @"
                            INSERT INTO dbo.Notifications
                                (Title, Message, Target_Type, Created_By, Created_At)
                            OUTPUT INSERTED.Notification_ID
                            VALUES
                                (@Title, @Message, @TargetType, @CreatedBy, GETDATE());";

                        using (SqlCommand command =
                            new SqlCommand(
                                insertNotification,
                                connection,
                                transaction))
                        {
                            command.Parameters.Add(
                                "@Title", SqlDbType.NVarChar, 150).Value = title;

                            command.Parameters.Add(
                                "@Message", SqlDbType.NVarChar, -1).Value = message;

                            command.Parameters.Add(
                                "@TargetType", SqlDbType.VarChar, 10).Value =
                                sendToAll ? "ALL" : "SELECTED";

                            // IMPORTANT:
                            // Add @CreatedBy to THIS command before ExecuteScalar().
                            command.Parameters.Add(
                                "@CreatedBy", SqlDbType.VarChar, 6).Value =
                                createdBy;

                            notificationID =
                                Convert.ToInt32(command.ExecuteScalar());
                        }

                        if (sendToAll)
                        {
                            string insertAllTargets = @"
    INSERT INTO dbo.Notification_Target
        (Notification_ID, User_ID, Is_Read)
    SELECT
        @NotificationID, Member_ID, 0
    FROM dbo.Member;";

                            using (SqlCommand command =
                                new SqlCommand(
                                    insertAllTargets,
                                    connection,
                                    transaction))
                            {
                                command.Parameters.Add(
                                    "@NotificationID", SqlDbType.Int).Value =
                                    notificationID;

                                command.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string insertTarget = @"
    INSERT INTO dbo.Notification_Target
        (Notification_ID, User_ID, Is_Read)
    VALUES
        (@NotificationID, @MemberID, 0);";

                            foreach (string memberID in memberIDs)
                            {
                                using (SqlCommand command =
                                    new SqlCommand(
                                        insertTarget,
                                        connection,
                                        transaction))
                                {
                                    command.Parameters.Add(
                                        "@NotificationID", SqlDbType.Int).Value =
                                        notificationID;

                                    // Match this SQL type to your actual Member_ID column.
                                    command.Parameters.Add(
                                        "@MemberID", SqlDbType.VarChar, 50).Value =
                                        memberID;

                                    command.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();

                        MessageBox.Show(
                            "Notification submitted successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        NotificationTitleTextBox.Clear();
                        MessageTextBox.Clear();

                        RefreshNotificationHistory(false);
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // The transaction may already have ended.
                        }

                        MessageBox.Show(
                            "Could not submit the notification.\n\n" +
                            ex.Message,
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}