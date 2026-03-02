using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using practica10.FolderName;

namespace practica10.FolderName
{
    public partial class Form1AddUsers : Form
    {
        public Form1AddUsers()
        {
            InitializeComponent();
        }
        ModelEF model = new ModelEF();
        void StartLoad()
        {
            dataGridView1.DataSource = model.UsersHash.ToList();
        }
        private void Form1AddUsers_Load(object sender, EventArgs e)
        {
            StartLoad();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == " " ||
            textBox2.Text == " " ||
            textBox3.Text == " ")
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            UsersHash usersHash = new UsersHash();
            usersHash.Login = textBox1.Text;
            usersHash.Password = textBox2.Text;
            usersHash.FirstName = textBox3.Text;
            try
            {
                model.UsersHash.Add(usersHash);
                model.SaveChanges();
            }
            catch (Exception ex)
            { 
            MessageBox.Show(ex.Message);
                return;
            }
            finally
            {
                StartLoad();    
            }
            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            MessageBox.Show("Данные обновлены");
        }

        private void buttonAutorization_Click(object sender, EventArgs e)
        {
           Form2 form2 = new Form2();
            form2.ShowDialog();
        }
    }
}
