using HotelSystem.Entities;

namespace Hotel_Manager
{
    partial class Frontend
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frontend));
            resPanel = new MetroFramework.Controls.MetroTabControl();
            reservationPage = new MetroFramework.Controls.MetroTabPage();
            rightMPanel = new MetroFramework.Controls.MetroPanel();
            DropDownReservations = new MetroFramework.Controls.MetroComboBox();
            newButton = new MetroFramework.Controls.MetroButton();
            deleteButton = new MetroFramework.Controls.MetroButton();
            editButton = new MetroFramework.Controls.MetroButton();
            updateButton = new MetroFramework.Controls.MetroButton();
            middlePanel = new MetroFramework.Controls.MetroPanel();
            smsCheckBox = new MetroFramework.Controls.MetroCheckBox();
            foodSupplyCheckBox = new MetroFramework.Controls.MetroCheckBox();
            checkinCheckBox = new MetroFramework.Controls.MetroCheckBox();
            foodMenuButton = new MetroFramework.Controls.MetroButton();
            qtGuestComboBox = new MetroFramework.Controls.MetroComboBox();
            finalizeButton = new MetroFramework.Controls.MetroButton();
            metroLabel12 = new MetroFramework.Controls.MetroLabel();
            submitButton = new MetroFramework.Controls.MetroButton();
            depDatePicker = new DateTimePicker();
            roomNComboBox = new MetroFramework.Controls.MetroComboBox();
            floorComboBox = new MetroFramework.Controls.MetroComboBox();
            entryDatePicker = new DateTimePicker();
            entryLabel = new MetroFramework.Controls.MetroLabel();
            roomTypeComboBox = new MetroFramework.Controls.MetroComboBox();
            choiceLabel = new MetroFramework.Controls.MetroLabel();
            leftMPanel = new MetroFramework.Controls.MetroPanel();
            BirthDayDate = new DateTimePicker();
            emailLabel = new MetroFramework.Controls.MetroLabel();
            nameLabel = new MetroFramework.Controls.MetroLabel();
            emailTextBox = new MetroFramework.Controls.MetroTextBox();
            genderComboBox = new MetroFramework.Controls.MetroComboBox();
            birthdayLabel = new MetroFramework.Controls.MetroLabel();
            phoneNumberLabel = new MetroFramework.Controls.MetroLabel();
            firstNameTextBox = new MetroFramework.Controls.MetroTextBox();
            genderLabel = new MetroFramework.Controls.MetroLabel();
            zipComboBox = new MetroFramework.Controls.MetroTextBox();
            phoneNumberTextBox = new MetroFramework.Controls.MetroTextBox();
            stateComboBox = new MetroFramework.Controls.MetroComboBox();
            lastNameTextBox = new MetroFramework.Controls.MetroTextBox();
            cityTextBox = new MetroFramework.Controls.MetroTextBox();
            metroLabel6 = new MetroFramework.Controls.MetroLabel();
            aptTextBox = new MetroFramework.Controls.MetroTextBox();
            addLabel = new MetroFramework.Controls.MetroTextBox();
            searchPage = new MetroFramework.Controls.MetroTabPage();
            searchDataGridView = new DataGridView();
            searchButton = new MetroFramework.Controls.MetroButton();
            searchTextBox = new MetroFramework.Controls.MetroTextBox();
            metroTabPage2 = new MetroFramework.Controls.MetroTabPage();
            resTotalDataGridView = new DataGridView();
            roomPage = new MetroFramework.Controls.MetroTabPage();
            metroLabel13 = new MetroFramework.Controls.MetroLabel();
            metroLabel11 = new MetroFramework.Controls.MetroLabel();
            reservedLabel = new MetroFramework.Controls.MetroLabel();
            roomReservedListBox = new ListBox();
            roomOccupiedListBox = new ListBox();
            occupiedLabel = new MetroFramework.Controls.MetroLabel();
            resPanel.SuspendLayout();
            reservationPage.SuspendLayout();
            rightMPanel.SuspendLayout();
            middlePanel.SuspendLayout();
            leftMPanel.SuspendLayout();
            searchPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)searchDataGridView).BeginInit();
            metroTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)resTotalDataGridView).BeginInit();
            roomPage.SuspendLayout();
            SuspendLayout();
            // 
            // resPanel
            // 
            resPanel.Controls.Add(reservationPage);
            resPanel.Controls.Add(searchPage);
            resPanel.Controls.Add(metroTabPage2);
            resPanel.Controls.Add(roomPage);
            resPanel.Location = new Point(11, 91);
            resPanel.Margin = new Padding(4, 5, 4, 5);
            resPanel.Name = "resPanel";
            resPanel.Padding = new Point(6, 8);
            resPanel.SelectedIndex = 0;
            resPanel.Size = new Size(1312, 741);
            resPanel.Style = MetroFramework.MetroColorStyle.Green;
            resPanel.TabIndex = 0;
            resPanel.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // reservationPage
            // 
            reservationPage.Controls.Add(rightMPanel);
            reservationPage.Controls.Add(middlePanel);
            reservationPage.Controls.Add(leftMPanel);
            reservationPage.HorizontalScrollbarBarColor = true;
            reservationPage.HorizontalScrollbarSize = 15;
            reservationPage.Location = new Point(4, 39);
            reservationPage.Margin = new Padding(4, 5, 4, 5);
            reservationPage.Name = "reservationPage";
            reservationPage.Size = new Size(1304, 698);
            reservationPage.Style = MetroFramework.MetroColorStyle.Green;
            reservationPage.TabIndex = 0;
            reservationPage.Text = "Reservation";
            reservationPage.Theme = MetroFramework.MetroThemeStyle.Light;
            reservationPage.VerticalScrollbarBarColor = true;
            reservationPage.VerticalScrollbarSize = 13;
            // 
            // rightMPanel
            // 
            rightMPanel.BackColor = Color.FromArgb(225, 225, 225);
            rightMPanel.BackgroundImageLayout = ImageLayout.None;
            rightMPanel.Controls.Add(DropDownReservations);
            rightMPanel.Controls.Add(newButton);
            rightMPanel.Controls.Add(deleteButton);
            rightMPanel.Controls.Add(editButton);
            rightMPanel.Controls.Add(updateButton);
            rightMPanel.HorizontalScrollbarBarColor = true;
            rightMPanel.HorizontalScrollbarHighlightOnWheel = false;
            rightMPanel.HorizontalScrollbarSize = 15;
            rightMPanel.Location = new Point(944, 21);
            rightMPanel.Margin = new Padding(4, 5, 4, 5);
            rightMPanel.Name = "rightMPanel";
            rightMPanel.Size = new Size(353, 648);
            rightMPanel.TabIndex = 34;
            rightMPanel.VerticalScrollbarBarColor = true;
            rightMPanel.VerticalScrollbarHighlightOnWheel = false;
            rightMPanel.VerticalScrollbarSize = 13;
            // 
            // DropDownReservations
            // 
            DropDownReservations.FlatStyle = FlatStyle.Popup;
            DropDownReservations.ForeColor = Color.Green;
            DropDownReservations.FormattingEnabled = true;
            DropDownReservations.ItemHeight = 24;
            DropDownReservations.Items.AddRange(new object[] { "[ID]    [NAME]    [PHONE NUMBER]" });
            DropDownReservations.Location = new Point(13, 46);
            DropDownReservations.Margin = new Padding(4, 5, 4, 5);
            DropDownReservations.Name = "DropDownReservations";
            DropDownReservations.Size = new Size(335, 30);
            DropDownReservations.TabIndex = 20;
            DropDownReservations.Visible = false;
            // 
            // newButton
            // 
            newButton.Location = new Point(13, 578);
            newButton.Margin = new Padding(4, 5, 4, 5);
            newButton.Name = "newButton";
            newButton.Size = new Size(327, 49);
            newButton.Style = MetroFramework.MetroColorStyle.Green;
            newButton.TabIndex = 22;
            newButton.Text = "New reservation";
            newButton.Click += newButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Highlight = true;
            deleteButton.Location = new Point(13, 442);
            deleteButton.Margin = new Padding(4, 5, 4, 5);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(327, 52);
            deleteButton.Style = MetroFramework.MetroColorStyle.Red;
            deleteButton.TabIndex = 23;
            deleteButton.Text = "Delete";
            deleteButton.Theme = MetroFramework.MetroThemeStyle.Dark;
            deleteButton.Visible = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // editButton
            // 
            editButton.Location = new Point(13, 515);
            editButton.Margin = new Padding(4, 5, 4, 5);
            editButton.Name = "editButton";
            editButton.Size = new Size(327, 49);
            editButton.Style = MetroFramework.MetroColorStyle.Green;
            editButton.TabIndex = 18;
            editButton.Text = "Edit existing Reservation";
            editButton.Click += editButton_Click;
            // 
            // updateButton
            // 
            updateButton.Enabled = false;
            updateButton.Highlight = true;
            updateButton.Location = new Point(13, 378);
            updateButton.Margin = new Padding(4, 5, 4, 5);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(327, 52);
            updateButton.Style = MetroFramework.MetroColorStyle.Green;
            updateButton.TabIndex = 19;
            updateButton.Text = "Update";
            updateButton.Theme = MetroFramework.MetroThemeStyle.Light;
            updateButton.Visible = false;
            updateButton.Click += updateButton_Click;
            // 
            // middlePanel
            // 
            middlePanel.BackColor = Color.FromArgb(225, 225, 225);
            middlePanel.BackgroundImageLayout = ImageLayout.None;
            middlePanel.Controls.Add(smsCheckBox);
            middlePanel.Controls.Add(foodSupplyCheckBox);
            middlePanel.Controls.Add(checkinCheckBox);
            middlePanel.Controls.Add(foodMenuButton);
            middlePanel.Controls.Add(qtGuestComboBox);
            middlePanel.Controls.Add(finalizeButton);
            middlePanel.Controls.Add(metroLabel12);
            middlePanel.Controls.Add(submitButton);
            middlePanel.Controls.Add(depDatePicker);
            middlePanel.Controls.Add(roomNComboBox);
            middlePanel.Controls.Add(floorComboBox);
            middlePanel.Controls.Add(entryDatePicker);
            middlePanel.Controls.Add(entryLabel);
            middlePanel.Controls.Add(roomTypeComboBox);
            middlePanel.Controls.Add(choiceLabel);
            middlePanel.HorizontalScrollbarBarColor = true;
            middlePanel.HorizontalScrollbarHighlightOnWheel = false;
            middlePanel.HorizontalScrollbarSize = 15;
            middlePanel.Location = new Point(473, 21);
            middlePanel.Margin = new Padding(4, 5, 4, 5);
            middlePanel.Name = "middlePanel";
            middlePanel.Size = new Size(460, 648);
            middlePanel.TabIndex = 16;
            middlePanel.VerticalScrollbarBarColor = true;
            middlePanel.VerticalScrollbarHighlightOnWheel = false;
            middlePanel.VerticalScrollbarSize = 13;
            // 
            // smsCheckBox
            // 
            smsCheckBox.AutoSize = true;
            smsCheckBox.BackColor = Color.Transparent;
            smsCheckBox.Location = new Point(140, 448);
            smsCheckBox.Margin = new Padding(4, 5, 4, 5);
            smsCheckBox.Name = "smsCheckBox";
            smsCheckBox.Size = new Size(86, 17);
            smsCheckBox.Style = MetroFramework.MetroColorStyle.Green;
            smsCheckBox.TabIndex = 35;
            smsCheckBox.Text = "Send sms?";
            smsCheckBox.UseVisualStyleBackColor = false;
            // 
            // foodSupplyCheckBox
            // 
            foodSupplyCheckBox.AutoSize = true;
            foodSupplyCheckBox.BackColor = Color.Transparent;
            foodSupplyCheckBox.Location = new Point(259, 446);
            foodSupplyCheckBox.Margin = new Padding(4, 5, 4, 5);
            foodSupplyCheckBox.Name = "foodSupplyCheckBox";
            foodSupplyCheckBox.Size = new Size(146, 17);
            foodSupplyCheckBox.Style = MetroFramework.MetroColorStyle.Green;
            foodSupplyCheckBox.TabIndex = 34;
            foodSupplyCheckBox.Text = "Food/Supply status ?";
            foodSupplyCheckBox.UseVisualStyleBackColor = false;
            foodSupplyCheckBox.CheckedChanged += foodSupplyCheckBox_CheckedChanged;
            // 
            // checkinCheckBox
            // 
            checkinCheckBox.AutoSize = true;
            checkinCheckBox.BackColor = Color.Transparent;
            checkinCheckBox.Location = new Point(21, 448);
            checkinCheckBox.Margin = new Padding(4, 5, 4, 5);
            checkinCheckBox.Name = "checkinCheckBox";
            checkinCheckBox.Size = new Size(82, 17);
            checkinCheckBox.Style = MetroFramework.MetroColorStyle.Green;
            checkinCheckBox.TabIndex = 33;
            checkinCheckBox.Text = "Check in ?";
            checkinCheckBox.UseVisualStyleBackColor = false;
            checkinCheckBox.CheckedChanged += checkinCheckBox_CheckedChanged;
            // 
            // foodMenuButton
            // 
            foodMenuButton.Location = new Point(21, 374);
            foodMenuButton.Margin = new Padding(4, 5, 4, 5);
            foodMenuButton.Name = "foodMenuButton";
            foodMenuButton.Size = new Size(419, 52);
            foodMenuButton.Style = MetroFramework.MetroColorStyle.Green;
            foodMenuButton.TabIndex = 23;
            foodMenuButton.Text = "Food and menu";
            foodMenuButton.Click += foodMenuButton_Click;
            // 
            // qtGuestComboBox
            // 
            qtGuestComboBox.FormattingEnabled = true;
            qtGuestComboBox.ItemHeight = 24;
            qtGuestComboBox.Location = new Point(21, 46);
            qtGuestComboBox.Margin = new Padding(4, 5, 4, 5);
            qtGuestComboBox.Items.AddRange(new object[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 });
            qtGuestComboBox.Name = "qtGuestComboBox";
            qtGuestComboBox.Size = new Size(200, 30);
            qtGuestComboBox.TabIndex = 25;
            // 
            // finalizeButton
            // 
            finalizeButton.Location = new Point(21, 519);
            finalizeButton.Margin = new Padding(4, 5, 4, 5);
            finalizeButton.Name = "finalizeButton";
            finalizeButton.Size = new Size(419, 48);
            finalizeButton.Style = MetroFramework.MetroColorStyle.Green;
            finalizeButton.TabIndex = 22;
            finalizeButton.Text = "Finalize bill";
            finalizeButton.Click += finalizeButton_Click;
            // 
            // metroLabel12
            // 
            metroLabel12.AutoSize = true;
            metroLabel12.BackColor = Color.Transparent;
            metroLabel12.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            metroLabel12.Location = new Point(21, 260);
            metroLabel12.Margin = new Padding(4, 0, 4, 0);
            metroLabel12.Name = "metroLabel12";
            metroLabel12.Size = new Size(120, 20);
            metroLabel12.TabIndex = 32;
            metroLabel12.Text = "Deperture [date]";
            // 
            // submitButton
            // 
            submitButton.Highlight = true;
            submitButton.Location = new Point(21, 572);
            submitButton.Margin = new Padding(4, 5, 4, 5);
            submitButton.Name = "submitButton";
            submitButton.Size = new Size(419, 55);
            submitButton.Style = MetroFramework.MetroColorStyle.Green;
            submitButton.TabIndex = 17;
            submitButton.Text = "Submit";
            submitButton.Theme = MetroFramework.MetroThemeStyle.Light;
            submitButton.Visible = false;
            submitButton.Click += submitButton_Click;
            // 
            // depDatePicker
            // 
            depDatePicker.CalendarFont = new Font("Microsoft Sans Serif", 8F, FontStyle.Underline, GraphicsUnit.Point, 0);
            //depDatePicker.CustomFormat = "MM-dd-yyyy";
            depDatePicker.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            depDatePicker.Format = DateTimePickerFormat.Custom;
            depDatePicker.Location = new Point(21, 294);
            depDatePicker.Margin = new Padding(4, 5, 4, 5);
            depDatePicker.Name = "depDatePicker";
            depDatePicker.Size = new Size(420, 30);
            depDatePicker.TabIndex = 31;
            // 
            // roomNComboBox
            // 
            roomNComboBox.FormattingEnabled = true;
            roomNComboBox.ItemHeight = 24;
            roomNComboBox.Items.AddRange(new object[] { "101", "102", "103", "104", "105", "106", "107", "108", "109", "110", "201", "202", "203", "204", "205", "206", "207", "208", "209", "210", "301", "302", "303", "304", "305", "306", "307", "308", "309", "310", "401", "402", "403", "404", "405", "406", "407", "408", "409", "410", "501", "502", "503", "504", "505", "506", "507", "508", "509", "510" });
            roomNComboBox.Location = new Point(231, 128);
            roomNComboBox.Margin = new Padding(4, 5, 4, 5);
            roomNComboBox.Name = "roomNComboBox";
            roomNComboBox.Size = new Size(211, 30);
            roomNComboBox.TabIndex = 24;
            // 
            // floorComboBox
            // 
            floorComboBox.FormattingEnabled = true;
            floorComboBox.ItemHeight = 24;
            floorComboBox.Location = new Point(21, 128);
            floorComboBox.Margin = new Padding(4, 5, 4, 5);
            floorComboBox.Name = "floorComboBox";
            floorComboBox.Size = new Size(200, 30);
            floorComboBox.TabIndex = 23;
            // 
            // entryDatePicker
            // 
            entryDatePicker.CalendarFont = new Font("Microsoft Sans Serif", 8F, FontStyle.Underline, GraphicsUnit.Point, 0);
            //entryDatePicker.CustomFormat = "MM-dd-yyyy";
            entryDatePicker.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            entryDatePicker.Format = DateTimePickerFormat.Custom;
            entryDatePicker.Location = new Point(21, 215);
            entryDatePicker.Margin = new Padding(4, 5, 4, 5);
            entryDatePicker.Name = "entryDatePicker";
            entryDatePicker.Size = new Size(417, 30);
            entryDatePicker.TabIndex = 26;
            entryDatePicker.Value = new DateTime(2014, 5, 11, 0, 0, 0, 0);
            // 
            // entryLabel
            // 
            entryLabel.AutoSize = true;
            entryLabel.BackColor = Color.Transparent;
            entryLabel.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            entryLabel.Location = new Point(21, 181);
            entryLabel.Margin = new Padding(4, 0, 4, 0);
            entryLabel.Name = "entryLabel";
            entryLabel.Size = new Size(86, 20);
            entryLabel.TabIndex = 30;
            entryLabel.Text = "Entry [date]";
            // 
            // roomTypeComboBox
            // 
            roomTypeComboBox.FormattingEnabled = true;
            roomTypeComboBox.ItemHeight = 24;
            roomTypeComboBox.Location = new Point(231, 45);
            roomTypeComboBox.Margin = new Padding(4, 5, 4, 5);
            roomTypeComboBox.Name = "roomTypeComboBox";
            roomTypeComboBox.Size = new Size(211, 30);
            roomTypeComboBox.TabIndex = 22;
            // 
            // choiceLabel
            // 
            choiceLabel.AutoSize = true;
            choiceLabel.BackColor = Color.Transparent;
            choiceLabel.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            choiceLabel.Location = new Point(21, 12);
            choiceLabel.Margin = new Padding(4, 0, 4, 0);
            choiceLabel.Name = "choiceLabel";
            choiceLabel.Size = new Size(91, 20);
            choiceLabel.TabIndex = 21;
            choiceLabel.Text = "Your choices";
            // 
            // leftMPanel
            // 
            leftMPanel.BackColor = Color.FromArgb(225, 225, 225);
            leftMPanel.BackgroundImageLayout = ImageLayout.None;
            leftMPanel.Controls.Add(BirthDayDate);
            leftMPanel.Controls.Add(emailLabel);
            leftMPanel.Controls.Add(nameLabel);
            leftMPanel.Controls.Add(emailTextBox);
            leftMPanel.Controls.Add(genderComboBox);
            leftMPanel.Controls.Add(birthdayLabel);
            leftMPanel.Controls.Add(phoneNumberLabel);
            leftMPanel.Controls.Add(firstNameTextBox);
            leftMPanel.Controls.Add(genderLabel);
            leftMPanel.Controls.Add(zipComboBox);
            leftMPanel.Controls.Add(phoneNumberTextBox);
            leftMPanel.Controls.Add(stateComboBox);
            leftMPanel.Controls.Add(lastNameTextBox);
            leftMPanel.Controls.Add(cityTextBox);
            leftMPanel.Controls.Add(metroLabel6);
            leftMPanel.Controls.Add(aptTextBox);
            leftMPanel.Controls.Add(addLabel);
            leftMPanel.HorizontalScrollbarBarColor = true;
            leftMPanel.HorizontalScrollbarHighlightOnWheel = false;
            leftMPanel.HorizontalScrollbarSize = 15;
            leftMPanel.Location = new Point(4, 22);
            leftMPanel.Margin = new Padding(4, 5, 4, 5);
            leftMPanel.Name = "leftMPanel";
            leftMPanel.Size = new Size(460, 648);
            leftMPanel.TabIndex = 4;
            leftMPanel.VerticalScrollbarBarColor = true;
            leftMPanel.VerticalScrollbarHighlightOnWheel = false;
            leftMPanel.VerticalScrollbarSize = 13;
            // 
            // BirthDayDate
            // 
            BirthDayDate.CalendarFont = new Font("Microsoft Sans Serif", 8F, FontStyle.Underline, GraphicsUnit.Point, 0);
            BirthDayDate.CustomFormat = "MM-dd-yyyy";
            BirthDayDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BirthDayDate.Format = DateTimePickerFormat.Custom;
            BirthDayDate.Location = new Point(20, 127);
            BirthDayDate.Margin = new Padding(4, 5, 4, 5);
            BirthDayDate.Name = "BirthDayDate";
            BirthDayDate.Size = new Size(417, 30);
            BirthDayDate.TabIndex = 36;
            BirthDayDate.Value = new DateTime(2014, 5, 11, 0, 0, 0, 0);
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.BackColor = Color.Transparent;
            emailLabel.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            emailLabel.Location = new Point(20, 346);
            emailLabel.Margin = new Padding(4, 0, 4, 0);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(140, 20);
            emailLabel.TabIndex = 15;
            emailLabel.Text = "Your e-mail address";
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.BackColor = Color.Transparent;
            nameLabel.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            nameLabel.Location = new Point(19, 11);
            nameLabel.Margin = new Padding(4, 0, 4, 0);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(49, 20);
            nameLabel.TabIndex = 4;
            nameLabel.Text = "Name";
            // 
            // emailTextBox
            // 
            emailTextBox.BackColor = Color.White;
            emailTextBox.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            emailTextBox.Location = new Point(20, 380);
            emailTextBox.Margin = new Padding(4, 5, 4, 5);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.PromptText = "first.last@example.com";
            emailTextBox.Size = new Size(421, 45);
            emailTextBox.Style = MetroFramework.MetroColorStyle.White;
            emailTextBox.TabIndex = 14;
            // 
            // genderComboBox
            // 
            genderComboBox.FormattingEnabled = true;
            genderComboBox.ItemHeight = 24;
            genderComboBox.Location = new Point(20, 215);
            genderComboBox.Margin = new Padding(4, 5, 4, 5);
            genderComboBox.Name = "genderComboBox";
            genderComboBox.Size = new Size(419, 30);
            genderComboBox.TabIndex = 11;
            // 
            // birthdayLabel
            // 
            birthdayLabel.AutoSize = true;
            birthdayLabel.BackColor = Color.Transparent;
            birthdayLabel.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            birthdayLabel.Location = new Point(16, 98);
            birthdayLabel.Margin = new Padding(4, 0, 4, 0);
            birthdayLabel.Name = "birthdayLabel";
            birthdayLabel.Size = new Size(64, 20);
            birthdayLabel.TabIndex = 5;
            birthdayLabel.Text = "Birthday";
            // 
            // phoneNumberLabel
            // 
            phoneNumberLabel.AutoSize = true;
            phoneNumberLabel.BackColor = Color.Transparent;
            phoneNumberLabel.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            phoneNumberLabel.Location = new Point(19, 262);
            phoneNumberLabel.Margin = new Padding(4, 0, 4, 0);
            phoneNumberLabel.Name = "phoneNumberLabel";
            phoneNumberLabel.Size = new Size(105, 20);
            phoneNumberLabel.TabIndex = 12;
            phoneNumberLabel.Text = "Phone number";
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.BackColor = Color.White;
            firstNameTextBox.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            firstNameTextBox.Location = new Point(20, 41);
            firstNameTextBox.Margin = new Padding(4, 5, 4, 5);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.PromptText = "First";
            firstNameTextBox.Size = new Size(207, 45);
            firstNameTextBox.Style = MetroFramework.MetroColorStyle.White;
            firstNameTextBox.TabIndex = 2;
            // 
            // genderLabel
            // 
            genderLabel.AutoSize = true;
            genderLabel.BackColor = Color.Transparent;
            genderLabel.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            genderLabel.Location = new Point(17, 181);
            genderLabel.Margin = new Padding(4, 0, 4, 0);
            genderLabel.Name = "genderLabel";
            genderLabel.Size = new Size(57, 20);
            genderLabel.TabIndex = 10;
            genderLabel.Text = "Gender";
            // 
            // zipComboBox
            // 
            zipComboBox.BackColor = Color.White;
            zipComboBox.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            zipComboBox.Location = new Point(229, 581);
            zipComboBox.Margin = new Padding(4, 5, 4, 5);
            zipComboBox.Name = "zipComboBox";
            zipComboBox.PromptText = "Zip code";
            zipComboBox.Size = new Size(212, 45);
            zipComboBox.Style = MetroFramework.MetroColorStyle.White;
            zipComboBox.TabIndex = 20;
            // 
            // phoneNumberTextBox
            // 
            phoneNumberTextBox.BackColor = Color.White;
            phoneNumberTextBox.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            phoneNumberTextBox.Location = new Point(19, 298);
            phoneNumberTextBox.Margin = new Padding(4, 5, 4, 5);
            phoneNumberTextBox.Name = "phoneNumberTextBox";
            phoneNumberTextBox.PromptText = "(999) 999-999";
            phoneNumberTextBox.Size = new Size(421, 45);
            phoneNumberTextBox.Style = MetroFramework.MetroColorStyle.White;
            phoneNumberTextBox.TabIndex = 13;
            phoneNumberTextBox.Leave += phoneNumberTextBox_Leave;
            // 
            // stateComboBox
            // 
            stateComboBox.FormattingEnabled = true;
            stateComboBox.ItemHeight = 24;
            stateComboBox.Location = new Point(20, 581);
            stateComboBox.Margin = new Padding(4, 5, 4, 5);
            stateComboBox.Name = "stateComboBox";
            stateComboBox.Size = new Size(199, 30);
            stateComboBox.TabIndex = 19;
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.BackColor = Color.White;
            lastNameTextBox.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            lastNameTextBox.Location = new Point(235, 41);
            lastNameTextBox.Margin = new Padding(4, 5, 4, 5);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.PromptText = "Last";
            lastNameTextBox.Size = new Size(207, 45);
            lastNameTextBox.TabIndex = 3;
            // 
            // cityTextBox
            // 
            cityTextBox.BackColor = Color.White;
            cityTextBox.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            cityTextBox.Location = new Point(228, 518);
            cityTextBox.Margin = new Padding(4, 5, 4, 5);
            cityTextBox.Name = "cityTextBox";
            cityTextBox.PromptText = "City";
            cityTextBox.Size = new Size(212, 45);
            cityTextBox.Style = MetroFramework.MetroColorStyle.White;
            cityTextBox.TabIndex = 18;
            // 
            // metroLabel6
            // 
            metroLabel6.AutoSize = true;
            metroLabel6.BackColor = Color.Transparent;
            metroLabel6.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            metroLabel6.Location = new Point(19, 380);
            metroLabel6.Margin = new Padding(4, 0, 4, 0);
            metroLabel6.Name = "metroLabel6";
            metroLabel6.Size = new Size(93, 20);
            metroLabel6.TabIndex = 16;
            metroLabel6.Text = "Your address";
            // 
            // aptTextBox
            // 
            aptTextBox.BackColor = Color.White;
            aptTextBox.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            aptTextBox.Location = new Point(19, 515);
            aptTextBox.Margin = new Padding(4, 5, 4, 5);
            aptTextBox.Name = "aptTextBox";
            aptTextBox.PromptText = "Apt./Suite";
            aptTextBox.Size = new Size(201, 45);
            aptTextBox.Style = MetroFramework.MetroColorStyle.White;
            aptTextBox.TabIndex = 17;
            // 
            // addLabel
            // 
            addLabel.BackColor = Color.White;
            addLabel.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            addLabel.Location = new Point(17, 446);
            addLabel.Margin = new Padding(4, 5, 4, 5);
            addLabel.Name = "addLabel";
            addLabel.PromptText = "Street address";
            addLabel.Size = new Size(421, 45);
            addLabel.Style = MetroFramework.MetroColorStyle.White;
            addLabel.TabIndex = 15;
            // 
            // searchPage
            // 
            searchPage.Controls.Add(searchDataGridView);
            searchPage.Controls.Add(searchButton);
            searchPage.Controls.Add(searchTextBox);
            searchPage.HorizontalScrollbarBarColor = true;
            searchPage.HorizontalScrollbarSize = 15;
            searchPage.Location = new Point(4, 39);
            searchPage.Margin = new Padding(4, 5, 4, 5);
            searchPage.Name = "searchPage";
            searchPage.Size = new Size(192, 57);
            searchPage.TabIndex = 4;
            searchPage.Text = "Universal Search";
            searchPage.VerticalScrollbarBarColor = true;
            searchPage.VerticalScrollbarSize = 13;
            // 
            // searchDataGridView
            // 
            searchDataGridView.AllowUserToAddRows = false;
            searchDataGridView.AllowUserToDeleteRows = false;
            searchDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            searchDataGridView.Location = new Point(91, 312);
            searchDataGridView.Margin = new Padding(4, 5, 4, 5);
            searchDataGridView.Name = "searchDataGridView";
            searchDataGridView.ReadOnly = true;
            searchDataGridView.RowHeadersWidth = 51;
            searchDataGridView.Size = new Size(973, 362);
            searchDataGridView.TabIndex = 18;
            searchDataGridView.Visible = false;
            // 
            // searchButton
            // 
            searchButton.BackColor = Color.Transparent;
            searchButton.BackgroundImage = (Image)resources.GetObject("searchButton.BackgroundImage");
            searchButton.BackgroundImageLayout = ImageLayout.Zoom;
            searchButton.Location = new Point(1012, 302);
            searchButton.Margin = new Padding(4, 5, 4, 5);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(61, 45);
            searchButton.TabIndex = 17;
            searchButton.UseVisualStyleBackColor = false;
            searchButton.Click += searchButton_Click;
            searchButton.Image = (System.Drawing.Image)(resources.GetObject("searchButton.BackgroundImage"));
            // 
            // searchTextBox
            // 
            searchTextBox.BackColor = Color.White;
            searchTextBox.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            searchTextBox.Location = new Point(100, 302);
            searchTextBox.Margin = new Padding(4, 5, 4, 5);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PromptText = "Search";
            searchTextBox.Size = new Size(951, 45);
            searchTextBox.Style = MetroFramework.MetroColorStyle.White;
            searchTextBox.TabIndex = 15;

            // 
            // metroTabPage2
            // 
            metroTabPage2.AutoScroll = true;
            metroTabPage2.Controls.Add(resTotalDataGridView);
            metroTabPage2.HorizontalScrollbar = true;
            metroTabPage2.HorizontalScrollbarBarColor = true;
            metroTabPage2.HorizontalScrollbarSize = 15;
            metroTabPage2.Location = new Point(4, 39);
            metroTabPage2.Margin = new Padding(4, 5, 4, 5);
            metroTabPage2.Name = "metroTabPage2";
            metroTabPage2.Size = new Size(192, 57);
            metroTabPage2.TabIndex = 3;
            metroTabPage2.Text = "Reservation Adv. view";
            metroTabPage2.VerticalScrollbar = true;
            metroTabPage2.VerticalScrollbarBarColor = true;
            metroTabPage2.VerticalScrollbarSize = 13;
            // 
            // resTotalDataGridView
            // 
            resTotalDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resTotalDataGridView.Location = new Point(0, 5);
            resTotalDataGridView.Margin = new Padding(4, 5, 4, 5);
            resTotalDataGridView.Name = "resTotalDataGridView";
            resTotalDataGridView.RowHeadersWidth = 51;
            resTotalDataGridView.Size = new Size(1301, 668);
            resTotalDataGridView.TabIndex = 2;
            // 
            // roomPage
            // 
            roomPage.Controls.Add(metroLabel13);
            roomPage.Controls.Add(metroLabel11);
            roomPage.Controls.Add(reservedLabel);
            roomPage.Controls.Add(roomReservedListBox);
            roomPage.Controls.Add(roomOccupiedListBox);
            roomPage.Controls.Add(occupiedLabel);
            roomPage.HorizontalScrollbarBarColor = true;
            roomPage.HorizontalScrollbarSize = 15;
            roomPage.Location = new Point(4, 39);
            roomPage.Margin = new Padding(4, 5, 4, 5);
            roomPage.Name = "roomPage";
            roomPage.Size = new Size(192, 57);
            roomPage.TabIndex = 2;
            roomPage.Text = "Room availibility";
            roomPage.VerticalScrollbarBarColor = true;
            roomPage.VerticalScrollbarSize = 13;
            // 
            // metroLabel13
            // 
            metroLabel13.AutoSize = true;
            metroLabel13.BackColor = Color.Transparent;
            metroLabel13.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            metroLabel13.Location = new Point(612, 42);
            metroLabel13.Margin = new Padding(4, 0, 4, 0);
            metroLabel13.Name = "metroLabel13";
            metroLabel13.Size = new Size(454, 20);
            metroLabel13.TabIndex = 10;
            metroLabel13.Text = "Room#| Type |       Name      |      Phone #      |     Entry       |    Depart";
            // 
            // metroLabel11
            // 
            metroLabel11.AutoSize = true;
            metroLabel11.BackColor = Color.Transparent;
            metroLabel11.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            metroLabel11.Location = new Point(-4, 42);
            metroLabel11.Margin = new Padding(4, 0, 4, 0);
            metroLabel11.Name = "metroLabel11";
            metroLabel11.Size = new Size(287, 20);
            metroLabel11.TabIndex = 9;
            metroLabel11.Text = "Room#| Type   |       Name      |      Phone #";
            // 
            // reservedLabel
            // 
            reservedLabel.AutoSize = true;
            reservedLabel.BackColor = Color.Transparent;
            reservedLabel.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            reservedLabel.Location = new Point(612, 6);
            reservedLabel.Margin = new Padding(4, 0, 4, 0);
            reservedLabel.Name = "reservedLabel";
            reservedLabel.Size = new Size(69, 20);
            reservedLabel.TabIndex = 8;
            reservedLabel.Text = "Reserved";
            // 
            // roomReservedListBox
            // 
            roomReservedListBox.BackColor = Color.FromArgb(224, 224, 224);
            roomReservedListBox.FormattingEnabled = true;
            roomReservedListBox.HorizontalScrollbar = true;
            roomReservedListBox.IntegralHeight = false;
            roomReservedListBox.Location = new Point(613, 78);
            roomReservedListBox.Margin = new Padding(4, 5, 4, 5);
            roomReservedListBox.Name = "roomReservedListBox";
            roomReservedListBox.Size = new Size(688, 595);
            roomReservedListBox.TabIndex = 7;
            // 
            // roomOccupiedListBox
            // 
            roomOccupiedListBox.BackColor = Color.FromArgb(224, 224, 224);
            roomOccupiedListBox.Font = new Font("Segoe UI Symbol", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            roomOccupiedListBox.FormattingEnabled = true;
            roomOccupiedListBox.HorizontalScrollbar = true;
            roomOccupiedListBox.IntegralHeight = false;
            roomOccupiedListBox.Location = new Point(0, 78);
            roomOccupiedListBox.Margin = new Padding(4, 5, 4, 5);
            roomOccupiedListBox.Name = "roomOccupiedListBox";
            roomOccupiedListBox.Size = new Size(605, 595);
            roomOccupiedListBox.TabIndex = 6;
            // 
            // occupiedLabel
            // 
            occupiedLabel.AutoSize = true;
            occupiedLabel.BackColor = Color.Transparent;
            occupiedLabel.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            occupiedLabel.Location = new Point(-4, 6);
            occupiedLabel.Margin = new Padding(4, 0, 4, 0);
            occupiedLabel.Name = "occupiedLabel";
            occupiedLabel.Size = new Size(72, 20);
            occupiedLabel.TabIndex = 5;
            occupiedLabel.Text = "Occupied";
            // 
            // Frontend
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1331, 839);
            Controls.Add(resPanel);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Frontend";
            Padding = new Padding(27, 92, 27, 31);
            StartPosition = FormStartPosition.Manual;
            Style = MetroFramework.MetroColorStyle.Green;
            Text = "Frontend";
            FormClosing += frontend_FormClosing;
            Load += MainTab_Load;
            resPanel.ResumeLayout(false);
            reservationPage.ResumeLayout(false);
            rightMPanel.ResumeLayout(false);
            middlePanel.ResumeLayout(false);
            middlePanel.PerformLayout();
            leftMPanel.ResumeLayout(false);
            leftMPanel.PerformLayout();
            searchPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)searchDataGridView).EndInit();
            metroTabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)resTotalDataGridView).EndInit();
            roomPage.ResumeLayout(false);
            roomPage.PerformLayout();
            ResumeLayout(false);

        }

        #endregion



        private MetroFramework.Controls.MetroTabControl resPanel;
        private MetroFramework.Controls.MetroTabPage reservationPage;
        private MetroFramework.Controls.MetroPanel leftMPanel;
        private MetroFramework.Controls.MetroTextBox firstNameTextBox;
        private MetroFramework.Controls.MetroTextBox lastNameTextBox;
        private MetroFramework.Controls.MetroLabel birthdayLabel;
        private MetroFramework.Controls.MetroLabel nameLabel;
        private MetroFramework.Controls.MetroTextBox phoneNumberTextBox;
        private MetroFramework.Controls.MetroLabel genderLabel;
        private MetroFramework.Controls.MetroLabel phoneNumberLabel;
        private MetroFramework.Controls.MetroComboBox genderComboBox;
        private MetroFramework.Controls.MetroLabel emailLabel;
        private MetroFramework.Controls.MetroTextBox emailTextBox;
        private MetroFramework.Controls.MetroPanel middlePanel;
        private MetroFramework.Controls.MetroTextBox zipComboBox;
        private MetroFramework.Controls.MetroComboBox stateComboBox;
        private MetroFramework.Controls.MetroTextBox cityTextBox;
        private MetroFramework.Controls.MetroTextBox aptTextBox;
        private MetroFramework.Controls.MetroLabel metroLabel6;
        private MetroFramework.Controls.MetroTextBox addLabel;
        private MetroFramework.Controls.MetroComboBox roomTypeComboBox;
        private MetroFramework.Controls.MetroLabel choiceLabel;
        private MetroFramework.Controls.MetroComboBox roomNComboBox;
        private MetroFramework.Controls.MetroComboBox floorComboBox;
        private MetroFramework.Controls.MetroButton submitButton;
        private MetroFramework.Controls.MetroButton updateButton;
        private MetroFramework.Controls.MetroButton editButton;
        private MetroFramework.Controls.MetroButton finalizeButton;
        private MetroFramework.Controls.MetroButton newButton;
        private System.Windows.Forms.DateTimePicker entryDatePicker;
        private MetroFramework.Controls.MetroLabel metroLabel12;
        private System.Windows.Forms.DateTimePicker depDatePicker;
        private MetroFramework.Controls.MetroLabel entryLabel;
        private MetroFramework.Controls.MetroButton foodMenuButton;
        private MetroFramework.Controls.MetroButton deleteButton;
        private MetroFramework.Controls.MetroCheckBox checkinCheckBox;
        private MetroFramework.Controls.MetroComboBox DropDownReservations;
        private MetroFramework.Controls.MetroPanel rightMPanel;

        private MetroFramework.Controls.MetroTabPage roomPage;
        private MetroFramework.Controls.MetroTabPage metroTabPage2;
      
        private System.Windows.Forms.DataGridView resTotalDataGridView;
        private MetroFramework.Controls.MetroCheckBox foodSupplyCheckBox;
        private System.Windows.Forms.ListBox roomOccupiedListBox;
        private MetroFramework.Controls.MetroLabel occupiedLabel;
        private MetroFramework.Controls.MetroLabel reservedLabel;
        private System.Windows.Forms.ListBox roomReservedListBox;
        private MetroFramework.Controls.MetroTabPage searchPage;
        private MetroFramework.Controls.MetroTextBox searchTextBox;
        private MetroFramework.Controls.MetroComboBox qtGuestComboBox;
        private MetroFramework.Controls.MetroLabel metroLabel13;
        private MetroFramework.Controls.MetroLabel metroLabel11;
        private System.Windows.Forms.DataGridView searchDataGridView;
        private MetroFramework.Controls.MetroButton searchButton;
        private MetroFramework.Controls.MetroCheckBox smsCheckBox;
        private DateTimePicker BirthDayDate;
    }
}