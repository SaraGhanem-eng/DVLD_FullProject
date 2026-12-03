using DVLD.Business;
using DVLD.Classes;
using DVLD.GLobal_Classes;
using DVLD.License;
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
using static DVLD.Business.clsLicense;

namespace DVLD.Applications.Renew_License
{
    public partial class frmRenewDrivingLicense : Form
    {
        public frmRenewDrivingLicense()
        {
            InitializeComponent();
        }

        private int _OldLicenseID;
        private int _NewlLicenseID;

        private int _PersonID;
        private void frmRenewDrivingLicense_Load(object sender, EventArgs e)
        {
            btnRenew.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            ctrlLocalDrivingLicenseApplicationWithFilter1.FilterEnabled(true);

            ctrlLocalDrivingLicenseApplicationWithFilter1.OnLicenseSearchCompleted
            += ctrlLocalDrivingLicenseApplicationWithFilter1_OnLicenseSearchCompleted;

            lblApplicationDate.Text = clsFormat.GetDateString(DateTime.Now);
            lblIssueDate.Text = lblApplicationDate.Text;

            lblExpirationDate.Text = "???";
            lblApplicationFees.Text = clsApplicationTypes.Find((int)clsApplicationTypes.enApplicationType.RenewDrivingLicense).Fees.ToString();
            lblCreatedByUser.Text = clsGlobalInfo.CurrentUser.UserName;
        }

        private void ctrlLocalDrivingLicenseApplicationWithFilter1_OnLicenseSearchCompleted(int LicenseID)
        {

            btnRenew.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            lblOldLicenseID.Text = "[???]";

            _OldLicenseID = -1;
            _PersonID = -1;

            if (LicenseID == -1)
                return;

            clsLicense Oldlicense = clsLicense.Find(LicenseID);

            if (Oldlicense == null)
                return;

            string ExpireDate = clsFormat.GetDateString(Oldlicense.ExpirationDate);

            if (!Oldlicense.IsLicenseExpired())
            {
                MessageBox.Show("Selected Lecense Is Not Yet Expired , It Will Expier On \n " + ExpireDate , "Not Allowed !", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (!Oldlicense.IsActive)
            {
                MessageBox.Show("This License Is Not Active , You Can't Renew It ", "Not Allowed !", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            _OldLicenseID = LicenseID;
            _PersonID = Oldlicense.DriverInfo.PersonID;

            lblOldLicenseID.Text = _OldLicenseID.ToString();

            btnRenew.Enabled = true;
            llShowLicenseHistory.Enabled = true;

            int DefaultValidityLength = Oldlicense.LicenseClassIfo.DefaultValidityLength;
            lblExpirationDate.Text = clsFormat.GetDateString(Oldlicense.ExpirationDate);
            lblIssueDate.Text = clsFormat.GetDateString(Oldlicense.IssueDate);
            lblLicenseFees.Text = Oldlicense.LicenseClassIfo.ClassFees.ToString();
            lblTotalFees.Text = (Convert.ToSingle(lblApplicationFees.Text) + Convert.ToSingle(lblLicenseFees.Text)).ToString();
            txtNotes.Text = Oldlicense.Notes;
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            clsLicense OldLicense = clsLicense.Find(_OldLicenseID);
            clsLicense NewLicense = OldLicense.RenewLicense(txtNotes.Text, clsGlobalInfo.CurrentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Faild to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            lblApplicationID.Text = NewLicense.ApplicationID.ToString();
            _NewlLicenseID = NewLicense.LicenseID;
            lblRenewedLicenseID.Text = _NewlLicenseID.ToString();
            MessageBox.Show("Licensed Renewed Successfully with ID = " + _NewlLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRenew.Enabled = false;
            ctrlLocalDrivingLicenseApplicationWithFilter1.FilterEnabled(false) ;

            llShowLicenseInfo.Enabled = true;


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewlLicenseID);
            frm.ShowDialog();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(_PersonID);
            frm.ShowDialog();
        }

        private void ctrlLocalDrivingLicenseApplicationWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
