using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form3 : Form
    {
        private User currentUser;
        private Button btnLogin;
        private Button btnAccount;

        public Form3()
        {
            InitializeComponent();
            InitializeNavigationButtons();
            ShowLoginButton();
        }

        public Form3(User user) : this()
        {
            currentUser = user;
            if (user != null)
            {
                ShowAccountButton();
            }
        }

        private void InitializeNavigationButtons()
        {
            btnLogin = new Button
            {
                Text = "Вход",
                Size = new Size(80, 30),
                Location = new Point(20, 20),
                BackColor = Color.FromArgb(51, 51, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.Click += btnLogin_Click;
            this.Controls.Add(btnLogin);

            btnAccount = new Button
            {
                Text = "Аккаунт",
                Size = new Size(80, 30),
                Location = new Point(20, 20),
                BackColor = Color.FromArgb(51, 51, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Visible = false
            };
            btnAccount.Click += btnAccount_Click;
            this.Controls.Add(btnAccount);
        }

        private void ShowLoginButton()
        {
            btnLogin.Visible = true;
            btnAccount.Visible = false;
        }

        private void ShowAccountButton()
        {
            btnLogin.Visible = false;
            btnAccount.Visible = true;
            if (currentUser != null)
            {
                btnAccount.Text = currentUser.login;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 loginForm = new Form1(this);
            loginForm.Show();
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            if (currentUser != null)
            {
                string userInfo = $"ID: {currentUser.id}\n" +
                        $"Логин: {currentUser.login}\n" +
                        $"Имя: {currentUser.name}\n" +
                        $"Фамилия: {currentUser.surname}";

                MessageBox.Show(userInfo, "Информация об аккаунте",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public void SetUser(User user)
        {
            currentUser = user;
            if (user != null)
            {
                ShowAccountButton();
            }
            else
            {
                ShowLoginButton();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1(this);
            form.Show();
            this.Hide();
        }

        private void label2_MouseEnter(object sender, EventArgs e)
        {
            label2.ForeColor = Color.Red;
        }

        private void label2_MouseLeave(object sender, EventArgs e)
        {
            label2.ForeColor = Color.White;
        }

        Point lastPoint;
        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }
    }
}