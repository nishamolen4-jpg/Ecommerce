using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace CLOTH_STORE
{
    public partial class VIEWFEEDBACK : System.Web.UI.Page
    {
        CONNECTIONCLS OBJ = new CONNECTIONCLS();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            { bind_grid(); }
        }
        public void bind_grid()
        {
            string str = "select * from FEEDBACK JOIN USER_REGISTER ON FEEDBACK.USER_ID=USER_REGISTER.USER_ID WHERE STATUS=1";
            DataSet ds = OBJ.fn_dataset(str);
            GridView1.DataSource = ds;
            GridView1.DataBind();

        }
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int ID = Convert.ToInt32(e.CommandArgument);
            Session["user_id"] = ID;
            Response.Redirect("replay_feeeback.aspx");

        }
    }
}
