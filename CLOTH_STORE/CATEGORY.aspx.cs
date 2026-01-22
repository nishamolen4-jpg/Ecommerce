using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CLOTH_STORE
{
    public partial class CATEGORY : System.Web.UI.Page
    { CONNECTIONCLS OBJ = new CONNECTIONCLS();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string P= "~/CATEGORYPHOTO/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(P));
            string STR = "INSERT INTO CATEGORY VALUES('" + TextBox1.Text + "','" + P + "','" + TextBox2.Text + "','AVAILABLE')";
            int I = OBJ.fn_nonquery(STR);
            if(I==1)
            {
                Label4.Visible = true;
                Label4.Text = "INSERTED SUCCESSFULLY";

            }
            else
            {
                Label4.Text = "INVALID";

            }

        }
    }
}