using DVLD.Business;
using DVLD.Classes;
using DVLD.GLobal_Classes;
using DVLD.License.Local_License;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.License.Detain_License
{
    public partial class frmDetainLicneseApplication : Form
    {
        private int _LicenseID = -1;
        private int _DetainID = -1;
        private int _PersonID = -1;
        public frmDetainLicneseApplication()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmDetainLicneseApplication_Load(object sender, EventArgs e)
        {
            btnDetain.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            ctrlLocalDrivingLicenseApplicationWithFilter1.FilterEnabled(true);

            ctrlLocalDrivingLicenseApplicationWithFilter1.OnLicenseSearchCompleted
            += ctrlLocalDrivingLicenseApplicationWithFilter1_OnLicenseSearchCompleted;

            lblDetainDate.Text = clsFormat.GetDateString(DateTime.Now);
            lblLicenseID.Text = "???";
            lblCreatedByUser.Text = clsGlobalInfo.CurrentUser.UserName;
        }

        private void ctrlLocalDrivingLicenseApplicationWithFilter1_OnLicenseSearchCompleted(int LicenseID)
        {

            btnDetain.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            lblLicenseID.Text = "[???]";

            _LicenseID = -1;
            _PersonID = -1;

            if (LicenseID == -1)
                return;

            clsLicense license = clsLicense.Find(LicenseID);

            if (license == null)
                return;

            if (license.IsDetained)
            {
                MessageBox.Show("This License Is Detained , You Can't Detain It Again", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LicenseID = LicenseID;
            _PersonID = license.DriverInfo.PersonID;

            lblLicenseID.Text = _LicenseID.ToString();

            btnDetain.Enabled = true;
            llShowLicenseHistory.Enabled = true;

        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Detain the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense DetainedLicense = clsLicense.Find(_LicenseID);

            if (DetainedLicense == null)
            {
                MessageBox.Show("License Not Found!");
                return;
            }

            if (!DetainedLicense.IsActive)
            {
                MessageBox.Show("This License Is Not Active!");
                return;
            }

            if (DetainedLicense.IsDetained)
            {
                MessageBox.Show("This License Is Detained , You Can't Detain It Again", "Not Allowed", MessageBoxButtons.OK , MessageBoxIcon.Error);
                return;
            }

            if (!float.TryParse(txtFineFees.Text, out float FineFees) || FineFees <= 0)
            {
                errorProvider1.SetError(txtFineFees, "Please enter valid Fine Fees!");
                txtFineFees.Focus();
                return;
            }

            errorProvider1.SetError(txtFineFees, null);


            _DetainID = DetainedLicense.Detain(Convert.ToSingle(txtFineFees.Text), clsGlobalInfo.CurrentUser.UserID);
            if (_DetainID == -1 )
            {
                MessageBox.Show("Faild to Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblDetainID.Text = _DetainID.ToString();
            MessageBox.Show("License Detained Successfully with ID=" + _DetainID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnDetain.Enabled = false;
            ctrlLocalDrivingLicenseApplicationWithFilter1.FilterEnabled(false);
            txtFineFees.Enabled = false;
            llShowLicenseInfo.Enabled = true;
        }

        private void txtFineFees_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(txtFineFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Fees cannot be empty!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtFineFees, null);

            }
            ;


            if (!clsValidation.IsNumberOnly(txtFineFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Invalid Number.");
            }
            else
            {
                errorProvider1.SetError(txtFineFees, null);
            }
            ;
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(_PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_LicenseID);
            frm.ShowDialog();
        }
    }
}
