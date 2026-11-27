using System;
using System.Windows.Forms;

namespace ChatApp
{
    // Başlangıç penceresi: uygulamanın sunucu mu istemci mi olarak açılacağı seçilir.
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnServer_Click(object sender, EventArgs e)
        {
            ServerForm serverForm = new ServerForm();
            serverForm.Show();
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
            ClientForm clientForm = new ClientForm();
            clientForm.Show();
        }
    }
}