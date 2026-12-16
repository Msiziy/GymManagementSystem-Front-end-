using Guna.UI2.WinForms;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Gym_Management_System
{
    public partial class BookTrainingSessions : Form
    {
        public BookTrainingSessions()
        {
            InitializeComponent();
        }


        // =========================================================
        // FORM LOAD
        // =========================================================

        private void BookTrainingSessions_Load(object sender, EventArgs e)
        {
            try
            {
                session_DateDateTimePicker1.MinDate =
                    DateTime.Today;


                // =================================================
                // LOAD MEMBERS
                // =================================================

                this.memberTableAdapter.Fill(
                    this.groupWst23DataSet.Member
                );


                // =================================================
                // DISABLE TIME PICKERS
                // =================================================

                guna2DateTimePicker1.Enabled = false;
                guna2DateTimePicker2.Enabled = false;


                // =================================================
                // LOAD TRAINER SCHEDULE
                // =================================================
                // =================================================
                // LOAD TRAINER SCHEDULE
                // ONLY TODAY AND FUTURE DATES
                // =================================================

                this.trainer_ScheduleTableAdapter.FillFutureDates(
                      this.groupWst23DataSet.Trainer_Schedule
                );


                this.trainer_ScheduleTableAdapter.SortByAvailability(
    this.groupWst23DataSet.Trainer_Schedule
    
);


                // =================================================
                // LOAD TRAINING SESSIONS
                // =================================================

                this.training_SessionTableAdapter.Fill(
                    this.groupWst23DataSet.Training_Session
                );


                // =================================================
                // LOAD TRAINERS
                // =================================================

                this.staffTableAdapter1.FillByTrainer(
                    this.groupWst23DataSet.Staff
                );


                // =================================================
                // LOAD TIME SLOTS
                // =================================================

                this.time_SlotTableAdapter.Fill(
                    this.groupWst23DataSet.Time_Slot
                );


                // =================================================
                // TIME PICKER SETTINGS
                // =================================================

                guna2DateTimePicker1.Format =
                    DateTimePickerFormat.Time;

                guna2DateTimePicker1.ShowUpDown =
                    true;


                guna2DateTimePicker2.Format =
                    DateTimePickerFormat.Time;

                guna2DateTimePicker2.ShowUpDown =
                    true;


                CalculateDuration();


                // =================================================
                // VALIDATION EVENTS
                // =================================================

                member_IDTextBox1.TextChanged += ClearError;

                StaffCB1.TextChanged += ClearComboError;

                SessionTypeCB1.TextChanged += ClearComboError;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load training session form.\n\n" +
                    ex.Message,
                    "Form Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // VARIABLES
        // =========================================================

        string session_ID = "";

        string time_ID = "";

        int capacity = 0;


        // =========================================================
        // CHECK MEMBER ACTIVE STATUS
        // =========================================================
        //
        // Only members whose Member_Status is "Active"
        // are allowed to book training sessions.
        //
        // =========================================================
        // =========================================================
        // LOAD AVAILABLE TRAINING SESSIONS FROM TODAY ONWARDS
        // =========================================================

        private void LoadFutureTrainingSessions()
        {
            try
            {
                // Load all trainer schedules
                this.trainer_ScheduleTableAdapter.Fill(
                    this.groupWst23DataSet.Trainer_Schedule
                );

                DataTable table =
                    this.groupWst23DataSet.Trainer_Schedule;

                // Remove past training sessions
                foreach (DataRow row in table.Select())
                {
                    if (row["Session_Date"] == DBNull.Value)
                    {
                        row.Delete();
                        continue;
                    }

                    DateTime sessionDate;

                    if (!DateTime.TryParse(
                        row["Session_Date"].ToString(),
                        out sessionDate))
                    {
                        row.Delete();
                        continue;
                    }

                    if (sessionDate.Date < DateTime.Today)
                    {
                        row.Delete();
                    }
                }

                // Accept the changes made to the DataTable
                table.AcceptChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load available training sessions.\n\n" +
                    ex.Message,
                    "Training Session Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private bool IsMemberActive()
        {
            try
            {
                // =============================================
                // CHECK MEMBER ID
                // =============================================

                int memberID;

                if (!int.TryParse(
                    member_IDTextBox1.Text.Trim(),
                    out memberID))
                {
                    MessageBox.Show(
                        "Please enter a valid Member ID.",
                        "Invalid Member ID",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return false;
                }


                // =============================================
                // FIND MEMBER IN MEMBER TABLE
                // =============================================

                DataTable memberTable =
                    this.groupWst23DataSet.Member;


                DataRow memberRow = null;


                foreach (DataRow row in memberTable.Rows)
                {
                    if (row.RowState ==
                        DataRowState.Deleted)
                    {
                        continue;
                    }


                    if (row["Member_ID"] == DBNull.Value)
                    {
                        continue;
                    }


                    int existingMemberID;

                    if (!int.TryParse(
                        row["Member_ID"].ToString(),
                        out existingMemberID))
                    {
                        continue;
                    }


                    if (existingMemberID == memberID)
                    {
                        memberRow = row;
                        break;
                    }
                }


                // =============================================
                // MEMBER NOT FOUND
                // =============================================

                if (memberRow == null)
                {
                    MessageBox.Show(
                        "Member was not found.",
                        "Member Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return false;
                }


                // =============================================
                // CHECK MEMBER STATUS
                // =============================================

                if (memberRow["Member_Status"] ==
                    DBNull.Value)
                {
                    MessageBox.Show(
                        "This member does not have a valid status and cannot book a training session.",
                        "Booking Not Allowed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return false;
                }


                string memberStatus =
                    memberRow["Member_Status"]
                    .ToString()
                    .Trim();


                // =============================================
                // ONLY ACTIVE MEMBERS CAN BOOK
                // =============================================

                if (!memberStatus.Equals(
                    "Active",
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "This member is not active and cannot book a training session.",
                        "Booking Not Allowed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return false;
                }


                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to check member status.\n\n" +
                    ex.Message,
                    "Member Status Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
        }


        // =========================================================
        // GET SESSION ID AND CAPACITY
        // =========================================================

        private bool GetSessionID()
        {
            try
            {
                session_ID = "";

                capacity = 0;


                // =================================================
                // CLEAR SESSION TABLE
                // =================================================

                this.groupWst23DataSet.Session_Table.Clear();


                // =================================================
                // FIND SESSION USING SESSION TYPE
                // =================================================

                this.session_TableTableAdapter1.RetrieveBySessionType(
                    this.groupWst23DataSet.Session_Table,
                    SessionTypeCB1.Text
                );


                // =================================================
                // CHECK WHETHER SESSION EXISTS
                // =================================================

                if (this.groupWst23DataSet.Session_Table.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No session was found for session type:\n\n" +
                        SessionTypeCB1.Text,
                        "Session Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return false;
                }


                DataRow row =
                    this.groupWst23DataSet.Session_Table.Rows[0];


                // =================================================
                // GET SESSION ID
                // =================================================

                if (row["Session_ID"] == DBNull.Value)
                {
                    MessageBox.Show(
                        "The selected session does not have a Session ID.",
                        "Session Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return false;
                }


                session_ID =
                    row["Session_ID"].ToString();


                // =================================================
                // GET CAPACITY
                // =================================================

                if (row["Session_Capacity"] == DBNull.Value)
                {
                    MessageBox.Show(
                        "The selected session does not have a capacity.",
                        "Capacity Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return false;
                }


                if (!int.TryParse(
                    row["Session_Capacity"].ToString(),
                    out capacity))
                {
                    MessageBox.Show(
                        "The session capacity is not a valid number.",
                        "Capacity Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return false;
                }


                if (capacity <= 0)
                {
                    MessageBox.Show(
                        "The selected session has a capacity of 0.",
                        "Capacity Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return false;
                }


                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to retrieve session details.\n\n" +
                    ex.Message,
                    "Session Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
        }


        // =========================================================
        // GET TIME ID
        // =========================================================

        private bool GetTimeID()
        {
            try
            {
                time_ID = "";


                // =================================================
                // CLEAR OLD TIME SLOT DATA
                // =================================================

                this.groupWst23DataSet.Time_Slot.Clear();


                TimeSpan selectedTime =
                    guna2DateTimePicker1.Value.TimeOfDay;


                // =================================================
                // FIND TIME ID
                // =================================================

                this.time_SlotTableAdapter1.RetrieveTimeID(
                    this.groupWst23DataSet.Time_Slot,
                    selectedTime.ToString(@"hh\:mm\:ss")
                );


                // =================================================
                // CHECK RESULT
                // =================================================

                if (groupWst23DataSet.Time_Slot.Rows.Count > 0)
                {
                    time_ID =
                        groupWst23DataSet.Time_Slot
                        .Rows[0]["Time_ID"]
                        .ToString();

                    return true;
                }


                MessageBox.Show(
                    "No Time ID found for selected time.",
                    "Time Slot Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );


                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to retrieve Time ID.\n\n" +
                    ex.Message,
                    "Time Slot Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
        }


        // =========================================================
        // CHECK DUPLICATE MEMBER BOOKING
        // =========================================================
        //
        // We now check the Training_Session DataTable directly.
        //
        // A duplicate exists when:
        //
        // Session_ID is the same
        // Member_ID is the same
        // Time_ID is the same
        // Session_Date is the same
        //
        // =========================================================

        private bool HasDuplicateMemberBooking(
            string sessionID,
            string memberID,
            string timeID,
            DateTime sessionDate)
        {
            try
            {
                DataTable table =
                    this.groupWst23DataSet.Training_Session;


                foreach (DataRow row in table.Rows)
                {
                    if (row.RowState ==
                        DataRowState.Deleted)
                    {
                        continue;
                    }


                    // =================================================
                    // GET SESSION ID
                    // =================================================

                    if (row["Session_ID"] == DBNull.Value)
                        continue;


                    string existingSessionID =
                        row["Session_ID"]
                        .ToString()
                        .Trim();


                    // =================================================
                    // GET MEMBER ID
                    // =================================================

                    if (row["Member_ID"] == DBNull.Value)
                        continue;


                    string existingMemberID =
                        row["Member_ID"]
                        .ToString()
                        .Trim();


                    // =================================================
                    // GET TIME ID
                    // =================================================

                    if (row["Time_ID"] == DBNull.Value)
                        continue;


                    string existingTimeID =
                        row["Time_ID"]
                        .ToString()
                        .Trim();


                    // =================================================
                    // GET SESSION DATE
                    // =================================================

                    if (row["Session_Date"] == DBNull.Value)
                        continue;


                    DateTime existingDate;


                    if (!DateTime.TryParse(
                        row["Session_Date"].ToString(),
                        out existingDate))
                    {
                        continue;
                    }


                    // =================================================
                    // CHECK ALL FOUR VALUES
                    // =================================================

                    if (existingSessionID ==
                            sessionID.Trim() &&

                        existingMemberID ==
                            memberID.Trim() &&

                        existingTimeID ==
                            timeID.Trim() &&

                        existingDate.Date ==
                            sessionDate.Date)
                    {
                        return true;
                    }
                }


                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to check for duplicate booking.\n\n" +
                    ex.Message,
                    "Duplicate Booking Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return true;
            }
        }


        // =========================================================
        // BOOK SESSION
        // =========================================================

        private void BookSessionBtn1_Click(
            object sender,
            EventArgs e)
        {
            // =====================================================
            // VALIDATE FORM
            // =====================================================

            if (!ValidateSessionDetails())
                return;


            // =====================================================
            // CHECK MEMBER ACTIVE STATUS
            // =====================================================

            if (!IsMemberActive())
                return;


            // =====================================================
            // CHECK TRAINER AVAILABILITY
            // =====================================================

            if (!TrainerHasAvailabilityForSelectedDate())
                return;


            try
            {
                // =================================================
                // GET SESSION ID
                // =================================================

                if (!GetSessionID())
                {
                    return;
                }


                // =================================================
                // GET TIME ID
                // =================================================

                if (!GetTimeID())
                {
                    return;
                }


                // =================================================
                // GET VALUES
                // =================================================

                string memberID =
                    member_IDTextBox1.Text.Trim();


                string sessionDate =
                    session_DateDateTimePicker1.Value
                    .ToString("yyyy-MM-dd");


                string startTime =
                    guna2DateTimePicker1.Value
                    .ToString("HH:mm:ss");


                string endTime =
                    guna2DateTimePicker2.Value
                    .ToString("HH:mm:ss");


                DateTime selectedSessionDate =
                    session_DateDateTimePicker1.Value.Date;


                // =================================================
                // CHECK DUPLICATE BOOKING
                // =================================================

                if (HasDuplicateMemberBooking(
                    session_ID,
                    memberID,
                    time_ID,
                    selectedSessionDate))
                {
                    MessageBox.Show(
                        "This member has already booked this session.",
                        "Duplicate Booking",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }


                // =================================================
                // GET CURRENT ATTENDANCE
                // =================================================

                int currentAttendance = 0;


                object attendanceResult =
                    training_SessionTableAdapter2
                    .CountMainSessionAttendance(
                        session_ID,
                        time_ID,
                        sessionDate
                    );


                if (attendanceResult != null &&
                    attendanceResult != DBNull.Value)
                {
                    currentAttendance =
                        Convert.ToInt32(attendanceResult);
                }


                // =================================================
                // CHECK SESSION CAPACITY
                // =================================================

                if (currentAttendance >= capacity)
                {
                    MessageBox.Show(
                        "Session capacity has been reached.\n\n" +
                        "Current Attendance: "
                        + currentAttendance
                        + "\nCapacity: "
                        + capacity,
                        "Session Full",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }


                // =================================================
                // INSERT BOOKING
                // =================================================
                //
                // We ONLY insert into Training_Session.
                //
                // =================================================

                training_SessionTableAdapter2.AddSession(
                    session_ID,
                    memberID,
                    StaffCB1.Text,
                    time_ID,
                    sessionDate,
                    "N/A",
                    0,
                    session_DurationTextBox1.Text,
                    "Pending"
                );


                // =================================================
                // GET NEW ATTENDANCE
                // =================================================

                int attendance =
                    Convert.ToInt32(
                        training_SessionTableAdapter2
                        .CountMainSessionAttendance(
                            session_ID,
                            time_ID,
                            sessionDate
                        )
                    );


                // =================================================
                // UPDATE ATTENDANCE
                // =================================================

                training_SessionTableAdapter2
                    .UpdateMemberAttendance(
                        attendance,
                        session_ID,
                        time_ID,
                        sessionDate
                    );


                // =================================================
                // REFRESH TRAINING SESSION DATA
                // =================================================

                this.training_SessionTableAdapter.Fill(
                    this.groupWst23DataSet.Training_Session
                );


                // =================================================
                // CLEAR FORM
                // =================================================

                ClearForm();


                // =================================================
                // SUCCESS MESSAGE
                // =================================================

                MessageBox.Show(
                    $"Training Session Added Successfully.\n\n" +
                    $"Attendance: {attendance}/{capacity}",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message,
                    "Booking Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // CLEAR BUTTON
        // =========================================================

        private void ClearBtn1_Click(
            object sender,
            EventArgs e)
        {
            ClearForm();
        }


        // =========================================================
        // CLEAR TEXTBOX ERROR
        // =========================================================

        private void ClearError(
            object sender,
            EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2TextBox txt)
            {
                txt.BorderColor =
                    Color.Silver;

                errorProvider1.SetError(
                    txt,
                    ""
                );
            }
        }


        // =========================================================
        // CLEAR COMBOBOX ERROR
        // =========================================================

        private void ClearComboError(
            object sender,
            EventArgs e)
        {
            if (sender is ComboBox cb)
            {
                cb.BackColor =
                    Color.White;

                errorProvider1.SetError(
                    cb,
                    ""
                );
            }


            if (sender is Guna.UI2.WinForms.Guna2ComboBox gunaCb)
            {
                gunaCb.FillColor =
                    Color.White;

                errorProvider1.SetError(
                    gunaCb,
                    ""
                );
            }
        }


        // =========================================================
        // SHOW ERROR
        // =========================================================

        private void ShowError(
            Control control,
            string message)
        {
            errorProvider1.SetError(
                control,
                message
            );


            if (control is Guna.UI2.WinForms.Guna2TextBox txt)
            {
                txt.BorderColor =
                    Color.Red;
            }
            else if (control is Guna.UI2.WinForms.Guna2ComboBox gunaCb)
            {
                gunaCb.FillColor =
                    Color.MistyRose;
            }
            else if (control is ComboBox cb)
            {
                cb.BackColor =
                    Color.MistyRose;
            }
        }


        // =========================================================
        // STAFF SELECTED
        // =========================================================

        private void StaffCB1_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            errorProvider1.SetError(
                StaffCB1,
                ""
            );
        }


        // =========================================================
        // SESSION TYPE SELECTED
        // =========================================================

        private void SessionTypeCB1_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            errorProvider1.SetError(
                SessionTypeCB1,
                ""
            );
        }


        // =========================================================
        // CLEAR VALIDATION ERRORS
        // =========================================================

        private void ClearValidationErrors()
        {
            errorProvider1.Clear();


            member_IDTextBox1.BorderColor =
                Color.Silver;


            session_DurationTextBox1.BorderColor =
                Color.Silver;


            StaffCB1.FillColor =
                Color.White;


            SessionTypeCB1.FillColor =
                Color.White;
        }


        // =========================================================
        // STAFF GRID CLICK
        // =========================================================

        private void guna2DataGridView1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (guna2DataGridView1.CurrentRow == null)
                return;


            if (guna2DataGridView1.CurrentRow.Cells[0].Value == null)
                return;


            // =================================================
            // STAFF ID
            // =================================================

            StaffCB1.Text =
                guna2DataGridView1
                .CurrentRow
                .Cells[0]
                .Value
                .ToString();


            // =================================================
            // SPECIALISATION
            // =================================================

            if (guna2DataGridView1.CurrentRow.Cells[6].Value != null)
            {
                SessionTypeCB1.Text =
                    guna2DataGridView1
                    .CurrentRow
                    .Cells[6]
                    .Value
                    .ToString();
            }


            string staffid =
                guna2DataGridView1
                .CurrentRow
                .Cells[0]
                .Value
                .ToString();


            // =================================================
            // LOAD TRAINER SCHEDULE
            // =================================================

            try
            {
                this.trainer_ScheduleTableAdapter.FillByStaffID(
                    this.groupWst23DataSet.Trainer_Schedule,
                    staffid
                );
            }
            catch
            {
                // Ignore
            }
        }


        // =========================================================
        // SCHEDULE GRID CLICK
        // =========================================================

        private void guna2DataGridView2_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (guna2DataGridView2.CurrentRow == null)
                return;


            try
            {
                DateTime selectedDate =
                    Convert.ToDateTime(
                        guna2DataGridView2
                        .CurrentRow
                        .Cells[1]
                        .Value
                    );


                if (selectedDate.Date < DateTime.Today)
                {
                    MessageBox.Show(
                        "The selected session date (" +
                        selectedDate.ToString("yyyy/MM/dd") +
                        ") is in the past. Cannot book a past session.",
                        "Invalid Date",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }


                session_DateDateTimePicker1.Value =
                    selectedDate;


                guna2DateTimePicker1.Value =
                    DateTime.Today.Add(
                        (TimeSpan)
                        guna2DataGridView2
                        .CurrentRow
                        .Cells[2]
                        .Value
                    );


                guna2DateTimePicker2.Value =
                    DateTime.Today.Add(
                        (TimeSpan)
                        guna2DataGridView2
                        .CurrentRow
                        .Cells[3]
                        .Value
                    );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error selecting row: " +
                    ex.Message
                );
            }
        }


        // =========================================================
        // MEMBER SEARCH
        // =========================================================

        private void member_IDTextBox1_TextChanged(
            object sender,
            EventArgs e)
        {
            try
            {
                this.memberTableAdapter.MemberSearchByNameOrID(
                    this.groupWst23DataSet.Member,
                    member_IDTextBox1.Text,
                    member_IDTextBox1.Text
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to search for member.\n\n" +
                    ex.Message,
                    "Member Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // GROUP BOX CLICK
        // =========================================================

        private void guna2GroupBox1_Click(
            object sender,
            EventArgs e)
        {
        }


        // =========================================================
        // END TIME CHANGED
        // =========================================================

        private void guna2DateTimePicker2_ValueChanged(
            object sender,
            EventArgs e)
        {
            CalculateDuration();
        }


        // =========================================================
        // START TIME CHANGED
        // =========================================================

        private void guna2DateTimePicker1_ValueChanged(
            object sender,
            EventArgs e)
        {
            CalculateDuration();
        }


        // =========================================================
        // CALCULATE SESSION DURATION
        // =========================================================

        private void CalculateDuration()
        {
            TimeSpan duration =
                guna2DateTimePicker2.Value -
                guna2DateTimePicker1.Value;


            if (duration.TotalMinutes <= 0)
            {
                session_DurationTextBox1.Text =
                    "N/A";

                return;
            }


            session_DurationTextBox1.Text =
                $"{(int)duration.TotalHours} Hour(s) " +
                $"{duration.Minutes} Minute(s)";
        }


        // =========================================================
        // VALIDATE SESSION DETAILS
        // =========================================================

        private bool ValidateSessionDetails()
        {
            ClearValidationErrors();


            bool isValid = true;


            // =================================================
            // MEMBER ID
            // =================================================

            if (string.IsNullOrWhiteSpace(
                member_IDTextBox1.Text))
            {
                ShowError(
                    member_IDTextBox1,
                    "Member ID is required."
                );

                isValid = false;
            }
            else if (!int.TryParse(
                member_IDTextBox1.Text,
                out _))
            {
                ShowError(
                    member_IDTextBox1,
                    "Member ID must contain numbers only."
                );

                isValid = false;
            }


            // =================================================
            // TRAINER
            // =================================================

            if (string.IsNullOrWhiteSpace(
                StaffCB1.Text))
            {
                ShowError(
                    StaffCB1,
                    "Please select a trainer."
                );

                isValid = false;
            }


            // =================================================
            // SESSION TYPE
            // =================================================

            if (string.IsNullOrWhiteSpace(
                SessionTypeCB1.Text))
            {
                ShowError(
                    SessionTypeCB1,
                    "Please select a session type."
                );

                isValid = false;
            }


            // =================================================
            // DATE
            // =================================================

            if (session_DateDateTimePicker1.Value.Date <
                DateTime.Today)
            {
                MessageBox.Show(
                    "Session date cannot be in the past.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                isValid = false;
            }


            // =================================================
            // DURATION
            // =================================================

            if (session_DurationTextBox1.Text == "N/A" ||
                string.IsNullOrWhiteSpace(
                    session_DurationTextBox1.Text))
            {
                ShowError(
                    session_DurationTextBox1,
                    "Invalid session duration."
                );

                isValid = false;
            }


            // =================================================
            // END TIME
            // =================================================

            if (guna2DateTimePicker2.Value <=
                guna2DateTimePicker1.Value)
            {
                MessageBox.Show(
                    "End time must be later than start time.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                isValid = false;
            }


            return isValid;
        }


        // =========================================================
        // SEARCH TRAINER
        // =========================================================

        private void guna2TextBox1_TextChanged(
            object sender,
            EventArgs e)
        {
            this.staffTableAdapter1.SearchByTrainerRole(
                this.groupWst23DataSet.Staff,
                StaffCB1.Text
            );
        }


        // =========================================================
        // MEMBER GRID CLICK
        // =========================================================

        private void guna2DataGridView3_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (guna2DataGridView3.CurrentRow == null)
                return;


            if (guna2DataGridView3.CurrentRow.Cells[0].Value == null)
                return;


            member_IDTextBox1.Text =
                guna2DataGridView3
                .CurrentRow
                .Cells[0]
                .Value
                .ToString();
        }


        // =========================================================
        // TRAINER ROLE BUTTON
        // =========================================================

        private void trainerRoleToolStripButton_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                this.staffTableAdapter.TrainerRole(
                    this.groupWst23DataSet.Staff
                );
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    ex.Message
                );
            }
        }


        // =========================================================
        // GRID CONTENT CLICK
        // =========================================================

        private void guna2DataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }


        // =========================================================
        // DATE CHANGED
        // =========================================================

        private void session_DateDateTimePicker1_ValueChanged(
            object sender,
            EventArgs e)
        {
            try
            {
                this.trainer_ScheduleTableAdapter.FillByDate(
                    this.groupWst23DataSet.Trainer_Schedule,
                    session_DateDateTimePicker1.Value.ToString()
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load trainer availability.\n\n" +
                    ex.Message,
                    "Availability Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // =========================================================
        // CHECK TRAINER AVAILABILITY
        // =========================================================

        private bool TrainerHasAvailabilityForSelectedDate()
        {
            try
            {
                // =================================================
                // CHECK TRAINER
                // =================================================

                if (string.IsNullOrWhiteSpace(
                    StaffCB1.Text))
                {
                    return false;
                }


                DateTime selectedDate =
                    session_DateDateTimePicker1.Value.Date;


                string selectedStaffID =
                    StaffCB1.Text.Trim();


                // =================================================
                // LOAD SCHEDULE FOR SELECTED DATE
                // =================================================

                this.trainer_ScheduleTableAdapter.FillByDate(
                    this.groupWst23DataSet.Trainer_Schedule,
                    selectedDate.ToString()
                );


                DataTable table =
                    this.groupWst23DataSet.Trainer_Schedule;


                // =================================================
                // CHECK EVERY SCHEDULE
                // =================================================

                foreach (DataRow row in table.Rows)
                {
                    // Staff ID
                    if (row["Staff_ID"] == DBNull.Value)
                        continue;


                    // Session Date
                    if (row["Session_Date"] == DBNull.Value)
                        continue;


                    // Availability
                    if (row["Availability"] == DBNull.Value)
                        continue;


                    string staffID =
                        row["Staff_ID"]
                        .ToString()
                        .Trim();


                    string availability =
                        row["Availability"]
                        .ToString()
                        .Trim();


                    DateTime scheduleDate;


                    if (!DateTime.TryParse(
                        row["Session_Date"].ToString(),
                        out scheduleDate))
                    {
                        continue;
                    }


                    // =================================================
                    // CHECK TRAINER + DATE + AVAILABILITY
                    // =================================================

                    if (staffID ==
                            selectedStaffID &&

                        scheduleDate.Date ==
                            selectedDate.Date &&

                        availability.Equals(
                            "Available",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }


                // =================================================
                // NO AVAILABILITY
                // =================================================

                MessageBox.Show(
                    "The selected trainer has not set availability for " +
                    selectedDate.ToString("yyyy/MM/dd") +
                    ". Please select another date.",
                    "No Trainer Availability",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );


                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to check trainer availability.\n\n" +
                    ex.Message,
                    "Availability Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );


                return false;
            }
        }


        // =========================================================
        // GROUP BOX 2 CLICK
        // =========================================================

        private void guna2GroupBox2_Click(
            object sender,
            EventArgs e)
        {
        }


        // =========================================================
        // CLEAR FORM
        // =========================================================

        private void ClearForm()
        {
            member_IDTextBox1.Clear();


            StaffCB1.Clear();


            SessionTypeCB1.Clear();


            session_DurationTextBox1.Clear();


            session_DateDateTimePicker1.Value =
                DateTime.Today;


            guna2DateTimePicker1.Value =
                DateTime.Today;


            guna2DateTimePicker2.Value =
                DateTime.Today.AddMinutes(30);


            ClearValidationErrors();
        }


        // =========================================================
        // SESSION TYPE TEXT CHANGED
        // =========================================================

        private void SessionTypeCB1_TextChanged(
            object sender,
            EventArgs e)
        {
        }
    }
}
