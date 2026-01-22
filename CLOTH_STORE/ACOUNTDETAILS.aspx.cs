using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CLOTH_STORE
{
    public partial class ACOUNTDETAILS : System.Web.UI.Page
    { CONNECTIONCLS obj = new CONNECTIONCLS();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string str = "insert into ACCOUNT values(" + Session["reg_id"] + ",'" + TextBox5.Text + "','" + TextBox3.Text + "'," + TextBox4.Text + ")";
            int I = obj.fn_nonquery(str);
            if (I == 1)
            {
                Label1.Visible = true;
                Label1.Text = "inserted successfully";
            }
            else
            {
                Label1.Text = "invalid";
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("PAYMENT.aspx");
        }
    }
}