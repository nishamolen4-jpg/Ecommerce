using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace CLOTH_STORE
{ 
    public partial class EDITPRODUCT : System.Web.UI.Page
    {
        CONNECTIONCLS OBJ = new CONNECTIONCLS();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            { bind_grid(); }

        }
        public void bind_grid()
        {
            string g = "select * from PRODUCT";
            DataSet DS = OBJ.fn_dataset(g);
            GridView1.DataSource = DS;
            GridView1.DataBind();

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

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int getId = Convert.ToInt32(GridView1.DataKeys[i].Value);
            TextBox des = (TextBox)GridView1.Rows[i].Cells[6].Controls[0];
            TextBox PRIC= (TextBox)GridView1.Rows[i].Cells[7].Controls[0];
            TextBox STOC = (TextBox)GridView1.Rows[i].Cells[8].Controls[0];
            TextBox STA = (TextBox)GridView1.Rows[i].Cells[9].Controls[0];

            FileUpload fa = (FileUpload)GridView1.Rows[i].Cells[4].FindControl("FileUpload1");
            string P = "";
            if (fa.HasFile)
            {
                P = "~/PRODUCTPHOTO/" + fa.FileName;
                fa.SaveAs(MapPath(P));

            }


            string str = "update PRODUCT SET DESCRIPTION ='" + des.Text + "',PRICE="+PRIC.Text+",STOCK="+STOC.Text+",STATUS='" + STA.Text + "',PRO_IMAGE='" + P + "' WHERE PRO_ID=" + getId + "";
            int I = OBJ.fn_nonquery(str);
            GridView1.EditIndex = -1;
            bind_grid();
        }
    }
}