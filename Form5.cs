using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 키오스크test
{
    public partial class Form5 : Form
    {
        private string timeInfo;
        private string priceInfo;

        public bool PaymentSuccess { get; private set; } = false;


        public Form5(string time, string price)
        {
            InitializeComponent();
            this.timeInfo = time;
            this.priceInfo = price;
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // (폼 디자인에 labelTime, labelPrice 라벨이 있어야 합니다)
            label4.Text = this.timeInfo;
            label5.Text = this.priceInfo;
        }

        // 3. 모든 PictureBox가 이 하나의 클릭 이벤트를 공유합니다.
        private void PaymentMethod_Click(object sender, EventArgs e)
        {
            PictureBox clickedMethod = sender as PictureBox;
            if (clickedMethod == null) return;

            string paymentType = clickedMethod.Tag.ToString();
            string message = $"'{paymentType}'(으)로 결제를 진행하시겠습니까?";
            DialogResult result = MessageBox.Show(message, "결제 방식 확인", MessageBoxButtons.YesNo);

            // 4. '예'를 눌렀을 때만 아래 코드가 실행됩니다.
            if (result == DialogResult.Yes)
            {
                // '결제 성공' 깃발을 true로 올리고,
                this.PaymentSuccess = true;

                MessageBox.Show("결제가 완료되었습니다.");

                // 결제 창을 닫습니다.
                this.Close();
            }
           
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}