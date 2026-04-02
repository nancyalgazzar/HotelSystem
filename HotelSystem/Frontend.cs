using HotelSystem.Entities;
using HotelSystem.Managers;
using MetroFramework.Forms;
using Twilio.Types;

namespace Hotel_Manager
{
    public partial class Frontend : MetroForm
    {

        FrontendManager frontendManager;
        List<FrontendGridViewResult> list;
        BindingSource bindingSource;
        FrontendGridViewResult newreservation;
        //FinalizePayment finalizebill ;
        //FoodMenu food_menu;
        public Frontend()
        {
            InitializeComponent();
            CenterToScreen();
           
        }



        private void roomOccupiedListBox_DrawItem(object sender, System.Windows.Forms.DrawItemEventArgs e)
        {
            this.roomOccupiedListBox.IntegralHeight = false;
            this.roomOccupiedListBox.ItemHeight = 25;
            e.DrawBackground();
            Font listBoxFont;
            Brush brush;

            int i = e.Index;

            listBoxFont = new Font("Segoe UI Symbol", 12.0f, FontStyle.Regular);
            brush = Brushes.Black;
            e.Graphics.DrawString(roomOccupiedListBox.Items[i].ToString(), listBoxFont, brush, e.Bounds, StringFormat.GenericTypographic);

        }
        private void roomReservedListBox_DrawItem(object sender, System.Windows.Forms.DrawItemEventArgs e)
        {
            this.roomReservedListBox.IntegralHeight = false;
            this.roomReservedListBox.ItemHeight = 25;
            e.DrawBackground();
            Font listBoxFont;
            Brush brush;

            int i = e.Index;

            listBoxFont = new Font("Segoe UI Symbol", 12.0f, FontStyle.Regular);
            brush = Brushes.Black;
            e.Graphics.DrawString(roomReservedListBox.Items[i].ToString(), listBoxFont, brush, e.Bounds, StringFormat.GenericTypographic);

        }

        public int foodStatus = 0;
        public Boolean editClicked = false;

        private void MainTab_Load(object sender, EventArgs e)
        {
            foodSupplyCheckBox.Enabled = false;
            frontendManager = new FrontendManager();
            bindingSource = new BindingSource();
            newreservation = new();

            genderComboBox.DataSource = Enum.GetValues(typeof(GenderEnum));
            floorComboBox.DataSource = Enum.GetValues(typeof(FloorNumber));
            roomTypeComboBox.DataSource = Enum.GetValues(typeof(RoomType));
            stateComboBox.DataSource = frontendManager.GetStates();
            stateComboBox.DisplayMember = "Name";
            roomNComboBox.DataSource = frontendManager.GetRooms();
            stateComboBox.DisplayMember = "Name";
            
            BirthDayDate.MinDate = new DateTime(1800,1,1);
            entryDatePicker.MinDate = new DateTime(1800,1,1);
            depDatePicker.MinDate = new DateTime(1800, 1, 1);

            BirthDayDate.MaxDate = DateTime.Now.AddYears(15);
            entryDatePicker.MaxDate = DateTime.Now.AddYears(15);
            depDatePicker.MaxDate = DateTime.Now.AddYears(15);


            LoadForDataGridView();
            GetOccupiedRoom();
            ReservedRoom();
          

            this.roomOccupiedListBox.DrawMode = DrawMode.OwnerDrawFixed;
            this.roomOccupiedListBox.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.roomOccupiedListBox_DrawItem);
            this.roomReservedListBox.DrawMode = DrawMode.OwnerDrawFixed;
            this.roomReservedListBox.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.roomReservedListBox_DrawItem);
        }

        public void foodMenuButton_Click(object sender, EventArgs e)
        {

            FoodMenu food_menu = new FoodMenu();
            bindFoodMenu(food_menu);
            food_menu.ShowDialog();
            var selection = food_menu.foodSelection;

            if (!editClicked)
            {
                
                newreservation.BreakFast = selection.BreakFast;
                newreservation.lunch = selection.Lunch;
                newreservation.dinner = selection.Dinner;
                newreservation.cleaning = selection.Cleaning;
                newreservation.towel = selection.Towel;
                newreservation.SweetSurprise = selection.SweetSurprise;
            }
        }

       

        private void editButton_Click(object sender, EventArgs e)
        {
            editClicked = true;
            // entryDatePicker.MinDate = new DateTime(2014, 4, 1);
            //entryDatePicker.CustomFormat = "MM-dd-yyyy";
            //entryDatePicker.Format = DateTimePickerFormat.Custom;

            ////admin depDatePicker.MinDate = new DateTime(2014, 4, 1);
            //depDatePicker.CustomFormat = "MM-dd-yyyy";
            //depDatePicker.Format = DateTimePickerFormat.Custom;

            submitButton.Visible = false;
            updateButton.Visible = true;
            updateButton.Enabled = true;
            deleteButton.Visible = true;
            DropDownReservations.Visible = true;

            bindingSource.ResumeBinding();
        }


        private void finalizeButton_Click(object sender, EventArgs e)
        {
            
            FinalizePayment finalizebill = new FinalizePayment();
            finalizebill.paymentComboBox.DataSource = Enum.GetValues(typeof(PaymentType));

            bindFinalizeBill(finalizebill);

            if ( bindingSource?.Position >= 0 && bindingSource?.Current is FrontendGridViewResult currentReservation&& currentReservation is not null)
            {
                
                finalizebill.totalAmountFromFrontend = currentReservation.TotalBill;
            }
            else
            {
                if (Enum.TryParse(roomTypeComboBox.Text, out RoomType val))
                    finalizebill.totalAmountFromFrontend = (int)val * short.Parse(qtGuestComboBox.SelectedItem?.ToString());
                else
                    finalizebill.totalAmountFromFrontend = 0;
            }

            finalizebill.ShowDialog();

            if (bindingSource?.Position >= 0 && bindingSource?.Current is FrontendGridViewResult temp && temp is not null)
            {

                temp.TotalBill = finalizebill.totalAmountFromFrontend;
            }
           

            if (!editClicked)
            {
                var card = finalizebill.card;
                newreservation.TotalBill =finalizebill.totalAmountFromFrontend;
                newreservation.CardCvc = card.CardCvc;
                newreservation.CardNumber = card.CardNumber;
                newreservation.PaymentType = (byte)card.PaymentType;
                newreservation.CardExp= card.CardExp;

                submitButton.Visible = true;
            }
        }

     
        private async void submitButton_Click(object sender, EventArgs e)
        {

            newreservation.email_address= emailTextBox.Text;

            newreservation.first_name = firstNameTextBox.Text;
            newreservation.last_name = lastNameTextBox.Text;
            newreservation.phone_number = phoneNumberTextBox.Text;
            newreservation.gender = genderComboBox.SelectedItem != null ? (byte)(GenderEnum)genderComboBox.SelectedItem : (byte)0;
            newreservation.genderenum = genderComboBox.SelectedItem != null ? (GenderEnum)genderComboBox.SelectedItem : GenderEnum.PreferNotToSay;
            newreservation.RoomNumber = roomNComboBox.SelectedItem != null ? (int)roomNComboBox.SelectedItem : 0;
            newreservation.RoomType = roomTypeComboBox.SelectedItem != null ? (int)(RoomType)roomTypeComboBox.SelectedItem : 0;
            newreservation.roomTypeenum = roomTypeComboBox.SelectedItem != null ? (RoomType)roomTypeComboBox.SelectedItem : RoomType.Single;
            newreservation.zip_code = zipComboBox.Text;
            newreservation.NumberOfGuests = qtGuestComboBox.SelectedItem != null ? short.Parse(qtGuestComboBox.SelectedItem?.ToString()) : (short)0;
            newreservation.apt_suite = aptTextBox.Text;
            newreservation.State = stateComboBox.SelectedItem != null ? stateComboBox.SelectedItem.ToString() : string.Empty;
            newreservation.City = cityTextBox.Text;
            newreservation.RoomFloor = floorComboBox.SelectedItem != null ? (short)(FloorNumber)floorComboBox.SelectedItem : (short)0;
            newreservation.floorrenum = floorComboBox.SelectedItem != null ? (FloorNumber)floorComboBox.SelectedItem : FloorNumber.one;
            newreservation.ArrivalTime = entryDatePicker.Value;
            newreservation.birth_day = BirthDayDate.Value;
            newreservation.LeavingTime = depDatePicker.Value;
            newreservation.street_address = addLabel.Text;
            newreservation.zip_code = zipComboBox.Text ?? "";
            var res = frontendManager.AddNewReservation(newreservation);
            if (res==0  )
            {
                MessageBox.Show("Sorry couldn't add your reservation try again later");
            }
            else if (res==-1  )
            {
                MessageBox.Show("Sorry couldn't add your reservation at this time interval");
            }
            else
            {
                MessageBox.Show("Success :)");
                list = await frontendManager.GetFrontendGridView();
                bindingSource.DataSource = list;

            }




        }

        private void newButton_Click(object sender, EventArgs e)
        {
            submitButton.Visible = false;
            updateButton.Visible = false;
            deleteButton.Visible = false;
            editClicked = false;
            DropDownReservations.Visible = false;
            bindingSource.SuspendBinding();
            reset_frontend();
            newreservation = new();


        }
        public void ClearAllTextBoxes(Control controls)
        {
            foreach (Control control in controls.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Clear();
                }
                if (control.HasChildren)
                {
                    ClearAllTextBoxes(control);
                }
            }
        }
        public void ClearAllComboBox(Control controls)
        {
            foreach (Control control in controls.Controls)
            {
                if (control == roomTypeComboBox)
                {
                    continue;
                }
                else if (control is ComboBox)
                {
                    ((ComboBox)control).SelectedIndex = -1;
                }
                if (control.HasChildren)
                {
                    ClearAllComboBox(control);
                }
            }
        }
        private void reset_frontend()
        {
            try
            {
                bindingSource.SuspendBinding();
                depDatePicker.Value = DateTime.Now;
                entryDatePicker.Value = DateTime.Now;
                BirthDayDate.Value = DateTime.Now;

                DropDownReservations.Items.Clear();
                checkinCheckBox.Checked = false;
                foodSupplyCheckBox.Checked = false;

                ClearAllComboBox(this);
                ClearAllTextBoxes(this);


            }
            catch (Exception ex)
            {
                //MetroFramework.MetroMessageBox.Show(this, ex.ToString(), "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            }
        }

        private void frontend_FormClosing(object sender, FormClosingEventArgs e)
        {
            frontendManager.dispose();
            System.Windows.Forms.Application.Exit();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            bindingSource.RemoveCurrent();
            if (frontendManager.deleteReservation(((FrontendGridViewResult)bindingSource.Current).ID)==0){
                MessageBox.Show("Error couldnt delete this reservation try again later");
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (frontendManager.UpdateReservation(((FrontendGridViewResult)bindingSource.Current)) == 0)
            {
                MessageBox.Show("Error couldnt update this reservation try again later");
            }
        }

        private void checkinCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (checkinCheckBox.Checked)
            {
                checkinCheckBox.Text = "Checked in";
                ((FrontendGridViewResult)bindingSource.Current).CheckIn = true;
            }
            else
            {
                ((FrontendGridViewResult)bindingSource.Current).CheckIn = false;

                checkinCheckBox.Text = "Check in ?";
            }
        }

      

        private void ComboBoxItemsFromDataBase()
        {
           
            DropDownReservations.DataSource = bindingSource;
            DropDownReservations.DisplayMember = "Display";
            firstNameTextBox.DataBindings.Add("Text", bindingSource, "first_name", true, DataSourceUpdateMode.OnPropertyChanged);
            lastNameTextBox.DataBindings.Add("Text", bindingSource, "last_name", true, DataSourceUpdateMode.OnPropertyChanged);
            phoneNumberTextBox.DataBindings.Add("Text", bindingSource, "phone_number", true, DataSourceUpdateMode.OnPropertyChanged);
            genderComboBox.DataBindings.Add("SelectedItem", bindingSource, "genderenum", true, DataSourceUpdateMode.OnPropertyChanged);
            roomNComboBox.DataBindings.Add("SelectedItem", bindingSource, "RoomNumber", true, DataSourceUpdateMode.OnPropertyChanged);
            roomTypeComboBox.DataBindings.Add("SelectedItem", bindingSource, "roomTypeenum", true, DataSourceUpdateMode.OnPropertyChanged);
            zipComboBox.DataBindings.Add("Text", bindingSource, "zip_code", true, DataSourceUpdateMode.OnPropertyChanged);
            qtGuestComboBox.DataBindings.Add("SelectedItem", bindingSource, "qtnum", true, DataSourceUpdateMode.OnPropertyChanged);
            aptTextBox.DataBindings.Add("Text", bindingSource, "apt_suite", true, DataSourceUpdateMode.OnPropertyChanged);
            stateComboBox.DataBindings.Add("SelectedItem", bindingSource, "State", true, DataSourceUpdateMode.OnPropertyChanged);
            cityTextBox.DataBindings.Add("Text", bindingSource, "City", true, DataSourceUpdateMode.OnPropertyChanged);
            floorComboBox.DataBindings.Add("SelectedItem", bindingSource, "floorrenum", true, DataSourceUpdateMode.OnPropertyChanged);
            entryDatePicker.DataBindings.Add("Value", bindingSource, "ArrivalTime", true, DataSourceUpdateMode.OnPropertyChanged);
            BirthDayDate.DataBindings.Add("Value", bindingSource, "birth_day", true, DataSourceUpdateMode.OnPropertyChanged);
            depDatePicker.DataBindings.Add("Value", bindingSource, "LeavingTime", true, DataSourceUpdateMode.OnPropertyChanged);
            emailTextBox.DataBindings.Add("Text", bindingSource, "email_address", true, DataSourceUpdateMode.OnPropertyChanged);

            addLabel.DataBindings.Add("Text",bindingSource, "street_address", true, DataSourceUpdateMode.OnPropertyChanged);


            ///
            ///payment binding
            ///

            //bindFinalizeBill();
            //bindFoodMenu();
        }
        void bindFoodMenu(FoodMenu food_menu)
        {
            food_menu.breakfastQTY.DataBindings.Add("Text",bindingSource, "BreakFast",true,DataSourceUpdateMode.OnPropertyChanged);
            food_menu.lunchQTY.DataBindings.Add("Text",bindingSource, "lunch", true,DataSourceUpdateMode.OnPropertyChanged);
            food_menu.dinnerQTY.DataBindings.Add("Text",bindingSource, "dinner", true,DataSourceUpdateMode.OnPropertyChanged);

            food_menu.breakfastCheckBox.DataBindings.Add("Checked", bindingSource, "checkBreakFast",true,DataSourceUpdateMode.OnPropertyChanged);
            food_menu.lunchCheckBox.DataBindings.Add("Checked", bindingSource, "checkLunch", true,DataSourceUpdateMode.OnPropertyChanged);
            food_menu.dinnerCheckBox.DataBindings.Add("Checked", bindingSource, "checkDinner", true,DataSourceUpdateMode.OnPropertyChanged);

            food_menu.cleaningCheckBox.DataBindings.Add("Checked", bindingSource, "cleaning", true,DataSourceUpdateMode.OnPropertyChanged);
            food_menu.towelsCheckBox.DataBindings.Add("Checked", bindingSource, "towel", true,DataSourceUpdateMode.OnPropertyChanged);
            food_menu.surpriseCheckBox.DataBindings.Add("Checked", bindingSource, "SweetSurprise", true,DataSourceUpdateMode.OnPropertyChanged);
          
        }
        void bindFinalizeBill(FinalizePayment finalizebill)
        {
            finalizebill.cvcComboBox.DataBindings.Add("Text",bindingSource, "CardCvc", true, DataSourceUpdateMode.OnPropertyChanged);
            finalizebill.phoneNComboBox.DataBindings.Add("Text", bindingSource, "CardNumber", true, DataSourceUpdateMode.OnPropertyChanged);
            finalizebill.paymentComboBox.DataBindings.Add("SelectedItem", bindingSource, "paymentTypeEnum", true, DataSourceUpdateMode.OnPropertyChanged);
            finalizebill.foodBillAmount.DataBindings.Add("Text", bindingSource, "FoodBill", true, DataSourceUpdateMode.OnPropertyChanged);
            finalizebill.monthComboBox.DataBindings.Add("SelectedItem", bindingSource,"month",true, DataSourceUpdateMode.OnPropertyChanged);
            finalizebill.yearComboBox.DataBindings.Add("SelectedItem", bindingSource, "year", true, DataSourceUpdateMode.OnPropertyChanged);

        }

        private async void LoadForDataGridView()
        {
            list = await frontendManager.GetFrontendGridView();
            bindingSource.DataSource = list;    

            resTotalDataGridView.DataSource = list;
            resTotalDataGridView.Columns["CardCvc"]?.Visible = false;
            resTotalDataGridView.Columns["CardExp"]?.Visible = false;
            resTotalDataGridView.Columns["CardNumber"]?.Visible = false;
            resTotalDataGridView.Columns["CardType"]?.Visible = false;
            resTotalDataGridView.Columns["PaymentType"]?.Visible = false;
            resTotalDataGridView.Columns["CardID"]?.Visible = false;
            resTotalDataGridView.Columns["year"]?.Visible = false;
            resTotalDataGridView.Columns["month"]?.Visible = false;
            resTotalDataGridView.Columns["clientId"]?.Visible = false;
            resTotalDataGridView.Columns["ID"]?.Visible = false;
            resTotalDataGridView.Columns["RoomType"]?.Visible = false;
            resTotalDataGridView.Columns["gender"]?.Visible = false;
            resTotalDataGridView.Columns["qtnum"]?.Visible = false;

            resTotalDataGridView.ReadOnly = true;
            ComboBoxItemsFromDataBase();
            reset_frontend();
        }

        private void foodSupplyCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (foodSupplyCheckBox.Checked)
            {
                foodSupplyCheckBox.Text = "Food/Supply: Complete";
                foodStatus = 1;
            }
            else
            {
                foodStatus = 0;
                foodSupplyCheckBox.Text = "Food/Supply status?";
            }
        }



        private void phoneNumberTextBox_Leave(object sender, EventArgs e)
        {
            //RecvPhoneNumber = "+1" + phoneNumberTextBox.Text.Replace(" ", string.Empty);
            //long getphn = Convert.ToInt64(phoneNumberTextBox.Text);
            //string formatString = String.Format("{0:(000)000-0000}", getphn);
            //phoneNumberTextBox.Text = formatString;
        }





        private async void searchButton_Click(object sender, EventArgs e)
        {
            if (searchTextBox.Text.Trim().Length == 0)
            {
                MessageBox.Show("Please enter your search query");
                return;
            }
            var list = await frontendManager.FrontendSearch(searchTextBox.Text);
            searchDataGridView.DataSource = list;
            if (list.Count> 0)
            {
                searchDataGridView.Visible = true;
                this.searchTextBox.Location = new System.Drawing.Point(100, 100);
                this.searchButton.Location = new System.Drawing.Point(1012, 100);


            }
            else
            {
                MessageBox.Show($"Sorry: Can't Find match for: {searchTextBox.Text}");
            }
        }

        private void GetOccupiedRoom()
        {
            var r = frontendManager.GetOccupiedRoom();
            roomOccupiedListBox.DataSource = r;
        }

        private void ReservedRoom()
        {

            roomReservedListBox.DataSource = frontendManager.GetReservedRoom();

        }

    }
}
