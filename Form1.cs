using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace _3MLIDTS_TamaraGonzalez_07c
{
    public partial class Form1 : Form
    {
        private SerialPort arduinoPort;
        public Form1()
        {
            InitializeComponent();
            arduinoPort = new SerialPort();
            arduinoPort.PortName = "COM5";
            arduinoPort.BaudRate = 9600;
            arduinoPort.Open();

            this.FormClosing += cerrando;
            this.btnApagar.Click += btnApagar_Click;
            this.btnEncender.Click += btnEncender_Click;    
        }
        private void cerrando(object sender, FormClosingEventArgs e)
        {
            if (arduinoPort != null && arduinoPort.IsOpen)
            {
                arduinoPort.Close();
            }
        }
        private void btnEncender_Click(object sender, EventArgs e)
        {
            arduinoPort.Write("b");

        }

        private void btnApagar_Click(object sender, EventArgs e)
        {
            arduinoPort.Write("a");

        }
    }
}
