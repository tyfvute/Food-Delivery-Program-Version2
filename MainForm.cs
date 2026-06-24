using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FoodDeliveryVersion2
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormClients FormClients = new FormClients();
            FormClients.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormMenu FormMenu = new FormMenu();
            FormMenu.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormDeliverers FormDeliverers = new FormDeliverers();
            FormDeliverers.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormRestaurants FormRestaurants = new FormRestaurants();
            FormRestaurants.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FormOrders FormOrders = new FormOrders();
            FormOrders.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            FormCompositionOrders FormCompositionOrders = new FormCompositionOrders();
            FormCompositionOrders.Show();
        }
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            System.Diagnostics.Process.GetCurrentProcess().Kill();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Если в глобальной переменной авторизации записан НЕ Admin, прячем кнопку пользователей намертво
            if (LoginForm.UserRole != "Admin")
            {
                button7.Visible = false;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            FormUsers FormUsers = new FormUsers();
            FormUsers.Show();
        }
    }
}
