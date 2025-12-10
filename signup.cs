using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // [필수] MySQL 사용 선언

namespace 키오스크test
{
    public partial class signup : Form
    {
        // [중요] Form1에 있던 비밀번호와 똑같은 연결 문자열을 쓰세요!
        string connectionString = "Server=localhost;Database=StudyCafeDB;Uid=root;Pwd=Moble;";

        public signup()
        {
            InitializeComponent();
        }

        // '가입하기' 버튼 클릭 이벤트
       

        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            {
                string newId = txtNewId.Text;
                string newPw = txtNewPw.Text;
                string newName = txtNewName.Text;

                // 1. 빈칸이 있는지 확인
                if (string.IsNullOrEmpty(newId) || string.IsNullOrEmpty(newPw) || string.IsNullOrEmpty(newName))
                {
                    MessageBox.Show("모든 정보를 입력해주세요.");
                    return;
                }

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();

                        // 2. 아이디 중복 체크 (이미 있는 아이디인지 확인)
                        string checkSql = "SELECT COUNT(*) FROM User WHERE UserId = @id";
                        MySqlCommand checkCmd = new MySqlCommand(checkSql, conn);
                        checkCmd.Parameters.AddWithValue("@id", newId);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("이미 존재하는 아이디입니다. 다른 아이디를 사용해주세요.");
                            return;
                        }

                        // 3. 회원 정보 저장 (INSERT 쿼리)
                        // 나머지 컬럼(시간, 티켓 등)은 DB 만들 때 설정한 '기본값(Default)'으로 자동 저장됩니다.
                        string insertSql = "INSERT INTO User (UserId, Password, UserName) VALUES (@id, @pw, @name)";

                        MySqlCommand insertCmd = new MySqlCommand(insertSql, conn);
                        insertCmd.Parameters.AddWithValue("@id", newId);
                        insertCmd.Parameters.AddWithValue("@pw", newPw); // 실제 서비스에선 암호화 필수지만, 지금은 그대로 저장
                        insertCmd.Parameters.AddWithValue("@name", newName);

                        insertCmd.ExecuteNonQuery(); // 실행!

                        MessageBox.Show("회원가입이 완료되었습니다!");
                        this.Close(); // 가입 성공하면 창 닫기
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("오류 발생: " + ex.Message);
                    }
                }
            }
        }
    }
}