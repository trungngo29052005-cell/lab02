using System;

using System.Collections.Generic;

using System.ComponentModel;

using System.Data;

using System.Diagnostics;

using System.Drawing;

using System.Linq;

using System.Text;

using System.Threading.Tasks;

using System.Windows.Forms;



namespace lab02_01

{

    [DebuggerDisplay("{" + nameof(GetDebuggerDisplay) + "(),nq}")]

    public partial class Form1 : Form

    {

        public Form1()

        {

            InitializeComponent();

        }



        private void Form1_Load(object sender, EventArgs e)

        {



        }



        // Bổ sung phương thức GetDebuggerDisplay để giải quyết lỗi tiềm ẩn từ thuộc tính [DebuggerDisplay]

        private string GetDebuggerDisplay()

        {

            return ToString();

        }



        private void btnAdd_Click_Click(object sender, EventArgs e)

        {

            try

            {

                // Viết xử lý tính tổng trong sự kiện Add_click

                float number1 = float.Parse(txtNumber1.Text);

                float number2 = float.Parse(txtNumber2.Text);

                float result = number1 + number2;

                txtAnswer.Text = result.ToString();

            }

            catch (Exception ex) //Khi gặp bất kỳ lỗi nào sẽ vào catch

            {

                MessageBox.Show(ex.Message);

            }

        }



        private void btnSub_Click(object sender, EventArgs e)

        {

            try

            {

                // Xử lý sự kiện trừ 2 số (Logic này đã đúng)

                float number1 = float.Parse(txtNumber1.Text);

                float number2 = float.Parse(txtNumber2.Text);



                float result = number1 - number2;



                txtAnswer.Text = result.ToString();

            }

            catch (Exception ex)

            {

                // Khi gặp bất kỳ lỗi nào (ví dụ: lỗi định dạng số) sẽ vào catch

                MessageBox.Show(ex.Message);

            }

        }



        private void btnMul_Click(object sender, EventArgs e)

        {

            try

            {

                // Xử lý sự kiện nhân 2 số

                float number1 = float.Parse(txtNumber1.Text);

                float number2 = float.Parse(txtNumber2.Text);



                float result = number1 * number2; // Phép nhân



                txtAnswer.Text = result.ToString();

            }

            catch (Exception ex)

            {

                // Khi gặp bất kỳ lỗi nào sẽ vào catch

                MessageBox.Show(ex.Message);

            }

        }



        private void btnDiv_Click(object sender, EventArgs e)
        {
            try
            {
                // Xử lý sự kiện chia 2 số
                float number1 = float.Parse(txtNumber1.Text);
                float number2 = float.Parse(txtNumber2.Text);

                // KIỂM TRA CHIA CHO 0
                if (number2 == 0)
                {
                    MessageBox.Show("Lỗi: Không thể chia cho 0. Vui lòng nhập lại số thứ hai.");
                    txtAnswer.Text = "Lỗi chia 0"; // Hiển thị thông báo lỗi trên ô kết quả
                    return; // Thoát khỏi hàm để không thực hiện phép chia
                }

                float result = number1 / number2; // Phép chia

                txtAnswer.Text = result.ToString();
            }
            catch (Exception ex)
            {
                // Xử lý lỗi nhập liệu không phải là số
                MessageBox.Show(ex.Message);
            }
        }

        // 🗑️ PHƯƠNG THỨC MỚI: XÓA DỮ LIỆU
        private void btnClear_Click(object sender, EventArgs e)
        {
            // Đặt các TextBoxes về chuỗi rỗng
            txtNumber1.Text = string.Empty;
            txtNumber2.Text = string.Empty;
            txtAnswer.Text = string.Empty;

            // Đặt con trỏ về ô nhập số thứ nhất
            txtNumber1.Focus();
        }

        private void txtNumber1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNumber2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}