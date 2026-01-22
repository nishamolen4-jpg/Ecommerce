using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace CLOTH_STORE
{
    public partial class PRODUCTS : System.Web.UI.Page
    { CONNECTIONCLS OBJ = new CONNECTIONCLS();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                string STR = "SELECT CAT_ID, CAT_NAME FROM CATEGORY";
                DataSet DS = OBJ.fn_dataset(STR);
                DropDownList1.DataSource = DS;
                DropDownList1.DataTextField = "CAT_NAME";
                DropDownList1.DataValueField = "CAT_ID";
                DropDownList1.DataBind();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string P = "~/PRODUCTPHOTO/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(P));
            string STR = "INSERT INTO PRODUCT VALUES("+DropDownList1.SelectedValue+",'" + TextBox1.Text + "','" + P + "','" + TextBox2.Text + "',"+TextBox3.Text+","+TextBox4.Text+",'AVAILABLE')";
            int I = OBJ.fn_nonquery(STR);
            if (I == 1)
            {
                Label8.Visible = true;
                Label8.Text = "INSERTED SUCCESSFULLY";

            }
            else
            {
                Label8.Text = "INVALID";

            }
        }
    }
}