using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Maglinte_BSIT_201_NIS_LABACT1_FINAL
{

    public partial class Form1 : Form
    {
        Parking currentParking;
        double finalTotal = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void button21_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnA1_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnA2_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnA3_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnA4_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnA5_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnB1_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnB2_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnB3_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnB4_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnB5_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnC1_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnC3_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnC4_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnC5_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnD1_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnD3_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void btnD4_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnD5_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnE1_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnE2_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnE3_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnE4_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnE5_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnF1_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnF2_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnF3_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnF4_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnF5_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnG1_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnG2_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnG3_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnG4_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnG5_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtSlot.Text = btn.Text;
        }

        private void btnRegisterVehicle_Click(object sender, EventArgs e)
        {
            if (txtPlateNumber.Text == "" || cmbVehicleType.Text == "" || txtHours.Text == "" || txtSlot.Text == "")
            {
                MessageBox.Show("Please complete all fields!");
                return;
            }

            currentParking = new Parking(
                txtPlateNumber.Text,
                cmbVehicleType.Text,
                int.Parse(txtHours.Text),
                txtSlot.Text
            );

            // DISPLAY TRANSACTION
            lblPlate.Text = currentParking.PlateNumber;
            lblVehicle.Text = currentParking.VehicleType;
            lblDuration.Text = currentParking.Hours + " hrs";
            lblSlot.Text = currentParking.Slot;

            double standard = currentParking.StandardFee();
            double overtime = currentParking.OvertimeFee();
            double service = currentParking.ServiceCharge();
            double total = currentParking.TotalFee();

            lblStandardFee.Text = "P " + standard;
            lblOvertime.Text = "P " + overtime;
            lblService.Text = "P " + service;
            lblTotal.Text = "P " + total;

            finalTotal = total;

            // MARK SLOT AS OCCUPIED
            foreach (Control ctrl in grpParkingSlots.Controls)
            {
                if (ctrl is Button btn && btn.Text == txtSlot.Text)
                {
                    if (btn.BackColor == Color.Red)
                    {
                        MessageBox.Show("Slot already occupied!");
                        return;
                    }

                    btn.BackColor = Color.Red;
                }
            }
        }

        private void cmbDiscount_SelectedIndexChanged(object sender, EventArgs e)
        {
            double discounted = finalTotal;

            if (cmbDiscount.Text == "Employee")
                discounted *= 0.9;
            else if (cmbDiscount.Text == "Senior")
                discounted *= 0.8;

            lblTotal.Text = "P " + discounted;
            finalTotal = discounted;
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            if (txtPayAmount.Text == "")
            {
                MessageBox.Show("Enter payment!");
                return;
            }

            double payment = double.Parse(txtPayAmount.Text);

            if (payment < finalTotal)
            {
                MessageBox.Show("Insufficient payment!");
                return;
            }

            double change = payment - finalTotal;
            txtChange.Text = change.ToString("0.00");

            MessageBox.Show("Payment Successful!");
        }

        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            txtReceipt.Text =
        "SMART PARKING RECEIPT\n\n" +
        "Plate: " + lblPlate.Text + "\n" +
        "Vehicle: " + lblVehicle.Text + "\n" +
        "Duration: " + lblDuration.Text + "\n" +
        "Slot: " + lblSlot.Text + "\n\n" +
        "Standard Fee: " + lblStandardFee.Text + "\n" +
        "Overtime: " + lblOvertime.Text + "\n" +
        "Service: " + lblService.Text + "\n" +
        "Total: " + lblTotal.Text + "\n\n" +
        "Paid: " + txtPayAmount.Text + "\n" +
        "Change: " + txtChange.Text;
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            txtPlateNumber.Clear();
            cmbVehicleType.SelectedIndex = -1;
            txtHours.Clear();
            txtSlot.Clear();

            lblPlate.Text = "------";
            lblVehicle.Text = "------";
            lblDuration.Text = "---";
            lblSlot.Text = "--";

            lblStandardFee.Text = "P ---";
            lblOvertime.Text = "P ---";
            lblService.Text = "P ---";
            lblTotal.Text = "P ---";

            txtPayAmount.Clear();
            txtChange.Clear();
            txtReceipt.Clear();
        }
    }
}
