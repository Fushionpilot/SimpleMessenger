namespace ClientMesseger
{
    public partial class Form1 : Form
    {
        NetworkClient net = new NetworkClient();
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            net.Connect();
            string login = textBox1.Text;
            string pass = textBox2.Text;
            string request = "REGISTER|" + login + "|" + pass;

            string response = net.Send(request);

            if (response == "OK")
            {
                MessageBox.Show("user create!");
            }
            else
            {
                MessageBox.Show("register error (user may already exist)");
            }
        }
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            net.Connect();
            string login = textBox1.Text;
            string pass = textBox2.Text;
            string request = "LOGIN|" + login + "|" + pass;

            string response = net.Send(request);

            if (response == "OK")
            {
                ChatForm chat = new ChatForm(net, login);

                chat.FormClosed += ChatClosed;

                chat.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("incorrect login or password");
            }
        }

        private void ChatClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        
    }
}
