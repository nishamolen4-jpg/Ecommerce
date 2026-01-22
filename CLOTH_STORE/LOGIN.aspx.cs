using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CLOTH_STORE
{
    public partial class LOGIN : System.Web.UI.Page
    {
        CONNECTIONCLS OBJ = new CONNECTIONCLS();
        protected void Page_Load(object sender, EventArgs e)
        {
            }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string STR = "SELECT COUNT(REG_ID) FROM LOGIN WHERE USERNAME='" + TextBox1.Text + "'AND PASSWORD='" + TextBox2.Text + "'";
            string ID = OBJ.fn_scalar(STR);
            int ID1 = Convert.ToInt32(ID);
            if (ID1 == 1)
            {
                string STR1 = "SELECT REG_ID FROM LOGIN WHERE USERNAME='" + TextBox1.Text + "' AND PASSWORD='" + TextBox2.Text + "'";
                string ID2 = OBJ.fn_scalar(STR1);
                int id3 = Convert.ToInt32(ID2);
                Session["reg_id"] = id3;
                string STR3 = "SELECT LOG_TYPE FROM LOGIN WHERE USERNAME='" + TextBox1.Text + "' AND PASSWORD='" + TextBox2.Text + "'";
                string USER = OBJ.fn_scalar(STR3);
                if (USER == "ADMIN")
                {

                    Response.Redirect("ADMINHOME.aspx");
                }
                else if (USER == "USER")
                {
                    string STR5 = "SELECT USER_STATUS FROM USER_REGISTER WHERE USER_ID=" + Session["reg_id"] + "";
                    string stat = OBJ.fn_scalar(STR5);
                    if(stat=="ACTIVE")
                    {
                        Response.Redirect("USERHOME.aspx");
                    }
                    else
                    {
                        Label3.Visible = true;
                        Label3.Text = "Status pending";
                    }

                   
                }



            }



        }
    }
}