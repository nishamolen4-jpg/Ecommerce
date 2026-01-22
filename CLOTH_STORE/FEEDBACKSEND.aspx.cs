using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CLOTH_STORE
{
    public partial class FEEDBACKSEND : System.Web.UI.Page
    {
        CONNECTIONCLS OBJ = new CONNECTIONCLS();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string str = "insert into FEEDBACK VALUES(" + Session["reg_id"] + ",'" + TextBox1.Text + "','nil',1)";
            int i = OBJ.fn_nonquery(str);
            if(i==1)
            {
                Label1.Visible = true;
                Label1.Text = "Feedback send successfully";
            }
        }
    }
}