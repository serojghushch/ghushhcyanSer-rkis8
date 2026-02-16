using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using rkis8.DBCon;

namespace rkis8
{
    public partial class UserControlJuri: UserControl
    {
        public UserControlJuri()
        {
            InitializeComponent();
        }
        public void Fill(User user,int number)
        {
            labelName.Text = "Жюри - " + number.ToString();
            userBindingSource.DataSource = user;
        }
    }
}
