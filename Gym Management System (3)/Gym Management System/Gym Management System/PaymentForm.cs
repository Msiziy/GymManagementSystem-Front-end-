using Gym_Management_System.GroupWst23DataSetTableAdapters;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Gym_Management_System
{
	public partial class PaymentForm : Form
	{
		// =========================================================
		// VARIABLES
		// =========================================================

		// Stores the selected member's type
		private string selectedMemberType = "";

		// Stores the monthly fee for the selected member
		private decimal selectedMonthlyFee = 0;


		// =========================================================
		// CONSTRUCTOR
		// =========================================================

		public PaymentForm()
		{
			InitializeComponent();
		}


		// =========================================================
		// FORM LOAD
		// =========================================================

		private void PaymentForm_Load(object sender, EventArgs e)
		{
			try
			{
				// -------------------------------------------------
				// LOAD MEMBER TABLE
				// -------------------------------------------------

				this.memberTableAdapter.Fill(
					this.groupWst23DataSet1.Member
				);


				// -------------------------------------------------
				// LOAD MEMBERSHIP TABLE
				// -------------------------------------------------

				this.membershipTableAdapter.Fill(
					this.groupWst23DataSet1.Membership
				);


				// -------------------------------------------------
				// LOAD PAYMENT TABLE
				// -------------------------------------------------

				paymentTableAdapter1.Fill(
					this.groupWst23DataSet1.Payment
				);


				// -------------------------------------------------
				// UPDATE MEMBER STATUSES
				// BASED ON PAYMENT HISTORY
				// -------------------------------------------------

				UpdateAllMemberStatuses();


				// -------------------------------------------------
				// VALIDATION EVENTS
				// -------------------------------------------------

				Membermembership_IDTextBox.TextChanged += ClearError;

				membership_IDTextBox.TextChanged += ClearError;

				payment_BalanceTextBox.TextChanged += ClearError;

				planTypeTxt.TextChanged += ClearError;


				payment_DateDateTimePicker.MinDate =
					DateTime.Today;


				paymentCB.SelectedIndexChanged +=
					ClearComboError;
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Form Load Error",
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
		// Selecting a member automatically determines:
		//
		// Member ID
		// Membership ID
		// Plan Type
		// Amount Due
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


				// =================================================
				// GET MEMBER ID
				// =================================================

				object memberID =
					guna2DataGridView2.CurrentRow.Cells[0].Value;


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


				// =================================================
				// GET MEMBER TYPE
				// =================================================

				object memberType =
					guna2DataGridView2.CurrentRow.Cells[3].Value;


				if (memberType == null ||
					memberType == DBNull.Value)
				{
					MessageBox.Show(
						"No Member Type found for this member.",
						"Selection Error",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning
					);

					return;
				}


				// Store Member Type
				selectedMemberType =
					memberType.ToString().Trim();


				// =================================================
				// DISPLAY MEMBER ID
				// =================================================

				Membermembership_IDTextBox.Text =
					memberID.ToString();


				// =================================================
				// FIND MEMBERSHIP PLAN
				// BASED ON MEMBER TYPE
				// =================================================

				DataRow membershipRow = null;


				foreach (DataRow row in
					this.groupWst23DataSet1.Membership.Rows)
				{
					string planType =
						row["Plan_Type"]?.ToString().Trim();


					if (string.Equals(
						planType,
						selectedMemberType,
						StringComparison.OrdinalIgnoreCase))
					{
						membershipRow = row;

						break;
					}
				}


				// =================================================
				// CHECK WHETHER MEMBERSHIP PLAN WAS FOUND
				// =================================================

				if (membershipRow == null)
				{
					membership_IDTextBox.Clear();

					planTypeTxt.Clear();

					AmountDueTxt.Clear();

					selectedMonthlyFee = 0;


					MessageBox.Show(
						"No membership plan was found for Member Type: "
						+ selectedMemberType,
						"Membership Plan Not Found",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning
					);

					return;
				}


				// =================================================
				// GET MEMBERSHIP ID
				// =================================================

				object membershipID =
					membershipRow["Membership_ID"];


				if (membershipID != null &&
					membershipID != DBNull.Value)
				{
					membership_IDTextBox.Text =
						membershipID.ToString();
				}


				// =================================================
				// GET PLAN TYPE
				// =================================================

				object planTypeValue =
					membershipRow["Plan_Type"];


				if (planTypeValue != null &&
					planTypeValue != DBNull.Value)
				{
					planTypeTxt.Text =
						planTypeValue.ToString();
				}


				// =================================================
				// GET PLAN PRICE
				// =================================================

				object planPrice =
					membershipRow["Plan_Price"];


				if (planPrice != null &&
					planPrice != DBNull.Value)
				{
					selectedMonthlyFee =
						Convert.ToDecimal(planPrice);


					AmountDueTxt.Text =
						selectedMonthlyFee.ToString("0.00");
				}
				else
				{
					selectedMonthlyFee = 0;

					AmountDueTxt.Clear();
				}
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
		// MEMBERSHIP PLANS DATAGRIDVIEW
		// =========================================================
		//
		// THIS GRID IS DISPLAY ONLY.
		//
		// You do NOT select anything from this grid.
		// =========================================================

		private void guna2DataGridView1_CellClick(
			object sender,
			DataGridViewCellEventArgs e)
		{
			// Intentionally empty.
		}


		// =========================================================
		// MEMBER ID TEXTBOX CHANGED
		// =========================================================

		private void Membermembership_IDTextBox_TextChanged(
			object sender,
			EventArgs e)
		{
			try
			{
				this.memberTableAdapter.MemberSearchByNameOrID(
					this.groupWst23DataSet1.Member,
					Membermembership_IDTextBox.Text,
					Membermembership_IDTextBox.Text
				);
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Search Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error
				);
			}
		}


		// =========================================================
		// PAY BUTTON
		// =========================================================

		private void PayBtnPayment_Click_1(
			object sender,
			EventArgs e)
		{
			try
			{
				ClearValidationErrors();


				bool isValid = true;


				// =================================================
				// MEMBER ID
				// =================================================

				if (string.IsNullOrWhiteSpace(
					Membermembership_IDTextBox.Text))
				{
					ShowError(
						Membermembership_IDTextBox,
						"Please select a member."
					);

					isValid = false;
				}


				// =================================================
				// MEMBERSHIP ID
				// =================================================

				if (string.IsNullOrWhiteSpace(
					membership_IDTextBox.Text))
				{
					ShowError(
						membership_IDTextBox,
						"Membership ID could not be determined."
					);

					isValid = false;
				}


				// =================================================
				// PLAN TYPE
				// =================================================

				if (string.IsNullOrWhiteSpace(
					planTypeTxt.Text))
				{
					ShowError(
						planTypeTxt,
						"Membership plan could not be determined."
					);

					isValid = false;
				}


				// =================================================
				// AMOUNT DUE
				// =================================================

				if (selectedMonthlyFee <= 0)
				{
					ShowError(
						AmountDueTxt,
						"Amount Due could not be determined."
					);

					isValid = false;
				}


				// =================================================
				// AMOUNT PAID
				// =================================================

				if (string.IsNullOrWhiteSpace(
					payment_BalanceTextBox.Text))
				{
					ShowError(
						payment_BalanceTextBox,
						"Payment amount is required."
					);

					isValid = false;
				}


				// =================================================
				// PAYMENT TYPE
				// =================================================

				if (paymentCB.SelectedIndex == -1)
				{
					ShowError(
						paymentCB,
						"Please select a payment method."
					);

					isValid = false;
				}


				// =================================================
				// CONVERT AMOUNT PAID
				// =================================================

				decimal amountPaid = 0;


				if (!string.IsNullOrWhiteSpace(
					payment_BalanceTextBox.Text))
				{
					if (!decimal.TryParse(
						payment_BalanceTextBox.Text,
						out amountPaid))
					{
						ShowError(
							payment_BalanceTextBox,
							"Please enter a valid payment amount."
						);

						isValid = false;
					}
				}


				// =================================================
				// STOP IF VALIDATION FAILED
				// =================================================

				if (!isValid)
					return;


				// =================================================
				// CALCULATE NUMBER OF MONTHS
				// =================================================

				int months =
					(int)(amountPaid / selectedMonthlyFee);


				if (months < 1)
				{
					ShowError(
						payment_BalanceTextBox,
						"Amount paid is insufficient for one month. "
						+ "The minimum payment is R"
						+ selectedMonthlyFee.ToString("0.00")
					);

					return;
				}


				// =================================================
				// CHECK THAT PAYMENT IS A FULL NUMBER OF MONTHS
				// =================================================

				decimal expectedAmount =
					months * selectedMonthlyFee;


				if (amountPaid != expectedAmount)
				{
					ShowError(
						payment_BalanceTextBox,
						"Payment must be a multiple of the monthly "
						+ "membership fee of R"
						+ selectedMonthlyFee.ToString("0.00")
					);

					return;
				}


				// =================================================
				// MEMBERSHIP PERIOD
				// =================================================
				//
				// This is ONLY used for the AddPayment method.
				//
				// We DO NOT read Membership_Period from the
				// Payment table.
				//
				// This is why the previous error is fixed.
				// =================================================

				string membershipPeriod =
					months == 1
					? "1 Month"
					: months + " Months";


				// =================================================
				// GET PAYMENT DATE
				// =================================================

				DateTime paymentDate =
					payment_DateDateTimePicker.Value.Date;


				// =================================================
				// GET CURRENT MEMBERSHIP COVERAGE
				// FROM PAYMENT HISTORY
				// =================================================

				DateTime currentCoverageEnd =
					GetMembershipCoverageEndDate(
						Membermembership_IDTextBox.Text.Trim()
					);


				// =================================================
				// CALCULATE NEW COVERAGE
				// =================================================

				DateTime newCoverageEnd;


				// -------------------------------------------------
				// MEMBER IS CURRENTLY ACTIVE
				// -------------------------------------------------
				//
				// Add the new months to their existing coverage.
				// -------------------------------------------------

				if (currentCoverageEnd >= paymentDate)
				{
					newCoverageEnd =
						currentCoverageEnd.AddMonths(months);
				}


				// -------------------------------------------------
				// MEMBER IS EXPIRED / HAS NO PREVIOUS COVERAGE
				// -------------------------------------------------

				else
				{
					newCoverageEnd =
						paymentDate.AddMonths(months);
				}


				// =================================================
				// ADD PAYMENT TO DATABASE
				// =================================================

				paymentTableAdapter2.AddPayment(
					membership_IDTextBox.Text,
					Membermembership_IDTextBox.Text,
					payment_DateDateTimePicker.Value
						.ToString("yyyy-MM-dd"),
					amountPaid,
					membershipPeriod,
					paymentCB.SelectedItem.ToString()
				);


				// =================================================
				// REFRESH PAYMENT GRID
				// =================================================

				paymentTableAdapter2.Fill(
					this.groupWst23DataSet1.Payment
				);


				// =================================================
				// UPDATE MEMBER STATUS
				// =================================================

				UpdateMemberStatus(
					Membermembership_IDTextBox.Text.Trim(),
					newCoverageEnd
				);


				// =================================================
				// SUCCESS MESSAGE
				// =================================================

				MessageBox.Show(
					"Payment Successful!\n\n" +

					"Member ID: "
					+ Membermembership_IDTextBox.Text
					+ "\n" +

					"Membership ID: "
					+ membership_IDTextBox.Text
					+ "\n" +

					"Member Type: "
					+ selectedMemberType
					+ "\n" +

					"Plan Type: "
					+ planTypeTxt.Text
					+ "\n" +

					"Amount Due: R"
					+ selectedMonthlyFee.ToString("0.00")
					+ "\n" +

					"Amount Paid: R"
					+ amountPaid.ToString("0.00")
					+ "\n" +

					"Months Purchased: "
					+ months
					+ "\n\n" +

					"Membership covered until: "
					+ newCoverageEnd.ToString(
						"dd MMMM yyyy"
					)
					+ "\n\n" +

					"Member Status: Active",

					"Payment Successful",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information
				);


				// =================================================
				// CLEAR FORM
				// =================================================

				clearDetails();
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Payment Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error
				);
			}
		}


		// =========================================================
		// GET MEMBERSHIP COVERAGE END DATE
		// =========================================================
		//
		// IMPORTANT:
		//
		// We DO NOT use Membership_Period from Payment.
		//
		// Instead:
		//
		// Payment Amount
		//       ÷
		// Membership Plan Price
		//       =
		// Number of Months
		//
		// Example:
		//
		// R900 ÷ R300 = 3 months
		//
		// Therefore:
		//
		// Payment Date + 3 months
		//
		// This allows us to calculate membership coverage without
		// adding an expiry date to Member.
		// =========================================================

		private DateTime GetMembershipCoverageEndDate(
			string memberID)
		{
			DateTime coverageEnd =
				DateTime.MinValue;


			// =========================================================
			// GET PAYMENT TABLE
			// =========================================================

			DataTable paymentTable =
				this.groupWst23DataSet1.Payment;


			// =========================================================
			// CHECK REQUIRED COLUMNS
			// =========================================================

			if (!paymentTable.Columns.Contains("Member_ID"))
			{
				throw new Exception(
					"Column 'Member_ID' does not belong to table Payment."
				);
			}


			if (!paymentTable.Columns.Contains("Payment_Date"))
			{
				throw new Exception(
					"Column 'Payment_Date' does not belong to table Payment."
				);
			}


			if (!paymentTable.Columns.Contains("Membership_ID"))
			{
				throw new Exception(
					"Column 'Membership_ID' does not belong to table Payment."
				);
			}


			// =========================================================
			// FIND THE PAYMENT AMOUNT COLUMN
			// =========================================================
			//
			// Your database does not have Membership_Period.
			//
			// We therefore need the payment amount.
			//
			// The code checks several possible names so it can work
			// with your existing DataSet.
			// =========================================================

			string amountColumn =
				GetPaymentAmountColumn(paymentTable);


			if (string.IsNullOrEmpty(amountColumn))
			{
				throw new Exception(
					"Could not find the payment amount column in the Payment table."
				);
			}


			// =========================================================
			// GET MEMBER'S PAYMENTS
			// =========================================================
			//
			// Sort payments from oldest to newest.
			//
			// This is important because we need to extend existing
			// membership coverage correctly.
			// =========================================================

			DataRow[] paymentRows =
				paymentTable.Select(
					"Member_ID = '" +
					memberID.Replace("'", "''") +
					"'",
					"Payment_Date ASC"
				);


			// =========================================================
			// PROCESS EACH PAYMENT
			// =========================================================

			foreach (DataRow paymentRow in paymentRows)
			{
				// -------------------------------------------------
				// PAYMENT DATE
				// -------------------------------------------------

				if (paymentRow["Payment_Date"] == DBNull.Value)
					continue;


				DateTime paymentDate;


				if (!DateTime.TryParse(
					paymentRow["Payment_Date"].ToString(),
					out paymentDate))
				{
					continue;
				}


				paymentDate =
					paymentDate.Date;


				// -------------------------------------------------
				// PAYMENT AMOUNT
				// -------------------------------------------------

				if (paymentRow[amountColumn] == DBNull.Value)
					continue;


				decimal amountPaid;


				if (!decimal.TryParse(
					paymentRow[amountColumn].ToString(),
					out amountPaid))
				{
					continue;
				}


				if (amountPaid <= 0)
					continue;


				// -------------------------------------------------
				// MEMBERSHIP ID
				// -------------------------------------------------

				if (paymentRow["Membership_ID"] == DBNull.Value)
					continue;


				string membershipID =
					paymentRow["Membership_ID"].ToString();


				// -------------------------------------------------
				// FIND MEMBERSHIP PLAN
				// -------------------------------------------------

				DataRow membershipRow = null;


				foreach (DataRow row in
					this.groupWst23DataSet1.Membership.Rows)
				{
					if (row["Membership_ID"] != DBNull.Value &&
						row["Membership_ID"].ToString()
							.Equals(
								membershipID,
								StringComparison.OrdinalIgnoreCase))
					{
						membershipRow = row;

						break;
					}
				}


				// -------------------------------------------------
				// MEMBERSHIP PLAN NOT FOUND
				// -------------------------------------------------

				if (membershipRow == null)
					continue;


				// -------------------------------------------------
				// GET PLAN PRICE
				// -------------------------------------------------

				if (membershipRow["Plan_Price"] == DBNull.Value)
					continue;


				decimal monthlyFee;


				if (!decimal.TryParse(
					membershipRow["Plan_Price"].ToString(),
					out monthlyFee))
				{
					continue;
				}


				if (monthlyFee <= 0)
					continue;


				// -------------------------------------------------
				// CALCULATE MONTHS
				// -------------------------------------------------

				int months =
					(int)(amountPaid / monthlyFee);


				if (months < 1)
					continue;


				// -------------------------------------------------
				// DETERMINE START DATE
				// -------------------------------------------------

				DateTime startDate;


				if (coverageEnd >= paymentDate)
				{
					// The member was already covered.

					startDate =
						coverageEnd;
				}
				else
				{
					// The previous coverage had expired.

					startDate =
						paymentDate;
				}


				// -------------------------------------------------
				// CALCULATE PAYMENT COVERAGE
				// -------------------------------------------------

				DateTime paymentCoverageEnd =
					startDate.AddMonths(months);


				// -------------------------------------------------
				// UPDATE TOTAL COVERAGE
				// -------------------------------------------------

				if (paymentCoverageEnd > coverageEnd)
				{
					coverageEnd =
						paymentCoverageEnd;
				}
			}


			return coverageEnd;
		}


		// =========================================================
		// FIND PAYMENT AMOUNT COLUMN
		// =========================================================

		private string GetPaymentAmountColumn(
			DataTable paymentTable)
		{
			// -------------------------------------------------
			// First possibility:
			// Payment_Balance
			// -------------------------------------------------

			if (paymentTable.Columns.Contains(
				"Payment_Balance"))
			{
				return "Payment_Balance";
			}


			// -------------------------------------------------
			// Second possibility:
			// Payment_Amount
			// -------------------------------------------------

			if (paymentTable.Columns.Contains(
				"Payment_Amount"))
			{
				return "Payment_Amount";
			}


			// -------------------------------------------------
			// Third possibility:
			// Amount_Paid
			// -------------------------------------------------

			if (paymentTable.Columns.Contains(
				"Amount_Paid"))
			{
				return "Amount_Paid";
			}


			// -------------------------------------------------
			// Fourth possibility:
			// Amount
			// -------------------------------------------------

			if (paymentTable.Columns.Contains(
				"Amount"))
			{
				return "Amount";
			}


			// -------------------------------------------------
			// No amount column found
			// -------------------------------------------------

			return "";
		}


		// =========================================================
		// UPDATE MEMBER STATUS
		// =========================================================
		//
		// We ONLY store Active/Inactive.
		//
		// We DO NOT store an expiry date.
		// =========================================================

		private void UpdateMemberStatus(
			string memberID,
			DateTime coverageEnd)
		{
			try
			{
				DataRow memberRow = null;


				// =================================================
				// FIND MEMBER
				// =================================================

				foreach (DataRow row in
					this.groupWst23DataSet1.Member.Rows)
				{
					if (row["Member_ID"] != DBNull.Value &&
						row["Member_ID"]
							.ToString()
							.Equals(
								memberID,
								StringComparison.OrdinalIgnoreCase))
					{
						memberRow = row;

						break;
					}
				}


				// =================================================
				// MEMBER NOT FOUND
				// =================================================

				if (memberRow == null)
				{
					MessageBox.Show(
						"Member could not be found when updating status.",
						"Status Update Error",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning
					);

					return;
				}


				// =================================================
				// DETERMINE STATUS
				// =================================================

				if (coverageEnd >= DateTime.Today)
				{
					memberRow["Member_Status"] =
						"Active";
				}
				else
				{
					memberRow["Member_Status"] =
						"Inactive";
				}


				// =================================================
				// SAVE MEMBER STATUS
				// =================================================

				this.memberTableAdapter.Update(
					this.groupWst23DataSet1.Member
				);
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Member Status Update Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
			}
		}


		// =========================================================
		// UPDATE ALL MEMBER STATUSES
		// =========================================================
		//
		// Runs when the Payment Form opens.
		//
		// Every member's payment history is checked.
		//
		// If their coverage has expired:
		//
		// Active → Inactive
		//
		// If they still have coverage:
		//
		// Inactive → Active
		// =========================================================

		private void UpdateAllMemberStatuses()
		{
			try
			{
				bool changesMade =
					false;


				// =================================================
				// CHECK EVERY MEMBER
				// =================================================

				foreach (DataRow memberRow in
					this.groupWst23DataSet1.Member.Rows)
				{
					if (memberRow.RowState ==
						DataRowState.Deleted)
					{
						continue;
					}


					if (memberRow["Member_ID"] ==
						DBNull.Value)
					{
						continue;
					}


					string memberID =
						memberRow["Member_ID"]
							.ToString();


					// =================================================
					// GET COVERAGE
					// =================================================

					DateTime coverageEnd =
						GetMembershipCoverageEndDate(
							memberID
						);


					// =================================================
					// DETERMINE NEW STATUS
					// =================================================

					string newStatus;


					if (coverageEnd >= DateTime.Today)
					{
						newStatus =
							"Active";
					}
					else
					{
						newStatus =
							"Inactive";
					}


					// =================================================
					// GET CURRENT STATUS
					// =================================================

					string currentStatus =
						memberRow["Member_Status"]
							?.ToString();


					// =================================================
					// ONLY CHANGE IF NECESSARY
					// =================================================

					if (!string.Equals(
						currentStatus,
						newStatus,
						StringComparison.OrdinalIgnoreCase))
					{
						memberRow["Member_Status"] =
							newStatus;


						changesMade =
							true;
					}
				}


				// =================================================
				// SAVE CHANGES
				// =================================================

				if (changesMade)
				{
					this.memberTableAdapter.Update(
						this.groupWst23DataSet1.Member
					);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Member Status Update Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning
				);
			}
		}


		// =========================================================
		// CLEAR DETAILS
		// =========================================================

		private void clearDetails()
		{
			Membermembership_IDTextBox.Clear();

			membership_IDTextBox.Clear();

			payment_BalanceTextBox.Clear();

			planTypeTxt.Clear();

			AmountDueTxt.Clear();

			paymentCB.SelectedIndex = -1;


			selectedMemberType =
				"";


			selectedMonthlyFee =
				0;


			ClearValidationErrors();
		}


		// =========================================================
		// CLEAR BUTTON
		// =========================================================

		private void clearBtnPayment_Click_1(
			object sender,
			EventArgs e)
		{
			clearDetails();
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
		}


		// =========================================================
		// CLEAR ALL VALIDATION ERRORS
		// =========================================================

		private void ClearValidationErrors()
		{
			errorProvider1.Clear();


			Membermembership_IDTextBox.BorderColor =
				Color.Silver;


			membership_IDTextBox.BorderColor =
				Color.Silver;


			payment_BalanceTextBox.BorderColor =
				Color.Silver;


			planTypeTxt.BorderColor =
				Color.Silver;


			paymentCB.BackColor =
				Color.White;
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
			else if (control is ComboBox cb)
			{
				cb.BackColor =
					Color.MistyRose;
			}
		}


		// =========================================================
		// PANEL PAINT
		// =========================================================

		private void guna2Panel1_Paint(
			object sender,
			PaintEventArgs e)
		{
		}
	}
}