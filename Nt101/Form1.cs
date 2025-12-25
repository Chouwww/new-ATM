using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Playfair
{
    public partial class form : Form
    {
        // Khởi tạo Form

        public form()
        {
            InitializeComponent();
            SetupMatrixGrid();
            UpdateMatrixDisplay(); 
        }

        // Hàm cài đặt giao diện bảng 5x5
        private void SetupMatrixGrid()
        {
            dgvMatrix.Columns.Clear();
            // Tạo 5 cột
            for (int i = 0; i < 5; i++)
            {
                dgvMatrix.Columns.Add("c" + i, "");
                dgvMatrix.Columns[i].Width = 45; // Độ rộng cột
            }
            // Căn giữa chữ
            dgvMatrix.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMatrix.RowTemplate.Height = 40;
        }

        // Sự kiện: Khi nhấn nút Mã hóa
        

        // Sự kiện: Khi nhấn nút Giải mã
        

        // Sự kiện: Khi thay đổi text trong ô Key -> Cập nhật ma trận ngay
       

        // Hàm xử lý chính gọi thuật toán
        private void PerformCipher(bool encrypt)
        {
            try
            {
                string key = txtKey.Text;
                string input = txtInput.Text;
                if (string.IsNullOrEmpty(key)) { MessageBox.Show("Vui lòng nhập Key"); return; }

                PlayfairCipher cipher = new PlayfairCipher(key);
                txtOutput.Text = cipher.ProcessText(input, encrypt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Hàm vẽ lại ma trận lên bảng (DataGridView)
        private void UpdateMatrixDisplay()
        {
            string key = txtKey.Text;
            // Nếu key rỗng thì dùng mặc định để không lỗi
            if (string.IsNullOrEmpty(key)) key = "KEYWORD";

            PlayfairCipher cipher = new PlayfairCipher(key);
            char[,] matrix = cipher.GetMatrix();

            dgvMatrix.Rows.Clear();
            for (int r = 0; r < 5; r++)
            {
                string[] rowData = new string[5];
                for (int c = 0; c < 5; c++)
                {
                    rowData[c] = matrix[r, c].ToString();
                }
                dgvMatrix.Rows.Add(rowData);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            PerformCipher(true);
        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            PerformCipher(false);
        }

        private void txtKey_TextChanged(object sender, EventArgs e)
        {
            UpdateMatrixDisplay();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            sfd.Title = "Lưu file";
            sfd.FileName = "output.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.IO.File.WriteAllText(sfd.FileName, txtOutput.Text);
                    MessageBox.Show("Lưu file thành công");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không lưu được file: " + ex.Message);
                }
            }
        }


        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            ofd.Title = "Mở file";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    txtInput.Text = System.IO.File.ReadAllText(ofd.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không mở được file: " + ex.Message);
                }
            }
        }

    }

    // --- LỚP XỬ LÝ THUẬT TOÁN (LOGIC) ---
    public class PlayfairCipher
    {
        private char[,] matrix;

        public PlayfairCipher(string key)
        {
            matrix = GenerateMatrix(key);
        }

        public char[,] GetMatrix() => matrix;

        private char[,] GenerateMatrix(string key)
        {
            string alphabet = "ABCDEFGHIKLMNOPQRSTUVWXYZ"; // J gộp vào I
            key = key.ToUpper().Replace("J", "I");

            List<char> used = new List<char>();

            // 1. Thêm các ký tự trong Key
            foreach (char c in key)
            {
                if (!used.Contains(c) && alphabet.Contains(c))
                    used.Add(c);
            }

            // 2. Thêm các ký tự còn lại trong bảng chữ cái
            foreach (char c in alphabet)
            {
                if (!used.Contains(c))
                    used.Add(c);
            }

            // 3. Đổ vào ma trận 5x5
            char[,] m = new char[5, 5];
            for (int i = 0; i < 25; i++)
            {
                m[i / 5, i % 5] = used[i];
            }
            return m;
        }

        private Tuple<int, int> FindPosition(char c)
        {
            for (int r = 0; r < 5; r++)
            {
                for (int col = 0; col < 5; col++)
                {
                    if (matrix[r, col] == c) return Tuple.Create(r, col);
                }
            }
            return null; // Không tìm thấy
        }

        // Hàm Modulo chuẩn cho số âm (C# % trả về âm, ta cần dương)
        private int Mod(int x, int m)
        {
            return (x % m + m) % m;
        }

        public string ProcessText(string text, bool encrypt)
        {
            text = text.ToUpper().Replace("J", "I");

            // Lọc bỏ ký tự lạ, chỉ giữ A-Z
            StringBuilder cleanSb = new StringBuilder();
            foreach (char c in text)
            {
                if (c >= 'A' && c <= 'Z') cleanSb.Append(c);
            }
            string cleanText = cleanSb.ToString();

            // Tạo cặp ký tự (Digraphs)
            List<string> pairs = new List<string>();
            int i = 0;
            while (i < cleanText.Length)
            {
                char a = cleanText[i];
                char b = 'X'; // Mặc định ký tự đệm là X

                if (i + 1 < cleanText.Length)
                    b = cleanText[i + 1];

                if (a == b)
                {
                    pairs.Add("" + a + 'X'); // Chèn X vào giữa 2 ký tự giống nhau
                    i++;
                }
                else
                {
                    pairs.Add("" + a + b);
                    i += 2;
                }
            }

            // Mã hóa/Giải mã từng cặp
            StringBuilder result = new StringBuilder();
            foreach (var p in pairs)
            {
                var pos1 = FindPosition(p[0]);
                var pos2 = FindPosition(p[1]);

                int r1 = pos1.Item1, c1 = pos1.Item2;
                int r2 = pos2.Item1, c2 = pos2.Item2;

                int shift = encrypt ? 1 : -1; // Mã hóa +1, Giải mã -1

                if (r1 == r2) // Cùng hàng
                {
                    result.Append(matrix[r1, Mod(c1 + shift, 5)]);
                    result.Append(matrix[r2, Mod(c2 + shift, 5)]);
                }
                else if (c1 == c2) // Cùng cột
                {
                    result.Append(matrix[Mod(r1 + shift, 5), c1]);
                    result.Append(matrix[Mod(r2 + shift, 5), c2]);
                }
                else // Hình chữ nhật (góc đối diện)
                {
                    result.Append(matrix[r1, c2]);
                    result.Append(matrix[r2, c1]);
                }
            }
            return result.ToString();
        }
    }
}
