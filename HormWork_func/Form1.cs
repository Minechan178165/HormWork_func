using System;
using System.Windows.Forms;

namespace HormWork_func
{
    public partial class Form1 : Form
    {
        // Func デリゲートの定義（2つの int を受け取り、int を返す）
        private Func<int, int, int> addFunc;

        public Form1()
        {
            InitializeComponent();

            // 加算処理を Func に代入
            addFunc = (a, b) => a + b;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // TextBox から数値を取得
                int num1 = int.Parse(textBox1.Text);
                int num2 = int.Parse(textBox2.Text);

                // Func を使って加算
                int result = addFunc(num1, num2);

                // 結果を Label に表示
                label1.Text = $"結果: {result}";
            }
            catch (FormatException)
            {
                label1.Text = "数値を正しく入力してください。";
            }
        }
    }
}