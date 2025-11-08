using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace client_udp_async_app
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            //1. Реалізувати клієнта UDP
            //2. Реалізувати метод відправки messege
            //Зберігати історію чата в базі даних.
            //Якщо користувач вийшов з додатка, та вирішив зайти
            //пізніше, то він повинен побачити всі messages із
            //Бази даних
        }
    }
}
