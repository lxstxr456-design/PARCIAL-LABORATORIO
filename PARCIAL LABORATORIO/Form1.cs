using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PARCIAL_LABORATORIO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = trackBar1.Value.ToString();
            label2.Text = trackBar1.Value.ToString();
            label3.Text = trackBar1.Value.ToString();
            label4.Text = trackBar1.Value.ToString();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            label1.Text = trackBar1.Value.ToString();
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {

            label2.Text = trackBar2.Value.ToString();
        }

        private void trackBar3_Scroll(object sender, EventArgs e)
        {

            label3.Text = trackBar3.Value.ToString();
        }

        private void trackBar4_Scroll(object sender, EventArgs e)
        {

            label4.Text = trackBar4.Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int valor1, valor2, valor3, valor4;
            valor1 = 90;
            valor2 = 90;
            valor3 = 90;
            valor4 = 90;


            trackBar1.Value = valor1;
            trackBar2.Value = valor2;
            trackBar3.Value = valor3;
            trackBar4.Value = valor4;

            label1.Text = trackBar1.Value.ToString();
            label2.Text = trackBar2.Value.ToString();
            label3.Text = trackBar3.Value.ToString();
            label4.Text = trackBar4.Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (serialPort1 == null)
            {
                MessageBox.Show("Serial port not configured.");
                return;
            }

            if (!serialPort1.IsOpen)
            {
                try
                {
                    serialPort1.Open();
                    button2.BackColor = Color.Green;
                    button2.Text = "DISCONNECT";

                    string dataToSend = trackBar1.Value.ToString() + "," + trackBar2.Value.ToString() + "," + trackBar3.Value.ToString() + "\n\r";
                    serialPort1.Write(dataToSend);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to open serial port: " + ex.Message);
                }
            }
            else
            {
                try
                {
                    serialPort1.Close();
                    button2.BackColor = Color.Red;
                    button2.Text = "CONNECT";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to close serial port: " + ex.Message);
                }
            }
    }
    }
}
