using DVLD.Classes;
using DVLD.Properties;
using DVLD.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using DVLD.Controls;
using DVLD.GLobal_Classes;

namespace DVLD.License
{
    public partial class ctrlInternationalLicenseInfo : UserControl
    {
        public ctrlInternationalLicenseInfo()
        {
            InitializeComponent();
        }
        private clsInternationalDrivingLicense _InternationalLicense;
        private int _InternationalLicenseID;

        public int InternationalLicenseID
        {
            get { return _InternationalLicenseID; }
        }
        public clsInternationalDrivingLicense SelectedLicenseInfo
        { get { return _InternationalLicense; } }

        private void _LoadPersonImage()
        {
            if (_InternationalLicense.DriverInfo.PersonInfo._Gender == 0)
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image = Resources.Female_512;

            string RelativePath = _InternationalLicense.DriverInfo.PersonInfo._ImagePath;

            if (!string.IsNullOrEmpty(RelativePath))
            {
                string ImagePath = Path.Combine(clsUtil.ImagesFolder, RelativePath);

                if (File.Exists(ImagePath))
                    pbPersonImage.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: " + ImagePath,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadInfo(int InternationalLicenseID )
        {
            _InternationalLicenseID = InternationalLicenseID;
            _InternationalLicense = clsInternationalDrivingLicense.Find(_InternationalLicenseID);
            if (_InternationalLicense == null)
            {
                MessageBox.Show("Could not find Internationa License ID = " + _InternationalLicenseID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _InternationalLicenseID = -1;
               
                return;
            }

            lblInternationalLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            lblApplicationID.Text = _InternationalLicense.ApplicationID.ToString();
            lblIsActive.Text = _InternationalLicense.IsActive ? "Yes" : "No";
            lblLocalLicenseID.Text = _InternationalLicense.IssuedUsingLocalLicenseID.ToString();
            lblFullName.Text = _InternationalLicense.DriverInfo.PersonInfo.FullName;
            lblNationalNo.Text = _InternationalLicense.DriverInfo.PersonInfo._NationalNo;
            lblGendor.Text = _InternationalLicense.DriverInfo.PersonInfo._Gender == 0 ? "Male" : "Female";
            lblDateOfBirth.Text = clsFormat.GetDateString(_InternationalLicense.DriverInfo.PersonInfo._DateOfBirth);

            lblDriverID.Text = _InternationalLicense.DriverID.ToString();
            lblIssueDate.Text = clsFormat.GetDateString(_InternationalLicense.IssueDate);
            lblExpirationDate.Text = clsFormat.GetDateString(_InternationalLicense.ExpirationDate);

            _LoadPersonImage();


        }

    }
}
