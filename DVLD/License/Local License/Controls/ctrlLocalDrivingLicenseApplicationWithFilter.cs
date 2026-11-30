using DVLD.Business;
using DVLD.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.License.Local_License.Controls
{
    public partial class ctrlLocalDrivingLicenseApplicationWithFilter : UserControl
    {
        private int _LicenseID;

        private clsLicense _LicenseInfo;

        public clsLicense SelectedLicenseInfo
        {
            get { return _LicenseInfo; }
        }
        public event Action<int> OnLicenseSearchCompleted;
        public ctrlLocalDrivingLicenseApplicationWithFilter()
        {
            InitializeComponent();
        }
        public void LoadLicenseInfo(int LicenseID)
        {
            gbFilterLicense.Enabled = false;

            clsLicense license = clsLicense.Find(LicenseID);

            if (license == null)
            {
                _LicenseID = -1;
                OnLicenseSearchCompleted?.Invoke(_LicenseID);
                return;
            }

            txtFilter.Text = LicenseID.ToString();

            ctrlShowLocalDrivingLicense1.LoadInfo(LicenseID);

            _LicenseID = LicenseID;
            _LicenseInfo = license;

            OnLicenseSearchCompleted?.Invoke(_LicenseID);
        }

        private void ctrlLocalDrivingLicenseApplicationWithFilter_Load(object sender, EventArgs e)
        {
            txtFilter.Clear();
            txtFilter.Focus();
        }
       
        public void FilterEnabled(bool isEnabled)
        {
            gbFilterLicense.Enabled = isEnabled;
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {

                btnSearch.PerformClick();
            }

            if (char.IsControl(e.KeyChar))
                return;
            e.Handled = !clsValidation.IsNumber(e.KeyChar);
        }

        private void txtFilter_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilter.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilter, "This field is required!");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(txtFilter, null);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilter.Text))
                return;

            _LicenseID = Convert.ToInt32(txtFilter.Text);
            clsLicense license = clsLicense.Find(_LicenseID);

            if (license != null)
            {
                ctrlShowLocalDrivingLicense1.LoadInfo(_LicenseID);
                _LicenseInfo = license;
                // fire the event with this License ID 
            }
            else
            {
                MessageBox.Show("License With ID " + _LicenseID + " is Not Exist", "Error ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                _LicenseID = -1;
                _LicenseInfo = null;
                // fire the event with ID = -1 indecate to unfound License
            }
            OnLicenseSearchCompleted?.Invoke(_LicenseID);
        }

    }
}
