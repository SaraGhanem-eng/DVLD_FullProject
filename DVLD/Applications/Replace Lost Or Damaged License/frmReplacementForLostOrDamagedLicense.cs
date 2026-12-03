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

namespace DVLD.Applications.Replace_Lost_Or_Damaged_License
{
    public partial class frmReplacementForLostOrDamagedLicense : Form
    {
        private int _OldLicenseID = -1;
        private int _ReplacedlLicenseID = -1 ;
        private int _PersonID = -1;
        public frmReplacementForLostOrDamagedLicense()
        {
            InitializeComponent();
        }


        private enIssueReason _GetIssueReason()
        {

            if (rbDamagedLicense.Checked)

                return enIssueReason.DamagedReplacement;
            else 
                return enIssueReason.LostReplacement;

        }
      
        private void SetReplacementReasont ()
        {
            if (rbLostLicense.Checked)
            {
                lblApplicationFees.Text = clsApplicationTypes.Find((int)clsApplicationTypes.enApplicationType.ReplaceLostDrivingLicense).Fees.ToString();
                this.Text = "Replace Lost Driving License";
                lblTitle.Text = "Replace Lost License";
            }
            else
            {
                lblApplicationFees.Text = clsApplicationTypes.Find((int)clsApplicationTypes.enApplicationType.ReplaceDamagedDrivingLicense).Fees.ToString();
                this.Text = "Replace Damaged Driving License ";
                lblTitle.Text = "Replace Damaged License ";
            }
        }
        private void frmReplacementForLostOrDamagedLicense_Load(object sender, EventArgs e)
        {
            SetReplacementReasont();

            btnIssueReplacement.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            ctrlLocalDrivingLicenseApplicationWithFilter1.FilterEnabled(true);

            ctrlLocalDrivingLicenseApplicationWithFilter1.OnLicenseSearchCompleted
            += ctrlLocalDrivingLicenseApplicationWithFilter1_OnLicenseSearchCompleted;

            lblApplicationDate.Text = clsFormat.GetDateString(DateTime.Now);
            lblOldLicenseID.Text = "???";
            lblApplicationFees.Text = clsApplicationTypes.Find((int)clsApplicationTypes.enApplicationType.ReplaceDamagedDrivingLicense).Fees.ToString();
            lblCreatedByUser.Text = clsGlobalInfo.CurrentUser.UserName;
        }

        private void ctrlLocalDrivingLicenseApplicationWithFilter1_OnLicenseSearchCompleted(int LicenseID)
        {

            btnIssueReplacement.Enabled = false;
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

            if (!Oldlicense.IsActive)
            {
                MessageBox.Show("This License Is Not Active , You Can't Replace It ", "Not Allowed !", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            _OldLicenseID = LicenseID;
            _PersonID = Oldlicense.DriverInfo.PersonID;

            lblOldLicenseID.Text = _OldLicenseID.ToString();

            btnIssueReplacement.Enabled = true;
            llShowLicenseHistory.Enabled = true;

        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            SetReplacementReasont();
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Replace the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense =
            ctrlLocalDrivingLicenseApplicationWithFilter1.SelectedLicenseInfo.Replace(_GetIssueReason(),
            clsGlobalInfo.CurrentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show(
                    "Failed to Replace the License",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            clsLicense OldLicense =
                ctrlLocalDrivingLicenseApplicationWithFilter1.SelectedLicenseInfo;

            if (OldLicense == null)
            {
                MessageBox.Show("No License Selected!");
                return;
            }

            lblApplicationID.Text = NewLicense.ApplicationID.ToString();
           _ReplacedlLicenseID = NewLicense.LicenseID;

            
            lblRreplacedLicenseID.Text = _ReplacedlLicenseID.ToString();
            MessageBox.Show("Licensed Replaced Successfully with ID = " + _ReplacedlLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnIssueReplacement.Enabled = false;
            gbReplacementFor.Enabled = false;
            ctrlLocalDrivingLicenseApplicationWithFilter1.FilterEnabled(false); 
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
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_ReplacedlLicenseID);
            frm.ShowDialog();
        }
    }
}
