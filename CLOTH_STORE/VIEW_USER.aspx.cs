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
    public partial class VIEW_USER : System.Web.UI.Page
    {
        CONNECTIONCLS OBJ = new CONNECTIONCLS();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            { bind_grid(); }
            
            
        }
        public void bind_grid()
        {
            string str = "select * from USER_REGISTER";

            DataSet DS = OBJ.fn_dataset(str);
            GridView1.DataSource = DS;
            GridView1.DataBind();

        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int getId = Convert.ToInt32(GridView1.DataKeys[i].Value);
            TextBox status = (TextBox)GridView1.Rows[i].Cells[9].Controls[0];
            string str = "update USER_REGISTER SET USER_STATUS='"+status.Text+"' WHERE USER_ID=" + getId + "";
            int I = OBJ.fn_nonquery(str);
            GridView1.EditIndex = -1;
            bind_grid();

        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            bind_grid();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            bind_grid();
        }
    }
}