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
    public partial class VIEWSTATUS : System.Web.UI.Page
    {
        CONNECTIONCLS OBJ = new CONNECTIONCLS();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bind_grid();
            }
        }
            public void bind_grid()
            {
                string str = "SELECT PRODUCT.PRO_NAME,[ORDER].ORDER_ID,[ORDER].QUANTITY,[ORDER].SUBTOTAL,[ORDER].DATE,[ORDER].ORDER_STATUS FROM PRODUCT JOIN [ORDER] ON [ORDER].PRO_ID=PRODUCT.PRO_ID WHERE ORDER_STATUS='PAID'";
                DataSet ds = OBJ.fn_dataset(str);
                GridView1.DataSource = ds;
                GridView1.DataBind();

            }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            bind_grid();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int getId = Convert.ToInt32(GridView1.DataKeys[i].Value);
            TextBox ORDER_STATUS = (TextBox)GridView1.Rows[i].Cells[5].Controls[0];
            

            string str = "update [ORDER] SET ORDER_STATUS='"+ORDER_STATUS.Text+"' WHERE ORDER_ID=" + getId + " ";
            int I = OBJ.fn_nonquery(str);
            GridView1.EditIndex = -1;
            bind_grid();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            bind_grid();
        }
    }
    }
