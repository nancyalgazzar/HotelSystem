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
    public partial class FinalizePayment : MetroForm
    {
       public  Card card;
        public FinalizePayment()
        {
            InitializeComponent();
            CenterToParent();
        }
        public decimal totalAmountFromFrontend = 0;
        public int foodBill = 0;
        private double finalTotalFinalized = 0.0;
        private string paymentType;

        
        

        private void FinalizePayment_Load(object sender, EventArgs e)
        {
            card = new Card();
            double totalWithTax = Convert.ToDouble(totalAmountFromFrontend) * 0.14; 
            double FinalTotal = Convert.ToDouble(totalAmountFromFrontend) + totalWithTax + foodBill;
            currentBillAmount.Text = "$" + Convert.ToString(totalAmountFromFrontend)+" USD";
            foodBillAmount.Text = "$" + Convert.ToString(foodBill) + " USD";
            taxAmount.Text = "$" + Convert.ToString(totalWithTax)+" USD";
            totalAmount.Text = "$" + Convert.ToString(FinalTotal) + " USD";

        }

        private void nextButton_Click(object sender, EventArgs e)
        {
          
            card.CardCvc = cvcComboBox.Text??"";
            card.CardExp = this.monthComboBox.Text??"" + "/" + yearComboBox.Text??"";
            if (Enum.TryParse(paymentComboBox.SelectedValue?.ToString(), out PaymentType p))
            {
                card.PaymentType = p;
            }
            else { card.PaymentType = (PaymentType)0; }
            card.CardNumber = phoneNComboBox.Text;
            
            this.Close();
        }


        private void monthComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (phoneNComboBox.Text.Length > 2)
            {
                if (phoneNComboBox.Text.Substring(0, 1) == "3")
                {
                    cardTypeView.Text = "AmericanExpress";
                }
                else if (phoneNComboBox.Text.Substring(0, 1) == "4")
                {
                    cardTypeView.Text = "Visa";
                }
                else if (phoneNComboBox.Text.Substring(0, 1) == "5")
                {
                    cardTypeView.Text = "MasterCard";
                }
                else if (phoneNComboBox.Text.Substring(0, 1) == "6")
                {
                    cardTypeView.Text = "Discover";
                }
                else
                    cardTypeView.Text = "Unknown";
            }
            else
            {
                cardTypeView.Text = "Unknown";
            }
        }

        private void phoneNComboBox_Leave(object sender, EventArgs e)
        {
            //long getphn = Convert.ToInt64(phoneNComboBox.Text);
            //string formatString = String.Format("{0:0000-0000-0000-0000}", getphn);
            //phoneNComboBox.Text = formatString;
        }
       
    }
}
