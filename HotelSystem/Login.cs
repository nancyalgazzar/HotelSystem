using Hotel_Manager;
using HotelSystem.Entities;
using HotelSystem.Managers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HotelSystem
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            this.CenterToScreen();
        }
        UsersManager usersManager = new UsersManager();
        public async void signinButton_Click(object sender, EventArgs e)
        {
            if (passwordTextBox.Text.Trim().Length > 0 && usernameTextBox.Text.Trim().Length > 0) // any validations neede to be added
            {
                if (await usersManager.CheckKitchenCradentials(usernameTextBox.Text, passwordTextBox.Text))
                {
                    Kitchen kitchen = new Kitchen();
                    kitchen.Show();
                }
                else if ( await usersManager.CheckCradentials(usernameTextBox.Text, passwordTextBox.Text))
                {
                    Frontend frontend = new Frontend();
                    frontend.Show();

                }
                else
                {
                    MessageBox.Show("Error: Cradentials Please Try Again");
                    usernameTextBox.Clear();
                    passwordTextBox.Clear();
                }
            }
        }
      
        public void LicenseCallButton_Click(object sender, EventArgs e)
        {
            License open_license = new License();
            open_license.ShowDialog();
        }
        public void login_FormClosing(object sender, EventArgs e)
        {
            usersManager.Dispose();
        }

    }
}
