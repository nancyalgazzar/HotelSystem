using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MetroFramework.Forms;
using System.Windows.Forms;
using HotelSystem.Entities;

namespace Hotel_Manager
{
    public partial class FoodMenu : MetroForm
    {

        public FoodMenu()
        {
            InitializeComponent();
            foodSelection = new FoodSelection();

        }
        public FoodSelection foodSelection;
        private void nextButton_Click(object sender, EventArgs e)
        {
            if (this.needPanel.Visible == true)
            {
                if (short.TryParse(breakfastQTY.Text, out short num))
                {
                    foodSelection.BreakFast = num;
                }
                if (short.TryParse(lunchQTY.Text, out num))
                {
                    foodSelection.Lunch = num;
                }
                if (short.TryParse(dinnerQTY.Text, out num))
                {
                    foodSelection.Dinner = num;
                }
                foodSelection.Cleaning = cleaningCheckBox.Checked;
                foodSelection.Towel = towelsCheckBox.Checked;
                foodSelection.SweetSurprise = surpriseCheckBox.Checked;
            }
            
            this.Close();
        }

        private void breakfastCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (breakfastCheckBox.Checked)
            {
                breakfastQTY.Enabled = true;
            }
        }

        private void lunchCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (lunchCheckBox.Checked)
            {
                lunchQTY.Enabled = true;
            }
        }

        private void dinnerCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (dinnerCheckBox.Checked)
            {
                dinnerQTY.Enabled = true;
            }
        }    
    }
}
