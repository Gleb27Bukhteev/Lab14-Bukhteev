using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab14.DBCon;

namespace Lab14
{
    public partial class UserControJuri : UserControl
    {
        public UserControJuri()
        {
            InitializeComponent();
        }

        public void Fill(User user, int number)
        {
            labelName.Text = "Жюри - " + number.ToString();
            userBindingSource.DataSource = user;
        }

        private void UserControJuri_Load(object sender, EventArgs e)
        {

        }

        private void patronymicLabel_Click(object sender, EventArgs e)
        {

        }

        private void patronymicTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void userBindingNavigator_RefreshItems(object sender, EventArgs e)
        {

        }

        private void userBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }
    }
}
