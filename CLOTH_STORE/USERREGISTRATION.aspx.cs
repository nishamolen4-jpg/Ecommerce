using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CLOTH_STORE
{
    public partial class USERREGISTRATION : System.Web.UI.Page
    {
        CONNECTIONCLS OBJ = new CONNECTIONCLS();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string REGISTER_ID = "SELECT MAX(REG_ID) FROM LOGIN ";
            string ID = OBJ.fn_scalar(REGISTER_ID);
            int ID1 = Convert.ToInt32(ID);
            int REG_ID = 0;
            if (ID1 == 0)
            {
                REG_ID = 1;
            }
            else
            {
                REG_ID = Convert.ToInt32(ID);
                REG_ID = REG_ID + 1;
            }

            string STR = "INSERT INTO USER_REGISTER VALUES (" + REG_ID + ",'" + TextBox1.Text + "'," + TextBox2.Text + ",'" + TextBox3.Text + "'," + TextBox6.Text + ",'" + RadioButtonList1.Text + "','" + TextBox4.Text + "'," + TextBox5.Text + ",'ACTIVE','" + DropDownList1.SelectedItem.Text + "','" + DropDownList2.SelectedItem.Text + "')";
            int I = OBJ.fn_nonquery(STR);
            if (I == 1)
            {
                string STR1 = "INSERT INTO LOGIN VALUES (" + REG_ID + ",'" + TextBox7.Text + "','" + TextBox8.Text + "','USER')";
                int j = OBJ.fn_nonquery(STR1);
                if (j == 1 && I == 1)
                {
                    Label7.Visible = true;
                    Label7.Text = "REGISTERED SUCCESSFULLY";
                }
                else
                {
                    Label7.Text = "INVALID";
                }

            }
        }
    }
}