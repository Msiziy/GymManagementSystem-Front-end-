using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Gym_Management_System
{
    public partial class PaidPlanRegisterForm : Form
    {
        // Stores the Register_ID of the selected signed-in member
        private int selectedRegisterID = 0;

        // Stores the Member_Type of the selected member
        // from the Member List DataGridView
        private string selectedMemberType = "";

        public PaidPlanRegisterForm()
        {
            InitializeComponent();
        }

        // =========================================================
        // FORM LOAD
        // =========================================================

        private void PaidPlanRegisterForm_Load(object sender, EventArgs e)
        {
            RegisterDatetxt.Value = DateTime.Today;

            // Time In
            guna2DateTimePicker1.Format = DateTimePickerFormat.Time;
            guna2DateTimePicker1.ShowUpDown = true;

            // Time Out
            guna2DateTimePicker2.Format = DateTimePickerFormat.Time;
            guna2DateTimePicker2.ShowUpDown = true;
            guna2DateTimePicker2.Enabled = false;

            // Sign out disabled until a register row is selected
            SignoutBtn.Enabled = false;

            // Clear errors when Member ID changes
            MemberRegisterIDtxt.TextChanged += ClearError;

            // Load active members into Member List
            this.memberTableAdapter1.FillByStatus(
                this.groupWst23DataSet.Member
            );

            // Load today's signed-in members
            LoadRegisterByDate();
        }

        // =========================================================
        // LOAD REGISTER BY DATE
        // =========================================================

        private void LoadRegisterByDate()
        {
            try
            {
                this.paidPlanRegisterTableAdapter.SearchByDate(
                    this.groupWst23DataSet.PaidPlanRegister,
                    RegisterDatetxt.Value.ToString("yyyy-MM-dd")
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error Loading Register",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // MEMBER LIST DATAGRIDVIEW
        // =========================================================
        //
        // Column 0 = Member_ID
        // Column 1 = First Name
        // Column 2 = Last Name
        // Column 3 = Member_Type
        //
        // Member Type comes from HERE when signing in.
        // =========================================================

        private void guna2DataGridView2_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                if (guna2DataGridView2.CurrentRow == null)
                    return;

                // ---------------------------------------------
                // GET MEMBER ID
                // Column 0 = Member_ID
                // ---------------------------------------------

                object memberID =
                    guna2DataGridView2.CurrentRow.Cells[0].Value;

                // ---------------------------------------------
                // GET MEMBER TYPE
                // Column 3 = Member_Type
                // ---------------------------------------------

                object memberType =
                    guna2DataGridView2.CurrentRow.Cells[3].Value;

                // Make sure Member ID exists
                if (memberID == null ||
                    memberID == DBNull.Value)
                {
                    MessageBox.Show(
                        "No Member ID found.",
                        "Selection Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                // Put Member ID into textbox
                MemberRegisterIDtxt.Text =
                    memberID.ToString();

                // Store Member Type
                if (memberType != null &&
                    memberType != DBNull.Value)
                {
                    selectedMemberType =
                        memberType.ToString().Trim();
                }
                else
                {
                    selectedMemberType = "";
                }

                MemberRegisterIDtxt.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Member Selection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // SIGN IN
        // =========================================================

        private void SignInBtn_Click(object sender, EventArgs e)
        {
            try
            {
                ClearValidationErrors();

                bool isValid = true;

                // ---------------------------------------------
                // CHECK MEMBER ID
                // ---------------------------------------------

                if (string.IsNullOrWhiteSpace(
                    MemberRegisterIDtxt.Text))
                {
                    ShowError(
                        MemberRegisterIDtxt,
                        "Please select or enter a Member ID."
                    );

                    isValid = false;
                }

                // Check Member ID is numeric
                if (!string.IsNullOrWhiteSpace(
                    MemberRegisterIDtxt.Text) &&
                    !int.TryParse(
                        MemberRegisterIDtxt.Text,
                        out _))
                {
                    ShowError(
                        MemberRegisterIDtxt,
                        "Member ID must be numeric."
                    );

                    isValid = false;
                }

                if (!isValid)
                    return;

                // ---------------------------------------------
                // CHECK MEMBER EXISTS
                // ---------------------------------------------

                int count =
                    (int)this.memberTableAdapter1.CheckMemberIDExists(
                        MemberRegisterIDtxt.Text
                    );

                if (count == 0)
                {
                    ShowError(
                        MemberRegisterIDtxt,
                        "Member ID does not exist."
                    );

                    return;
                }

                // ---------------------------------------------
                // CHECK THAT A MEMBER WAS SELECTED
                // AND WE HAVE THEIR MEMBER TYPE
                // ---------------------------------------------

                if (string.IsNullOrWhiteSpace(selectedMemberType))
                {
                    MessageBox.Show(
                        "Please select a member from the Member List.",
                        "Member Not Selected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                // ---------------------------------------------
                // GET DATE AND TIME
                // ---------------------------------------------

                DateTime registerDate =
                    RegisterDatetxt.Value;

                DateTime timeIn =
                    guna2DateTimePicker1.Value;

                // ---------------------------------------------
                // CHECK IF MEMBER IS ALREADY SIGNED IN
                // ---------------------------------------------

                int activeRegister =
                    (int)this.paidPlanRegisterTableAdapter
                    .CheckActiveSignIn(
                        MemberRegisterIDtxt.Text,
                        registerDate.ToString("yyyy-MM-dd")
                    );

                if (activeRegister > 0)
                {
                    MessageBox.Show(
                        "This member is already signed in and has not signed out yet.",
                        "Already Signed In",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                // ---------------------------------------------
                // INSERT INTO PAIDPLANREGISTER
                //
                // Member_Type comes from the Member List,
                // NOT from the MemberType ComboBox.
                // ---------------------------------------------

                this.paidPlanRegisterTableAdapter.SignIn(
                    MemberRegisterIDtxt.Text,
                    registerDate.ToString("yyyy-MM-dd"),
                    timeIn.ToString("HH:mm:ss"),
                    selectedMemberType
                );

                // ---------------------------------------------
                // REFRESH REGISTER
                // ---------------------------------------------

                LoadRegisterByDate();

                MessageBox.Show(
                    "Member signed in successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Sign In Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // SIGNED-IN REGISTER DATAGRIDVIEW
        // =========================================================
        //
        // Column 0 = Register_ID
        // Column 1 = Member_ID
        // Column 2 = Date
        // Column 3 = Time_In
        // Column 4 = Time_Out
        // Column 5 = Member_Type
        // =========================================================

        private void guna2DataGridView1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                if (guna2DataGridView1.CurrentRow == null)
                    return;

                // Enable Sign Out
                SignoutBtn.Enabled = true;
                guna2DateTimePicker2.Enabled = true;

                // ---------------------------------------------
                // REGISTER ID
                // Column 0
                // ---------------------------------------------

                object registerID =
                    guna2DataGridView1.CurrentRow.Cells[0].Value;

                // ---------------------------------------------
                // MEMBER ID
                // Column 1
                // ---------------------------------------------

                object memberID =
                    guna2DataGridView1.CurrentRow.Cells[1].Value;

                // ---------------------------------------------
                // TIME IN
                // Column 3
                // ---------------------------------------------

                object timeIn =
                    guna2DataGridView1.CurrentRow.Cells[3].Value;

                // Store Register ID
                if (registerID != null &&
                    registerID != DBNull.Value)
                {
                    selectedRegisterID =
                        Convert.ToInt32(registerID);
                }

                // Display Member ID
                if (memberID != null &&
                    memberID != DBNull.Value)
                {
                    MemberRegisterIDtxt.Text =
                        memberID.ToString();
                }

                // Display Time In
                if (timeIn != null &&
                    timeIn != DBNull.Value)
                {
                    if (TimeSpan.TryParse(
                        timeIn.ToString(),
                        out TimeSpan parsedTime))
                    {
                        guna2DateTimePicker1.Value =
                            DateTime.Today.Add(parsedTime);
                    }
                    else if (DateTime.TryParse(
                        timeIn.ToString(),
                        out DateTime parsedDate))
                    {
                        guna2DateTimePicker1.Value =
                            parsedDate;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Register Selection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // MEMBER TYPE COMBOBOX
        // =========================================================
        //
        // IMPORTANT:
        // This is ONLY a FILTER.
        //
        // It does NOT determine the Member_Type that gets
        // inserted into PaidPlanRegister.
        // =========================================================

        private void MemberType_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            try
            {
                // Nothing selected = show all members
                // for the selected date
                if (string.IsNullOrWhiteSpace(MemberType.Text))
                {
                    LoadRegisterByDate();
                    return;
                }

                // Filter signed-in members by Member Type
                this.paidPlanRegisterTableAdapter.FillByMemberType(
                    this.groupWst23DataSet.PaidPlanRegister,
                    MemberType.Text.Trim()
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Member Type Filter Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // SIGN OUT
        // =========================================================

        private void SignoutBtn_Click(object sender, EventArgs e)
        {
            try
            {
                ClearValidationErrors();

                bool isValid = true;

                // Check Member ID
                if (string.IsNullOrWhiteSpace(
                    MemberRegisterIDtxt.Text))
                {
                    ShowError(
                        MemberRegisterIDtxt,
                        "Please enter a Member ID."
                    );

                    isValid = false;
                }

                // Check Member ID numeric
                if (!string.IsNullOrWhiteSpace(
                    MemberRegisterIDtxt.Text) &&
                    !int.TryParse(
                        MemberRegisterIDtxt.Text,
                        out _))
                {
                    ShowError(
                        MemberRegisterIDtxt,
                        "Member ID must be numeric."
                    );

                    isValid = false;
                }

                // Check Sign Out time
                if (guna2DateTimePicker2.Value.TimeOfDay <=
                    guna2DateTimePicker1.Value.TimeOfDay)
                {
                    errorProvider1.SetError(
                        guna2DateTimePicker2,
                        "Sign-out time must be after sign-in time."
                    );

                    isValid = false;
                }

                if (!isValid)
                    return;

                // Check selected register
                if (selectedRegisterID == 0)
                {
                    MessageBox.Show(
                        "Please select a member from the register first.",
                        "No Register Selected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                DateTime timeOut =
                    guna2DateTimePicker2.Value;

                // ---------------------------------------------
                // UPDATE SIGN OUT
                // ---------------------------------------------

                int rowsUpdated =
                    this.paidPlanRegisterTableAdapter.SignOut(
                        timeOut.ToString("HH:mm:ss"),
                        selectedRegisterID
                    );

                if (rowsUpdated == 0)
                {
                    MessageBox.Show(
                        "This member has already been signed out for this register.",
                        "Already Signed Out",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                // Reload register
                LoadRegisterByDate();

                MessageBox.Show(
                    "Member signed out successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Sign Out Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // RESET FORM
        // =========================================================

        private void ResetForm()
        {
            MemberRegisterIDtxt.Clear();

            // Reset selected Member Type from Member List
            selectedMemberType = "";

            // Reset filter ComboBox
            MemberType.SelectedIndex = -1;
            MemberType.Text = "";

            RegisterDatetxt.Value =
                DateTime.Today;

            guna2DateTimePicker1.Value =
                DateTime.Now;

            guna2DateTimePicker2.Value =
                DateTime.Now;

            guna2DateTimePicker2.Enabled = false;

            SignoutBtn.Enabled = false;

            selectedRegisterID = 0;

            errorProvider1.Clear();

            MemberRegisterIDtxt.BorderColor =
                Color.Silver;

            // Show all records for selected date
            LoadRegisterByDate();
        }

        // =========================================================
        // DATE CHANGED
        // =========================================================

        private void RegisterDatetxt_ValueChanged(
            object sender,
            EventArgs e)
        {
            LoadRegisterByDate();
        }

        // =========================================================
        // MEMBER SEARCH
        // =========================================================

        private void MemberRegisterIDtxt_TextChanged(
            object sender,
            EventArgs e)
        {
            this.memberTableAdapter1
                .MemberSearchByNameOrIDandStatus(
                    this.groupWst23DataSet.Member,
                    MemberRegisterIDtxt.Text,
                    MemberRegisterIDtxt.Text
                );
        }

        // =========================================================
        // RESET BUTTON
        // =========================================================

        private void guna2Button1_Click(
            object sender,
            EventArgs e)
        {
            ResetForm();
        }

        // =========================================================
        // VALIDATION
        // =========================================================

        private void ClearError(
            object sender,
            EventArgs e)
        {
            if (sender is Guna2TextBox txt)
            {
                txt.BorderColor = Color.Silver;
                errorProvider1.SetError(txt, "");
            }
        }

        private void ClearValidationErrors()
        {
            errorProvider1.Clear();

            MemberRegisterIDtxt.BorderColor =
                Color.Silver;
        }

        private void ShowError(
            Control control,
            string message)
        {
            errorProvider1.SetError(
                control,
                message
            );

            if (control is Guna2TextBox txt)
            {
                txt.BorderColor = Color.Red;
            }
        }

        // =========================================================
        // EMPTY EVENTS
        // =========================================================

        private void TimeInTxt_TextChanged(
            object sender,
            EventArgs e)
        {
        }

        private void guna2Panel1_Paint(
            object sender,
            PaintEventArgs e)
        {
        }

        private void MemberList_Click(
            object sender,
            EventArgs e)
        {
        }
    }
}