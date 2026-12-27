namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            // 每次計算前先清空 ListBox 裡的舊資料
            lstDetail.Items.Clear();

            // [新增] 先宣告商品金額與付款金額變數
            int price;
            int paid;

            // [修改] 改用 int.TryParse 檢查輸入是否為整數（空白或非數字都會回傳 false，不會當機）
            if (!int.TryParse(txtPrice.Text, out price) || !int.TryParse(txtPaid.Text, out paid))
            {
                // [新增] 若任一欄輸入錯誤，跳出提示視窗提醒使用者
                MessageBox.Show("請輸入正確的整數金額！");
                // [新增] 將找零文字重設，避免留著上一次的結果
                lblChange.Text = "應找：0 元";
                // [新增] 提早結束這個事件，不繼續往下算
                return;
            }

            // 宣告找零變數，計算付款減去商品金額
            int change = paid - price;

            // 判斷付款是否足夠（找零小於 0 代表錢不夠）
            if (change < 0)
            {
                // 若付款不足，顯示還差多少元
                lblChange.Text = "金額不足，還差：" + (-change) + " 元";
            }
            // 否則代表付款足夠
            else
            {
                // 在 lblChange 顯示應找零金額
                lblChange.Text = "應找：" + change + " 元";

                // 建立整數陣列，由大到小存放各種面額
                int[] units = { 1000, 500, 100, 50, 10, 5, 1 };
                // 用一個變數記錄「還沒找完的剩餘金額」，避免改到原本的 change
                int remain = change;

                // 用 for 迴圈從第一個元素（1000）一路跑到最後一個（1）
                for (int i = 0; i < units.Length; i++)
                {
                    // 用除法算出目前這種面額需要幾張（或幾枚）
                    int count = remain / units[i];
                    // 用餘數算出扣掉這種面額後，還剩下多少錢
                    remain = remain % units[i];

                    // 判斷張數大於 0 才加到 lstDetail 裡
                    if (count > 0)
                    {
                        // 依照「面額 元 × 張數」的格式新增一列到清單
                        lstDetail.Items.Add(units[i] + " 元 × " + count);
                    }
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // 清空商品金額輸入框的文字
            txtPrice.Clear();
            // 清空客人付款輸入框的文字
            txtPaid.Clear();
            // 將應找零金額的標籤重設回「應找：0 元」
            lblChange.Text = "應找：0 元";
            // 清空找零明細清單裡的所有項目
            lstDetail.Items.Clear();
        }
    }
}

