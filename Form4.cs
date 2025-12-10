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
    public partial class Form4 : Form
    {
        private Form1 mainForm;

        public Form4(Form1 form)
        {
            InitializeComponent();
            this.mainForm = form;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            // 2. 선택된 정기권의 이름과 가격을 저장할 변수 선언
            string selectedPass = "";
            string selectedPrice = "";

            // 3. 어떤 라디오버튼이 선택되었는지 확인하고 변수에 값을 할당
            if (rd1.Checked)
            {
                selectedPass = "정기권(1주)";
                selectedPrice = "30,000원";
            }
            else if (rd2.Checked)
            {
                selectedPass = "정기권(2주)";
                selectedPrice = "55,000원";
            }
            else if (rd3.Checked)
            {
                selectedPass = "정기권(3주)";
                selectedPrice = "80,000원";
            }
            else if (rd4.Checked)
            {
                selectedPass = "정기권(4주)";
                selectedPrice = "99,000원";
            }
            else
            {
                MessageBox.Show("정기권을 선택해주세요.");
                return;
            }


            string message = $"{selectedPass} ({selectedPrice}) 결제하시겠습니까?";
            DialogResult result = MessageBox.Show(message, "결제 확인", MessageBoxButtons.YesNo);


            if (result == DialogResult.Yes)
            {

                Form5 form5 = new Form5(selectedPass, selectedPrice);

                // 2. Show() 대신 ShowDialog()로 Form5를 엽니다.
                //    (Form5가 닫힐 때까지 여기서 코드 실행이 멈춥니다.)
                form5.ShowDialog();

                // 3. Form5가 닫힌 후, 결제가 성공했는지 확인합니다.
                if (form5.PaymentSuccess)
                {
                    // 4. 성공했다면, Form1의 메서드를 호출하여 화면을 업데이트합니다.
                    mainForm.UpdateSeatInfo(mainForm.label9.Text, selectedPass);

                    // 5. 현재 창(Form4)을 닫고 메인 화면으로 돌아갑니다.
                    this.Close();

                }
            }
        }
    }
}
