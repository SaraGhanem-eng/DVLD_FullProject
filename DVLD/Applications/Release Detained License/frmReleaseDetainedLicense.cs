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

namespace DVLD.Applications.Release_Detained_License
{
    public partial class frmReleaseDetainedLicense : Form
    {
        private int _LicenseID = -1;
        private int _PersonID = -1;

        private int _DetainID = -1;
        public frmReleaseDetainedLicense()
        {
            InitializeComponent();
        }

        public frmReleaseDetainedLicense(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;


        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmReleaseDetainedLicense_Load(object sender, EventArgs e)
        {
            btnRelease.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;

            lblApplicationFees.Text = clsApplicationTypes
                .Find((int)clsApplicationTypes.enApplicationType.ReleaseDetainedDrivingLicsense)
                .Fees.ToString();

            lblLicenseID.Text = "???";
            lblCreatedByUser.Text = clsGlobalInfo.CurrentUser.UserName;

            ctrlLocalDrivingLicenseApplicationWithFilter1.OnLicenseSearchCompleted
                += ctrlLocalDrivingLicenseApplicationWithFilter1_OnLicenseSearchCompleted;

            if (_LicenseID != -1)
            {
                ctrlLocalDrivingLicenseApplicationWithFilter1.FilterEnabled(false);

                ctrlLocalDrivingLicenseApplicationWithFilter1.LoadLicenseInfo(_LicenseID);
            }
        }

        private void ctrlLocalDrivingLicenseApplicationWithFilter1_OnLicenseSearchCompleted(int LicenseID)
        {

            btnRelease.Enabled = false;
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

            if (!license.IsDetained)
            {
                MessageBox.Show("This License Is Not Detained , You Can't Release It", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LicenseID = LicenseID;
            _PersonID = license.DriverInfo.PersonID;

            lblLicenseID.Text = _LicenseID.ToString();

            btnRelease.Enabled = true;
            llShowLicenseHistory.Enabled = true;

            clsDetainedLicense DetainInfo = clsDetainedLicense.FindByLicenseID(_LicenseID);
            
            if (DetainInfo == null )
            {
                return;
            }
            _DetainID = DetainInfo.DetainID;

            lblDetainID.Text = _DetainID.ToString();
            lblDetainDate.Text = clsFormat.GetDateString(DetainInfo.DetainDate);
            lblFineFees.Text = DetainInfo.FineFees.ToString();
            lblTotalFees.Text = (Convert.ToSingle(lblApplicationFees.Text) + Convert.ToSingle(lblFineFees.Text)).ToString();

            btnRelease.Enabled = true;
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to release this detained  license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            int ApplicationID = -1;

            bool IsReleased = ctrlLocalDrivingLicenseApplicationWithFilter1.SelectedLicenseInfo.ReleaseDetainedLicense(clsGlobalInfo.CurrentUser.UserID, ref ApplicationID); ;

            if (!IsReleased)
            {
                MessageBox.Show("Faild to to release the Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblApplicationID.Text = ApplicationID.ToString();
            MessageBox.Show("Detained License released Successfully ", "Detained License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRelease.Enabled = false;
            ctrlLocalDrivingLicenseApplicationWithFilter1.FilterEnabled(false);
            llShowLicenseInfo.Enabled = true;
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
