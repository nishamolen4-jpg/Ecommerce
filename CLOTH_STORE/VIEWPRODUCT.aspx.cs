using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace CLOTH_STORE
{
    public partial class VIEWPRODUCT : System.Web.UI.Page
    {
        CONNECTIONCLS obj = new CONNECTIONCLS();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string str = "select * FROM PRODUCT WHERE CAT_ID='"+Session["CAT_ID"]+"'";
                DataSet ds = obj.fn_dataset(str);
                DataList1.DataSource = ds;
                DataList1.DataBind();

            }
        }

        protected void ImageButton1_Command(object sender, CommandEventArgs e)
        {
            int ID = Convert.ToInt32(e.CommandArgument);
            Session["PRO_ID"] = ID;
            
            Response.Redirect("VIEWSINGLEPRODUCT.aspx");
        }
    }
}