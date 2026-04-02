using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MetroFramework.Forms;
using MetroFramework.Controls;
using MetroFramework.Drawing;
using System.Drawing;
using System.Windows.Forms;
namespace HotelSystem
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            usernameLabel = new MetroLabel();
            passwordLabel = new MetroLabel();
            signinButton = new MetroButton();
            passwordTextBox = new MetroTextBox();
            usernameTextBox = new MetroTextBox();
            LicenseCallButton = new MetroButton();
            //SuspendLayout();
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.BackColor = SystemColors.ActiveCaptionText;
            usernameLabel.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            usernameLabel.ForeColor = Color.Black;
            usernameLabel.Location = new Point(217, 146);
            usernameLabel.Margin = new Padding(4, 0, 4, 0);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(75, 20);
            usernameLabel.Style = MetroFramework.MetroColorStyle.Blue;
            usernameLabel.TabIndex = 3;
            usernameLabel.Text = "Username";
            usernameLabel.Theme = MetroFramework.MetroThemeStyle.Light;
            usernameLabel.Visible = true;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            passwordLabel.Location = new Point(216, 235);
            passwordLabel.Margin = new Padding(4, 0, 4, 0);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(70, 20);
            passwordLabel.Style = MetroFramework.MetroColorStyle.Blue;
            passwordLabel.TabIndex = 5;
            passwordLabel.Text = "Password";
            passwordLabel.Theme = MetroFramework.MetroThemeStyle.Light;
            passwordLabel.Visible = true;
            // 
            // signinButton
            // 
            signinButton.Location = new Point(220, 358);
            signinButton.Margin = new Padding(4, 5, 4, 5);
            signinButton.Name = "signinButton";
            signinButton.Size = new Size(271, 46);
            signinButton.Style = MetroFramework.MetroColorStyle.Green;
            signinButton.TabIndex = 6;
            signinButton.Text = "Sign in";
            signinButton.Theme = MetroFramework.MetroThemeStyle.Light;
            signinButton.Click += signinButton_Click;
            // 
            // passwordTextBox
            // 
            passwordTextBox.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            passwordTextBox.Location = new Point(219, 269);
            passwordTextBox.Margin = new Padding(4, 5, 4, 5);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PasswordChar = '*';
            //passwordTextBox.PromptText = "Password";
            passwordTextBox.Size = new Size(272, 45);
            passwordTextBox.TabIndex = 2;
            passwordTextBox.UseStyleColors = true;
            // 
            // usernameTextBox
            // 
            usernameTextBox.BackColor = Color.FromArgb(225, 225, 225);
            usernameTextBox.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            usernameTextBox.Location = new Point(219, 185);
            usernameTextBox.Margin = new Padding(4, 5, 4, 5);
            usernameTextBox.Name = "usernameTextBox";
            //usernameTextBox.PromptText = "Username";
            usernameTextBox.Size = new Size(272, 45);
            usernameTextBox.Style = MetroFramework.MetroColorStyle.Blue;
            usernameTextBox.TabIndex = 0;
            usernameTextBox.Theme = MetroFramework.MetroThemeStyle.Light;
            usernameTextBox.UseStyleColors = true;
            // 
            // LicenseCallButton
            // 
            LicenseCallButton.Location = new Point(624, 545);
            LicenseCallButton.Margin = new Padding(4, 5, 4, 5);
            LicenseCallButton.Name = "LicenseCallButton";
            LicenseCallButton.Size = new Size(64, 35);
            LicenseCallButton.TabIndex = 7;
            LicenseCallButton.Text = "License";
            LicenseCallButton.Click += LicenseCallButton_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 580);
            Controls.Add(LicenseCallButton);
            Controls.Add(passwordTextBox);
            Controls.Add(passwordLabel);
            Controls.Add(usernameLabel);
            Controls.Add(signinButton);
            Controls.Add(usernameTextBox);
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "Login";
            Text = "Login";
            FormClosing += login_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MetroFramework.Controls.MetroTextBox usernameTextBox;
        private MetroFramework.Controls.MetroButton signinButton;
        private MetroFramework.Controls.MetroLabel usernameLabel;
        private MetroFramework.Controls.MetroLabel passwordLabel;
        private MetroFramework.Controls.MetroTextBox passwordTextBox;
        private MetroFramework.Controls.MetroButton LicenseCallButton;
    }
}