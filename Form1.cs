using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // [필수] MySQL 연동

namespace 키오스크test
{
    public partial class Form1 : Form
    {
        // [DB설정] MySQL 연결 문자열
        private string connectionString = "Server=localhost;Database=StudyCafeDB;Uid=root;Pwd=Moble;";

        // [캐시] 프로그램 실행 중 유저 정보를 임시 저장
        private string currentUserID = null;
        private Dictionary<string, TimeSpan> userRemainingTimes;
        private Dictionary<string, bool> userInRoomStatus;
        private Dictionary<string, string> userTicketType;

        public Form1()
        {
            InitializeComponent();

            // Dictionary 초기화
            userRemainingTimes = new Dictionary<string, TimeSpan>();
            userInRoomStatus = new Dictionary<string, bool>();
            userTicketType = new Dictionary<string, string>();

            timer1.Start(); // 타이머 시작
        }

        // [결제] 시간/정기권 결제
        public void UpdateSeatInfo(string seatNumber, string time)
        {
            if (string.IsNullOrEmpty(currentUserID)) return;

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    if (time.Contains("시간")) // [시간권]
                    {
                        TimeSpan timeToAdd = TimeSpan.Zero;
                        if (int.TryParse(time.Replace("시간", "").Trim(), out int hours))
                            timeToAdd = TimeSpan.FromHours(hours);

                        if (!userRemainingTimes.ContainsKey(currentUserID)) userRemainingTimes[currentUserID] = TimeSpan.Zero;
                        userRemainingTimes[currentUserID] += timeToAdd;
                        userTicketType[currentUserID] = "시간권";

                        string sql = "UPDATE User SET RemainingTimeInSeconds = @time, TicketType = '시간권' WHERE UserId = @id";
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@time", userRemainingTimes[currentUserID].TotalSeconds);
                        cmd.Parameters.AddWithValue("@id", currentUserID);
                        cmd.ExecuteNonQuery();
                    }
                    else if (time.Contains("정기권")) // [정기권]
                    {
                        int weeks = 0;
                        if (int.TryParse(time.Replace("정기권(", "").Replace("주)", "").Trim(), out weeks))
                        {
                            string sql = "UPDATE User SET ExpiryDate = DATE_ADD(NOW(), INTERVAL @weeks WEEK), TicketType = '정기권' WHERE UserId = @id";
                            MySqlCommand cmd = new MySqlCommand(sql, conn);
                            cmd.Parameters.AddWithValue("@weeks", weeks);
                            cmd.Parameters.AddWithValue("@id", currentUserID);
                            cmd.ExecuteNonQuery();

                            // 업데이트된 만료일 불러오기
                            string selectSql = "SELECT ExpiryDate FROM User WHERE UserId = @id";
                            MySqlCommand selectCmd = new MySqlCommand(selectSql, conn);
                            selectCmd.Parameters.AddWithValue("@id", currentUserID);

                            object result = selectCmd.ExecuteScalar();
                            if (result != DBNull.Value)
                            {
                                DateTime expiryDate = Convert.ToDateTime(result);
                                userTicketType[currentUserID] = "정기권";
                                userRemainingTimes[currentUserID] = expiryDate - DateTime.Now;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("결제 처리 오류: " + ex.Message);
                    return;
                }
            }

            TimeSpan updatedTime = userRemainingTimes[currentUserID];
            label15.Text = $"{updatedTime.Days}일 {updatedTime.Hours:00}:{updatedTime.Minutes:00}:{updatedTime.Seconds:00}";

            MessageBox.Show("결제가 완료되었습니다. 초기 화면으로 돌아갑니다.");
            rb1.Checked = false;
            rb2.Checked = false;
        }

        // [타이머] 화면 표시용 (DB 연동 X)
        private void timer1_Tick(object sender, EventArgs e)
        {
            label10.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            if (string.IsNullOrEmpty(currentUserID) || !userRemainingTimes.ContainsKey(currentUserID))
            {
                label15.Text = "00:00:00";
                return;
            }

            TimeSpan remainingTime = userRemainingTimes[currentUserID];
            string ticketType = userTicketType[currentUserID];
            bool isInRoom = userInRoomStatus[currentUserID];

            bool shouldDeduct = false;

            if (ticketType == "정기권") shouldDeduct = true;
            else if (ticketType == "시간권" && isInRoom) shouldDeduct = true;

            if (shouldDeduct && remainingTime.TotalSeconds > 0)
            {
                remainingTime -= TimeSpan.FromSeconds(1);
                userRemainingTimes[currentUserID] = remainingTime;
            }

            if (remainingTime.TotalSeconds > 0)
                label15.Text = $"{remainingTime.Days}일 {remainingTime.Hours:00}:{remainingTime.Minutes:00}:{remainingTime.Seconds:00}";
            else
            {
                label15.Text = "시간 만료";
                userInRoomStatus[currentUserID] = false;
                userTicketType[currentUserID] = "없음";
            }
        }

        // [로그인]
        private void button6_Click(object sender, EventArgs e)
        {
            string inputId = idTextBox.Text;
            string inputPw = pwTextBox.Text;

            if (string.IsNullOrEmpty(inputId) || string.IsNullOrEmpty(inputPw)) { MessageBox.Show("정보 입력 필요"); return; }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT * FROM User WHERE UserId = @id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", inputId);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        if (reader["Password"].ToString() == inputPw)
                        {
                            currentUserID = inputId;
                            string userName = reader["UserName"].ToString();
                            string ticketType = reader["TicketType"].ToString();
                            bool isInRoom = Convert.ToInt32(reader["IsInRoom"]) == 1;

                            // [좌석 정보 불러오기]
                            string currentSeat = reader["CurrentSeat"].ToString();
                            if (!string.IsNullOrEmpty(currentSeat)) label9.Text = currentSeat + "번";
                            else label9.Text = "-";

                            TimeSpan finalTime = TimeSpan.Zero;

                            // 1. 정기권 (만료일 기준)
                            if (ticketType == "정기권" && reader["ExpiryDate"] != DBNull.Value)
                            {
                                DateTime expiryDate = Convert.ToDateTime(reader["ExpiryDate"]);
                                finalTime = expiryDate - DateTime.Now;
                                if (finalTime.TotalSeconds < 0) finalTime = TimeSpan.Zero;
                            }
                            // 2. 시간권 (입실 시간 기준 차감)
                            else if (ticketType == "시간권")
                            {
                                int dbSeconds = Convert.ToInt32(reader["RemainingTimeInSeconds"]);
                                finalTime = TimeSpan.FromSeconds(dbSeconds);

                                if (isInRoom && reader["EntryTime"] != DBNull.Value)
                                {
                                    DateTime entryTime = Convert.ToDateTime(reader["EntryTime"]);
                                    TimeSpan passed = DateTime.Now - entryTime;
                                    finalTime = finalTime - passed;
                                    if (finalTime.TotalSeconds < 0) finalTime = TimeSpan.Zero;
                                }
                            }

                            userRemainingTimes[currentUserID] = finalTime;
                            userTicketType[currentUserID] = ticketType;
                            userInRoomStatus[currentUserID] = isInRoom;

                            label3.Text = $"{userName} 님, 환영합니다.";
                            MessageBox.Show("로그인 성공");
                            idTextBox.Text = ""; pwTextBox.Text = "";
                        }
                        else MessageBox.Show("비밀번호 불일치");
                    }
                    else MessageBox.Show("아이디 없음");
                }
                catch (Exception ex) { MessageBox.Show("DB 오류: " + ex.Message); }
            }
        }

        // [입실] 또는 [자리 이동] 통합 버튼
        private void button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentUserID)) { MessageBox.Show("로그인 필요"); return; }
            if (userRemainingTimes[currentUserID].TotalSeconds <= 0) { MessageBox.Show("시간 부족"); return; }
            if (string.IsNullOrEmpty(label9.Text) || label9.Text == "-") { MessageBox.Show("좌석 선택 필요"); return; }

            // 라벨에서 숫자만 추출
            string newSeatNumber = label9.Text.Replace("번", "").Replace("좌석", "").Trim();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // [CASE 1: 자리 이동] 이미 입실 중인 경우
                    if (userInRoomStatus.ContainsKey(currentUserID) && userInRoomStatus[currentUserID] == true)
                    {
                        // 1. 기존 좌석 번호 조회
                        string getOldSeatSql = "SELECT CurrentSeat FROM User WHERE UserId = @id";
                        MySqlCommand cmdGet = new MySqlCommand(getOldSeatSql, conn);
                        cmdGet.Parameters.AddWithValue("@id", currentUserID);
                        string oldSeatNumber = cmdGet.ExecuteScalar()?.ToString();

                        if (oldSeatNumber == newSeatNumber) { MessageBox.Show("이미 이용 중인 좌석입니다."); return; }

                        // 2. 기존 좌석 비우기
                        if (!string.IsNullOrEmpty(oldSeatNumber))
                        {
                            string clearOld = "UPDATE Seat SET IsOccupied = 0 WHERE SeatNumber = @seat";
                            MySqlCommand cmdClear = new MySqlCommand(clearOld, conn);
                            cmdClear.Parameters.AddWithValue("@seat", oldSeatNumber);
                            cmdClear.ExecuteNonQuery();
                        }

                        // 3. 새 좌석 점유 (중복 체크 포함)
                        string checkNew = "SELECT IsOccupied FROM Seat WHERE SeatNumber = @seat";
                        MySqlCommand cmdCheck = new MySqlCommand(checkNew, conn);
                        cmdCheck.Parameters.AddWithValue("@seat", newSeatNumber);
                        if (Convert.ToInt32(cmdCheck.ExecuteScalar()) == 1)
                        {
                            MessageBox.Show("다른 사용자가 방금 선택한 좌석입니다.");
                            return;
                        }

                        string occupyNew = "UPDATE Seat SET IsOccupied = 1 WHERE SeatNumber = @seat";
                        MySqlCommand cmdOccupy = new MySqlCommand(occupyNew, conn);
                        cmdOccupy.Parameters.AddWithValue("@seat", newSeatNumber);
                        cmdOccupy.ExecuteNonQuery();

                        // 4. 유저 정보 업데이트
                        string updateUser = "UPDATE User SET CurrentSeat = @seat WHERE UserId = @id";
                        MySqlCommand cmdUpdate = new MySqlCommand(updateUser, conn);
                        cmdUpdate.Parameters.AddWithValue("@seat", newSeatNumber);
                        cmdUpdate.Parameters.AddWithValue("@id", currentUserID);
                        cmdUpdate.ExecuteNonQuery();

                        MessageBox.Show($"{oldSeatNumber}번 -> {newSeatNumber}번으로 이동되었습니다.");
                    }
                    // [CASE 2: 신규 입실] 입실하지 않은 경우
                    else
                    {
                        // 1. User 정보 업데이트 (입실, 시간기록)
                        string sqlUser = "UPDATE User SET IsInRoom = 1, CurrentSeat = @seat, EntryTime = NOW() WHERE UserId = @id";
                        MySqlCommand cmdUser = new MySqlCommand(sqlUser, conn);
                        cmdUser.Parameters.AddWithValue("@seat", newSeatNumber);
                        cmdUser.Parameters.AddWithValue("@id", currentUserID);
                        cmdUser.ExecuteNonQuery();

                        // 2. Seat 정보 업데이트 (점유)
                        string sqlSeat = "UPDATE Seat SET IsOccupied = 1 WHERE SeatNumber = @seat";
                        MySqlCommand cmdSeat = new MySqlCommand(sqlSeat, conn);
                        cmdSeat.Parameters.AddWithValue("@seat", newSeatNumber);
                        cmdSeat.ExecuteNonQuery();

                        userInRoomStatus[currentUserID] = true;
                        MessageBox.Show($"{newSeatNumber}번 좌석에 입실 처리되었습니다.");
                    }
                }
                catch (Exception ex) { MessageBox.Show("처리 중 오류: " + ex.Message); return; }
            }

            // 입장권 출력
            Form8 f = new Form8(currentUserID, userTicketType[currentUserID], userRemainingTimes[currentUserID], label9.Text, this);
            f.Show();
        }

        // [퇴실] 버튼
        private void button1_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentUserID)) { MessageBox.Show("로그인 필요"); return; }

            string userId = currentUserID;
            string ticket = userTicketType[userId];
            TimeSpan timeLeft = userRemainingTimes[userId];
            string seatDisplay = label9.Text;

            // [숫자 추출] DB와 매칭하기 위해 필수
            string seatNumber = label9.Text.Replace("번", "").Replace("좌석", "").Trim();

            userInRoomStatus[currentUserID] = false;

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sqlUser = "";

                    if (ticket == "시간권")
                        sqlUser = "UPDATE User SET IsInRoom = 0, CurrentSeat = NULL, EntryTime = NULL, RemainingTimeInSeconds = @time WHERE UserId = @id";
                    else
                        sqlUser = "UPDATE User SET IsInRoom = 0, CurrentSeat = NULL, EntryTime = NULL WHERE UserId = @id";

                    MySqlCommand cmd = new MySqlCommand(sqlUser, conn);
                    cmd.Parameters.AddWithValue("@time", timeLeft.TotalSeconds);
                    cmd.Parameters.AddWithValue("@id", currentUserID);
                    cmd.ExecuteNonQuery();

                    // [좌석 비우기]
                    string sqlSeat = "UPDATE Seat SET IsOccupied = 0 WHERE SeatNumber = @seat";
                    MySqlCommand cmdSeat = new MySqlCommand(sqlSeat, conn);
                    cmdSeat.Parameters.AddWithValue("@seat", seatNumber);
                    cmdSeat.ExecuteNonQuery();
                }
                catch (Exception ex) { MessageBox.Show("퇴실 오류: " + ex.Message); return; }
            }

            MessageBox.Show("퇴실 완료");

            // 로그아웃
            userRemainingTimes.Remove(currentUserID);
            userInRoomStatus.Remove(currentUserID);
            userTicketType.Remove(currentUserID);
            ClearUserInfo();

            Form9 f = new Form9(userId, ticket, timeLeft, seatDisplay, this);
            f.Show();
        }

        // 기타
        private void btnjoin_Click(object sender, EventArgs e) { signup f = new signup(); f.ShowDialog(); }
        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentUserID)) { MessageBox.Show("로그인 필요"); return; }
            if (label15.Text == "-" || label15.Text == "00:00:00") { MessageBox.Show("시간 필요"); return; }
            Form2 f = new Form2(this); f.ShowDialog();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentUserID)) { MessageBox.Show("로그인 필요"); return; }
            if (rb1.Checked) { MessageBox.Show("시간권"); Form3 f = new Form3(this); f.ShowDialog(); }
            else if (rb2.Checked) { MessageBox.Show("정기권"); Form4 f = new Form4(this); f.ShowDialog(); }
            else MessageBox.Show("선택 필요");
        }
        private void button4_Click(object sender, EventArgs e) { Form6 f = new Form6(); f.Show(); }
        private void button7_Click(object sender, EventArgs e) { Form7 f = new Form7(); f.Show(); }

        public void ClearUserInfo()
        {
            currentUserID = null;
            label15.Text = "00:00:00";
            label9.Text = "";
            label10.Text = "";
            label3.Text = "";
            rb1.Checked = false;
            rb2.Checked = false;
            idTextBox.Text = "";
            pwTextBox.Text = "";
        }
    }
}