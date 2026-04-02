using MetroFramework.Forms;
using MetroFramework.Fonts;
using MetroFramework.Drawing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using HotelSystem.Context;
using HotelSystem.Managers;
using HotelSystem.Entities;
namespace Hotel_Manager
{
    public partial class Kitchen : MetroForm
    {

        int breakfast, lunch, dinner, foodBill;
        public Int32 primaryID;
        List<KitchenListViewResult> list;
        BindingSource bindingSource;


        public Kitchen()
        {
            InitializeComponent();

        }
        private void kitchen_Load(object sender, EventArgs e)
        {
            kitchenManager = new KitchenManager();
            bindingSource = new BindingSource();
            LoadForDataGridView();
            listBoxFromDataBase();
        }

        private void LoadForDataGridView()
        {
            overviewDataGridView.DataSource = kitchenManager.getKitchenGridView();
            overviewDataGridView.ReadOnly = true;
        }

        private void resetEntries(Control controls)
        {
            foreach (Control control in controls.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Clear();
                }
                if (control.HasChildren)
                {
                    resetEntries(control);
                }
            }

        }
        KitchenManager kitchenManager;
        private async void listBoxFromDataBase()
        {

            list = await kitchenManager.KitchenListView();
            bindingSource.DataSource = list;
            queueListBox.DataSource = bindingSource;

            firstNameTextBox.DataBindings.Add("Text", bindingSource, "first_name");
            lastNameTextBox.DataBindings.Add("Text", bindingSource, "last_name");
            phoneNTextBox.DataBindings.Add("Text", bindingSource, "phone_number");
            roomTypeTextBox.DataBindings.Add("Text", bindingSource, "RoomType");
            roomNTextBox.DataBindings.Add("Text", bindingSource, "RoomNumber");
            breakfastTextBox.DataBindings.Add("Text", bindingSource, "BreakFast");
            lunchTextBox.DataBindings.Add("Text", bindingSource, "Lunch");
            dinnerTextBox.DataBindings.Add("Text", bindingSource, "Dinner");
            cleaningCheckBox.DataBindings.Add("Checked", bindingSource, "Cleaning");
            towelCheckBox.DataBindings.Add("Checked", bindingSource, "Towel");
            supplyCheckBox.DataBindings.Add("Checked", bindingSource, "SupplyStatus");
            surpriseCheckBox.DataBindings.Add("Checked", bindingSource, "SweetSurprise");
            floorNTextBox.DataBindings.Add("Text", bindingSource, "RoomFloor");

        }

        private void foodSelectionButton_Click(object sender, EventArgs e)
        {

            FoodMenu food_menu = new FoodMenu();
            food_menu.needPanel.Visible = false;
            //food_menu.cleaningCheckBox.Checked = ((KitchenListViewResult)bindingSource?.Current)?.Cleaning??false;
            //food_menu.towelsCheckBox.Checked = ((KitchenListViewResult)bindingSource?.Current)?.Towel??false;
            //food_menu.surpriseCheckBox.Checked = ((KitchenListViewResult)bindingSource?.Current)?.SweetSurprise??false;

            if (((KitchenListViewResult)bindingSource?.Current)?.BreakFast > 0)
            {
                food_menu.breakfastQTY.Text = ((KitchenListViewResult)bindingSource?.Current)?.BreakFast.ToString();
                food_menu.breakfastCheckBox.Checked = true;
            }
            if (((KitchenListViewResult)bindingSource?.Current)?.Lunch > 0)
            {
                food_menu.lunchQTY.Text = ((KitchenListViewResult)bindingSource?.Current)?.Lunch.ToString();
                food_menu.lunchCheckBox.Checked = true;
            }
            if (((KitchenListViewResult)bindingSource?.Current)?.Dinner > 0)
            {
                food_menu.dinnerQTY.Text = ((KitchenListViewResult)bindingSource?.Current)?.Dinner.ToString();
                food_menu.dinnerCheckBox.Checked = true;
            }
            food_menu.ShowDialog();
            if (short.TryParse(food_menu.breakfastQTY?.Text, out short tmep))
            {
                ((KitchenListViewResult)bindingSource?.Current)?.BreakFast = tmep;
            }
            if (short.TryParse(food_menu.lunchQTY?.Text, out tmep))
            {
                ((KitchenListViewResult)bindingSource?.Current)?.Lunch = tmep;
            }
            if (short.TryParse(food_menu.dinnerQTY?.Text, out tmep))
            {
                ((KitchenListViewResult)bindingSource?.Current)?.Dinner = tmep;
            }

        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            kitchenManager.updateFoodSelection(((KitchenListViewResult)bindingSource?.Current));
        }

        private void supplyCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            cleaningCheckBox.Checked = false;
            cleaningCheckBox.Text = "Cleaned";
            towelCheckBox.Checked = false;
            towelCheckBox.Text = "Toweled";
            surpriseCheckBox.Checked = false;
            surpriseCheckBox.Text = "Surprised";
        }
        private void kitchen_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
            kitchenManager.dispose();
        }

      
    }
}
