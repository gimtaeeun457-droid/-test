using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace 키오스크test
{
    public partial class Form3 : Form
    {
        private Form1 mainForm;
        public Form3(Form1 form)
        {
            InitializeComponent();
            this.mainForm = form;
        }

        private void button1_Click(object sender, EventArgs e)
        {





            string selectedTime = "";
            string selectedPrice = "";


            if (rd1.Checked)
            {
                selectedTime = "2시간";
                selectedPrice = "3,500원";
            }
            else if (rd2.Checked)
            {
                selectedTime = "4시간";
                selectedPrice = "5,000원";
            }
            else if (rd3.Checked)
            {
                selectedTime = "8시간";
                selectedPrice = "9,000원";
            }
            else if (rd4.Checked)
            {
                selectedTime = "12시간";
                selectedPrice = "11,000원";
            }
            else
            {
                MessageBox.Show("시간을 선택해주세요.");
                return;
            }

            string message = $"{selectedTime} ({selectedPrice}) 결제하시겠습니까?";
            DialogResult result = MessageBox.Show(message, "결제 확인", MessageBoxButtons.YesNo);


            if (result == DialogResult.Yes)
            {
                Form5 form5 = new Form5(selectedTime, selectedPrice);
                // 2. ShowDialog()로 Form5를 엽니다.
                //    (Form5가 닫힐 때까지 여기서 코드 실행이 멈춤)
                form5.ShowDialog();

                // 3. Form5가 닫힌 후, 결제가 성공했는지 확인합니다.
                if (form5.PaymentSuccess)
                {
                    {
                        // 1. 아이디에 시간 저장 (Form1의 메서드 호출)
                        mainForm.UpdateSeatInfo(mainForm.label9.Text, selectedTime);

                        // 2. 현재 창(Form3 또는 Form4)을 닫음 -> Form1 화면으로 돌아감
                        this.Close();
                    }
                }
            }
        }
        

        private void rd1_CheckedChanged(object sender, EventArgs e)
        {
           
        }
    }
}
        


    