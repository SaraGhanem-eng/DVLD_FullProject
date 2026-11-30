using DVLD.Business;
using DVLD.Classes;
using DVLD.GLobal_Classes;
using DVLD.License;
using DVLD.License.Local_License;
using DVLD.License.Local_License.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Applications
{
    public partial class frmIssueInternationalDrivingLicense : Form
    {
        public frmIssueInternationalDrivingLicense()
        {
            InitializeComponent();
        }

        private int _LocalLicenseID;
        private int _InternationalApplicationID;
        private int _InternationalLicenseID;

        private int _DriverID;
        private int _PersonID;
        private void frmIssueInternationalDrivingLicense_Load(object sender, EventArgs e)
        {
            btnIssue.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            ctrlLocalDrivingLicenseApplicationWithFilter1.FilterEnabled(true);

            ctrlLocalDrivingLicenseApplicationWithFilter1.OnLicenseSearchCompleted
            += ctrlLocalDrivingLicenseApplicationWithFilter1_OnLicenseSearchCompleted;

            lblApplicationDate.Text = clsFormat.GetDateString(DateTime.Now);
            lblIssueDate.Text = lblApplicationDate.Text;
            lblExpirationDate.Text = clsFormat.GetDateString(DateTime.Now.AddYears(1));//add one year.
            lblFees.Text = clsApplicationTypes.Find((int)clsApplicationTypes.enApplicationType.NewInternationalLicense).Fees.ToString();
            lblCreatedByUser.Text = clsGlobalInfo.CurrentUser.UserName;
        }

        private void ctrlLocalDrivingLicenseApplicationWithFilter1_OnLicenseSearchCompleted(int LicenseID)
        {

            btnIssue.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            lblLocalLicenseID.Text = "[???]";

            _LocalLicenseID = -1;
            _DriverID = -1;
            _PersonID = -1;

            if (LicenseID == -1)
                return;

            clsLicense license = clsLicense.Find(LicenseID);

            if (license == null)
                return;

            if (!license.IsActive || license.IsLicenseExpired())
            {
                MessageBox.Show("This license is not active or has expired." , "Not Allowed !" , MessageBoxButtons.OK , MessageBoxIcon.Stop);
                return;
            }

            if (license.IsDetained)
            {
                MessageBox.Show("This license is Detained !" , "Not Allowed !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (license.LicenseClass != 3)
            {
                MessageBox.Show("This license is not of class 3. Choose another one.", "Not Allowed !", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (clsInternationalDrivingLicense.GetActiveInternationalLicenseIDByDriverID(license.DriverID) != -1)
            {
                MessageBox.Show("This driver already has an active international license.", "Not Allowed ! "
                    , MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LocalLicenseID = LicenseID;
            _DriverID = license.DriverID;
            _PersonID = license.DriverInfo.PersonID;

            lblLocalLicenseID.Text = _LocalLicenseID.ToString();

            btnIssue.Enabled = true;
            llShowLicenseHistory.Enabled = true;
        }
        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (clsInternationalDrivingLicense.GetActiveInternationalLicenseIDByDriverID(_DriverID) != -1)
            {
                MessageBox.Show("This driver already has an active international license.", "Not Allowed ! "
                    , MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to issue the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }


            clsApplication Application = new clsApplication();
            Application.ApplicationTypeID =(int)clsApplicationTypes.enApplicationType.NewInternationalLicense;
            Application.ApplicantPersonID = _PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.LastStatusDate = DateTime.Now;
            Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            Application.PaidFees = clsApplicationTypes.Find((int)clsApplicationTypes.enApplicationType.NewInternationalLicense).Fees;
            Application.CreatedByUserID = clsGlobalInfo.CurrentUser.UserID;

            if (!Application.SaveBase())
            {
                MessageBox.Show("Save Process Is Not Completed ! ");
                return;
            }
            _InternationalApplicationID = Application.ApplicationID;

            clsInternationalDrivingLicense InternationalLicense = new clsInternationalDrivingLicense();

            InternationalLicense.ApplicationID = _InternationalApplicationID;
            InternationalLicense.IssuedUsingLocalLicenseID = _LocalLicenseID;
            InternationalLicense.DriverID = _DriverID;
            InternationalLicense.CreatedByUserID = clsGlobalInfo.CurrentUser.UserID;
            InternationalLicense.IssueDate = DateTime.Now;
            InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            InternationalLicense.IsActive = true;

            if (!InternationalLicense.Save())
            {
                MessageBox.Show(" Save Failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error) ;
                return;
            }
            else
            {
                _InternationalLicenseID = InternationalLicense.InternationalLicenseID;


                MessageBox.Show("License Issued Successfully", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information) ;
            }
            btnIssue.Enabled = false;
            ctrlLocalDrivingLicenseApplicationWithFilter1.FilterEnabled(false);
            lblApplicationID.Text = _InternationalApplicationID.ToString();
            lblInternationalLicenseID.Text = _InternationalLicenseID.ToString();
            llShowLicenseInfo.Enabled = true;


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(_PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(_InternationalLicenseID);
            frm.ShowDialog();
        }

        private void ctrlLocalDrivingLicenseApplicationWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
