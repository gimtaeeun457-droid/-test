using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace 키오스크test
{
    public partial class Form9 : Form
    {
        private string userId;
        private string ticketType;
        private TimeSpan remainingTime;
        private string seatNumber;
        private Form1 mainForm;

        public Form9(string userId, string ticketType, TimeSpan remainingTime, string seatNumber, Form1 form1)

        {
            InitializeComponent();
            this.mainForm = form1;
            this.userId = userId;
            this.ticketType = ticketType;
            this.remainingTime = remainingTime;
            this.seatNumber = seatNumber;
        }


        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Form9_Load(object sender, EventArgs e)
        {
            {
                lb1.Text = $"{userId}";
                lb2.Text = $"{DateTime.Now}";
                lb3.Text = $"{ticketType},{remainingTime.Days}일 {remainingTime.Hours}시간 {remainingTime.Minutes}분";
               
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            mainForm.ClearUserInfo();

            // Form9 닫기
            this.Close();
            
        }
    }
}
