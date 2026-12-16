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

            DisplayMemberDataGrid.CurrentCellDirtyStateChanged +=
                guna2DataGridView1_CurrentCellDirtyStateChanged;
            DisplayMemberDataGrid.CellValueChanged +=
                guna2DataGridView1_CellValueChanged;
        }

        private void NotifyMembers_Load(object sender, EventArgs e)
        {
            RefreshNotificationHistory(false);

            if (ReceiptientGroupComboBox.Items.Count > 0)
            {
                if (ReceiptientGroupComboBox.SelectedIndex == 0)
                    LoadRecipients();
                else
                    ReceiptientGroupComboBox.SelectedIndex = 0;
            }
        }

        private void ConfigureRecipientTable()
        {
            DisplayMemberDataGrid.AutoGenerateColumns = false;
            DisplayMemberDataGrid.AllowUserToAddRows = false;
            DisplayMemberDataGrid.AllowUserToDeleteRows = false;
            DisplayMemberDataGrid.RowHeadersVisible = false;
            DisplayMemberDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DisplayMemberDataGrid.MultiSelect = false;
            DisplayMemberDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DisplayMemberDataGrid.Columns.Clear();

            DisplayMemberDataGrid.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "SelectRecipient",
                HeaderText = "Select",
                DataPropertyName = "IsSelected",
                FillWeight = 20
            });

            DisplayMemberDataGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RecipientID",
                HeaderText = "ID",
                DataPropertyName = "RecipientID",
                ReadOnly = true,
                FillWeight = 35
            });

            DisplayMemberDataGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RecipientName",
                HeaderText = "Name",
                DataPropertyName = "RecipientName",
                ReadOnly = true,
                FillWeight = 65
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

            DisplayMemberDataGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left
                | AnchorStyles.Right | AnchorStyles.Bottom;
        }

        private static bool IsEveryone(string group)
        {
            return group.Equals("Everyone", StringComparison.OrdinalIgnoreCase)
                || group.Equals("All", StringComparison.OrdinalIgnoreCase);
        }

        private void LoadRecipients()
        {
            string group = Convert.ToString(ReceiptientGroupComboBox.SelectedItem);
            recipientsTable = null;
            DisplayMemberDataGrid.DataSource = null;
            UpdateSelectionCount();

            if (group.Length == 0)
                return;

            bool isStaff = group.Equals("Trainer", StringComparison.OrdinalIgnoreCase)
                || group.Equals("Manager", StringComparison.OrdinalIgnoreCase);

            const string memberSql = @"
                SELECT Member_ID AS RecipientID,
                       CONCAT(Member_FName, ' ', Member_LName) AS RecipientName
                FROM dbo.Member
                ORDER BY Member_FName, Member_LName;";

            const string staffSql = @"
                SELECT Staff_ID AS RecipientID,
                       CONCAT(Staff_FName, ' ', Staff_LName) AS RecipientName
                FROM dbo.Staff
                WHERE Staff_Role = @Role
                ORDER BY Staff_FName, Staff_LName;";

            try
            {
                var recipients = new DataTable();

                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(isStaff ? staffSql : memberSql, connection))
                using (var adapter = new SqlDataAdapter(command))
                {
                    if (isStaff)
                        command.Parameters.Add("@Role", SqlDbType.VarChar, 20).Value = group;

                    adapter.Fill(recipients);
                }

                recipients.Columns.Add("IsSelected", typeof(bool));

                foreach (DataRow row in recipients.Rows)
                    row["IsSelected"] = false;

                recipientsTable = recipients;
                DisplayMemberDataGrid.DataSource = recipientsTable;
                ApplyRecipientSearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load recipients.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2DataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (DisplayMemberDataGrid.IsCurrentCellDirty)
                DisplayMemberDataGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void guna2DataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0
                && DisplayMemberDataGrid.Columns[e.ColumnIndex].Name == "SelectRecipient")
            {
                UpdateSelectionCount();
            }
        }

        private void UpdateSelectionCount()
        {
            if (lblSelectedCount == null)
                return;

            int selected = 0;
            int total = recipientsTable == null ? 0 : recipientsTable.Rows.Count;

            if (recipientsTable != null)
            {
                foreach (DataRow row in recipientsTable.Rows)
                {
                    if (row["IsSelected"] is bool && (bool)row["IsSelected"])
                        selected++;
                }
            }

            string group = Convert.ToString(ReceiptientGroupComboBox.SelectedItem);
            lblSelectedCount.Text = IsEveryone(group)
                ? "Recipients: all " + total + " members"
                : "Selected: " + selected + " / " + total;
        }

        private void guna2RadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (guna2RadioButton2.Checked)
                SetAllRecipientCheckboxes(true);
        }

        private void ClearAllCheckBtn_CheckedChanged(object sender, EventArgs e)
        {
            if (ClearAllCheckBtn.Checked)
                SetAllRecipientCheckboxes(false);
        }

        private void SetAllRecipientCheckboxes(bool isChecked)
        {
            if (recipientsTable == null)
                return;

            foreach (DataRow row in recipientsTable.Rows)
                row["IsSelected"] = isChecked;

            DisplayMemberDataGrid.Refresh();
            UpdateSelectionCount();
        }

        private void ApplyRecipientSearch()
        {
            if (recipientsTable == null)
                return;

            string search = SearchMembertextBox.Text.Trim();
            var escaped = new System.Text.StringBuilder();

            foreach (char character in search)
            {
                switch (character)
                {
                    case '\'': escaped.Append("''"); break;
                    case '[': escaped.Append("[[]"); break;
                    case ']': escaped.Append("[]]"); break;
                    case '%': escaped.Append("[%]"); break;
                    case '*': escaped.Append("[*]"); break;
                    default: escaped.Append(character); break;
                }
            }

            recipientsTable.DefaultView.RowFilter = search.Length == 0
                ? ""
                : "RecipientID LIKE '%" + escaped
                    + "%' OR RecipientName LIKE '%" + escaped + "%'";

            UpdateSelectionCount();
        }

        private void RefreshNotificationHistory(bool showMessage)
        {
            try
            {
                notificationsTableAdapter.Fill(groupWst23DataSet.Notifications);
                NotificationTableDataGridView.Refresh();

                if (showMessage)
                    MessageBox.Show("Notification history refreshed.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not refresh notification history.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SubmitNotification()
        {
            string title = NotificationTitleTextBox.Text.Trim();
            string message = MessageTextBox.Text.Trim();
            string group = Convert.ToString(ReceiptientGroupComboBox.SelectedItem);
            string createdBy = Convert.ToString(UserSession.StaffID).Trim();

            if (title.Length == 0 || title.Length > 100)
            {
                MessageBox.Show("Enter a notification title between 1 and 100 characters.");
                NotificationTitleTextBox.Focus();
                return;
            }

            if (message.Length == 0 || message.Length > 500)
            {
                MessageBox.Show("Enter a notification message between 1 and 500 characters.");
                MessageTextBox.Focus();
                return;
            }

            bool sendToAll = IsEveryone(group);
            bool sendToTrainer = group.Equals("Trainer", StringComparison.OrdinalIgnoreCase);
            bool sendToMember = group.Equals("Member", StringComparison.OrdinalIgnoreCase);

            if (!sendToAll && !sendToTrainer && !sendToMember)
            {
                MessageBox.Show("Select Member, Trainer, or Everyone to send a notification.");
                return;
            }

            if (createdBy.Length == 0 || createdBy.Length > 6)
            {
                MessageBox.Show("Please log in with a valid staff account.");
                return;
            }

            if (DisplayMemberDataGrid.IsCurrentCellDirty)
                DisplayMemberDataGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);

            DisplayMemberDataGrid.EndEdit();

            var selectedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (!sendToAll && recipientsTable != null)
            {
                foreach (DataRow row in recipientsTable.Rows)
                {
                    if (row["IsSelected"] is bool && (bool)row["IsSelected"])
                        selectedIds.Add(Convert.ToString(row["RecipientID"]).Trim());
                }
            }

            if (!sendToAll && selectedIds.Count == 0)
            {
                MessageBox.Show("Please tick at least one recipient.");
                return;
            }

            string audience = sendToAll
                ? "all members"
                : selectedIds.Count + (sendToTrainer ? " selected trainer(s)" : " selected member(s)");

            if (MessageBox.Show("Send this notification to " + audience + "?",
                "Confirm Notification", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes)
            {
                return;
            }

            const string notificationSql = @"
                INSERT INTO dbo.Notifications
                    (Title, Message, Target_Type, Created_By, Created_At)
                OUTPUT INSERTED.Notification_ID
                VALUES
                    (@Title, @Message, @TargetType, @CreatedBy, CAST(GETDATE() AS time));";

            const string everyoneSql = @"
                INSERT INTO dbo.Notification_Target (Notification_ID, User_ID, Is_Read)
                SELECT @NotificationID, Member_ID, '0'
                FROM dbo.Member;";

            const string trainerSql = @"
                INSERT INTO dbo.Notification_Target (Notification_ID, Staff_ID, Is_Read)
                SELECT @NotificationID, Staff_ID, '0'
                FROM dbo.Staff
                WHERE Staff_ID = @RecipientID AND Staff_Role = 'Trainer';";

            const string memberSql = @"
                INSERT INTO dbo.Notification_Target (Notification_ID, User_ID, Is_Read)
                SELECT @NotificationID, Member_ID, '0'
                FROM dbo.Member
                WHERE Member_ID = @RecipientID;";

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (var transaction = connection.BeginTransaction())
                    {
                        int notificationId;

                        using (var command = new SqlCommand(notificationSql, connection, transaction))
                        {
                            command.Parameters.Add("@Title", SqlDbType.VarChar, 100).Value = title;
                            command.Parameters.Add("@Message", SqlDbType.VarChar, 500).Value = message;
                            command.Parameters.Add("@TargetType", SqlDbType.VarChar, 10).Value =
                                sendToAll ? "ALL" : "SELECTED";
                            command.Parameters.Add("@CreatedBy", SqlDbType.VarChar, 50).Value = createdBy;

                            notificationId = Convert.ToInt32(command.ExecuteScalar());
                        }

                        string targetSql = sendToAll ? everyoneSql
                            : sendToTrainer ? trainerSql : memberSql;

                        using (var command = new SqlCommand(targetSql, connection, transaction))
                        {
                            command.Parameters.Add("@NotificationID", SqlDbType.Int).Value =
                                notificationId;

                            if (sendToAll)
                            {
                                command.ExecuteNonQuery();
                            }
                            else
                            {
                                var recipient = command.Parameters.Add(
                                    "@RecipientID", SqlDbType.VarChar, sendToTrainer ? 6 : 9);

                                foreach (string id in selectedIds)
                                {
                                    recipient.Value = id;

                                    if (command.ExecuteNonQuery() != 1)
                                        throw new InvalidOperationException(
                                            "A selected recipient is no longer available. Reload the list and try again.");
                                }
                            }
                        }

                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not submit the notification.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Notification submitted successfully.");
            NotificationTitleTextBox.Clear();
            MessageTextBox.Clear();
            RefreshNotificationHistory(false);
        }

        private void NotificationTableDataGridView_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = NotificationTableDataGridView.Rows[e.RowIndex];
            NotificationTitleTextBox.Text = Convert.ToString(row.Cells[1].Value);
            MessageTextBox.Text = Convert.ToString(row.Cells[2].Value);
        }

        private void ReceiptientGroupComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRecipients();
        }

        private void SearchMembertextBox_TextChanged(object sender, EventArgs e)
        {
            ApplyRecipientSearch();
        }

        private void SubmitNotificationBtn_Click(object sender, EventArgs e)
        {
            SubmitNotification();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            RefreshNotificationHistory(true);
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void guna2DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void MessageTextBox_TextChanged(object sender, EventArgs e) { }
        private void NotificationTitleTextBox_TextChanged(object sender, EventArgs e) { }
    }
}