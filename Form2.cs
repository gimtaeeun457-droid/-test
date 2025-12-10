using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // [필수] MySQL 연동

namespace 키오스크test
{
    public partial class Form2 : Form
    {
        // DB 연결 설정
        private string connectionString = "Server=localhost;Database=StudyCafeDB;Uid=root;Pwd=Moble;";
        private Form1 mainForm;

        public Form2(Form1 form)
        {
            InitializeComponent();
            this.mainForm = form;

            // 폼이 켜질 때(Load)와 모든 버튼의 클릭 이벤트를 연결합니다.
            this.Load += Form2_Load;
            ConnectButtonEvents();
        }

        // [초기화] 모든 버튼(bt1~bt52)에 클릭 이벤트를 연결하는 함수
        private void ConnectButtonEvents()
        {
            foreach (Control c in this.Controls)
            {
                if (c is Button btn && btn.Name.StartsWith("bt"))
                {
                    btn.Click += Seat_Click; // 모든 버튼이 Seat_Click 함수를 쓰게 함
                }
            }
        }

        // [로드 시] DB에서 좌석 상태를 가져와서 색깔 바꾸기
        private void Form2_Load(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT SeatNumber, IsOccupied FROM Seat";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string seatNum = reader["SeatNumber"].ToString();
                        bool isOccupied = Convert.ToInt32(reader["IsOccupied"]) == 1;

                        // 화면의 버튼 찾기 (예: SeatNumber가 "1"이면 "bt1" 버튼 찾기)
                        Control[] found = this.Controls.Find("bt" + seatNum, true);

                        if (found.Length > 0 && found[0] is Button btn)
                        {
                            if (isOccupied)
                            {
                                btn.BackColor = Color.Red;   // 사용 중이면 빨간색
                                btn.Enabled = false;         // 클릭 불가능하게 잠금
                                btn.Text = seatNum + " (사용중)";
                            }
                            else
                            {
                                btn.BackColor = Color.LightGray; // 비었으면 회색
                                btn.Enabled = true;
                                btn.Text = seatNum + "번";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("좌석 정보 불러오기 실패: " + ex.Message);
                }
            }
        }

        // [클릭 시] 하나의 함수로 52개 버튼 모두 처리
        private void Seat_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button; // 클릭된 버튼 가져오기
            if (btn == null) return;

            // 버튼 이름(bt1, bt2...)에서 숫자만 추출 (예: "bt12" -> "12")
            string seatNumber = btn.Name.Replace("bt", "");

            string message = $"{seatNumber}번 좌석을 지정하시겠습니까?";
            string caption = "좌석지정";

            if (MessageBox.Show(message, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Form1의 라벨에 선택한 좌석 번호 전달
                mainForm.label9.Text = seatNumber;

                MessageBox.Show($"{seatNumber}번 좌석이 선택되었습니다.");
                this.Close(); // 창 닫기
            }
        }

       
    }
}