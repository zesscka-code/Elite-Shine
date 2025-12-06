using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        private Form3 mainForm;

        public Form1()
        {
            InitializeComponent();
            InitializeForm();
        }

        public Form1(Form3 mainForm) : this()
        {
            this.mainForm = mainForm;
        }

        private void InitializeForm()
        {
            this.textBox2.AutoSize = false;
            this.textBox2.Size = new Size(this.textBox1.Size.Width, 40);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String loginUser = textBox1.Text;
            String passUser = textBox2.Text;

            DB db = new DB();
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `login` = @uL AND `pass` = @uP", db.getConnection());
            command.Parameters.Add("@uL", MySqlDbType.VarChar).Value = loginUser;
            command.Parameters.Add("@uP", MySqlDbType.VarChar).Value = passUser;

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                User user = new User
                {
                    id = Convert.ToInt32(table.Rows[0]["id"]),
                    login = table.Rows[0]["login"].ToString(),
                    pass = table.Rows[0]["pass"].ToString(),
                    name = table.Rows[0]["name"]?.ToString() ?? "",
                    surname = table.Rows[0]["surname"]?.ToString() ?? ""
                };

                if (mainForm != null)
                {
                    mainForm.SetUser(user);
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    Form3 newMainForm = new Form3(user);
                    newMainForm.Show();
                    this.Hide();
                }

                MessageBox.Show("Вы успешно авторизовались!", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка авторизации",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 registerForm = new Form2();
            registerForm.Show();
        }

        Point lastPoint1;
        private void panel2_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint1.X;
                this.Top += e.Y - lastPoint1.Y;
            }
        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint1 = new Point(e.X, e.Y);
        }

        private void label6_Click_1(object sender, EventArgs e)
        {
            this.Hide();

            if (mainForm != null)
            {
                mainForm.Show();
            }
            else
            {
                Form3 newMainForm = new Form3();
                newMainForm.Show();
            }
        }

        private void label6_MouseEnter_1(object sender, EventArgs e)
        {
            label6.ForeColor = Color.Red;
        }

        private void label6_MouseLeave_1(object sender, EventArgs e)
        {
            label6.ForeColor = Color.White;
        }
    }
}