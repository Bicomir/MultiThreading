namespace OffloadTask
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            //Thread.Sleep(2000);
            //label1.Text = "First Message";
            // 线程长时间运行，UI界面会卡死，无法响应用户操作
            Thread thread = new Thread(() => ShowMessage("First Message", 3000));
            thread.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Thread thread = new Thread(() => ShowMessage("Second Message", 5000));
            thread.Start();
        }

        private void ShowMessage(string message, int delay)
        {
            Thread.Sleep(delay);
            label1.Text = message;
        }
    }
}
