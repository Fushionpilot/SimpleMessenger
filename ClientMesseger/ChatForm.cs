using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ClientMesseger
{
    public partial class ChatForm : Form
    {
        private NetworkClient net;
        private string currentUser;

        public ChatForm(NetworkClient networkClient, string login)
        {
            InitializeComponent();
            net = networkClient;
            currentUser = login;
        }

        private void ChatForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            string to = comboBox1.Text;
            string text = textBoxSendMess.Text;

            if (string.IsNullOrEmpty(to) || string.IsNullOrEmpty(text))
            {
                MessageBox.Show("enter recipient and text");
                return;
            }

            string response = net.Send($"SEND|{currentUser}|{to}|{text}");

            if (response == "OK")
            {
                textBoxSendMess.Clear();
            }
            else
            {
                MessageBox.Show("error");
            }

            LoadMessages();

        }


        private async void LoadMessages()
        {
            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                return;
            }

            string to = comboBox1.Text;
            string response = await Task.Run(() => net.Send($"GET|{currentUser}|{to}"));

            if (response.StartsWith("ERROR"))
            {
                return;
            }

            listBox1.Items.Clear();

            if (!string.IsNullOrEmpty(response))
            {
                string[] lines = response.Split('\n');

                foreach (string msg in lines)
                {
                    if (!string.IsNullOrWhiteSpace(msg))
                    {
                        listBox1.Items.Add(msg);
                    }
                }

                if (listBox1.Items.Count > 0)
                {
                    listBox1.TopIndex = listBox1.Items.Count - 1;
                }
            }
        }

        private void LoadUsers()
        {
            string response = net.Send("USERS");

            if (!string.IsNullOrEmpty(response) && !response.StartsWith("ERROR"))
            {
                string[] users = response.Split('|');
                comboBox1.Items.Clear();
                foreach (var user in users)
                {
                    if (user != currentUser)
                    {
                        comboBox1.Items.Add(user);
                    }
                }
            }
        }
        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
