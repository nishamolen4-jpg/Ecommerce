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
    public partial class viewcart : System.Web.UI.Page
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
                string STR = "SELECT * FROM PRODUCT INNER JOIN CART_TABLE ON PRODUCT.PRO_ID = CART_TABLE.PRO_ID WHERE USER_ID = " + Session["reg_id"] + "";
                DataSet DS = OBJ.fn_dataset(STR);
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
            TextBox QUANTITY = (TextBox)GridView1.Rows[i].Cells[4].Controls[0];
            TextBox PRICE = (TextBox)GridView1.Rows[i].Cells[3].Controls[0];
            int SUBTOTAL = Convert.ToInt32(PRICE.Text) * Convert.ToInt32(QUANTITY.Text);

            string str = "update CART_TABLE SET QUANTITY =" + QUANTITY.Text + ",SUBTOTAL="+SUBTOTAL+" WHERE CART_ID=" + getId + " ";
            int I = OBJ.fn_nonquery(str);
            GridView1.EditIndex = -1;
            bind_grid();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int i = e.RowIndex;
            int getId = Convert.ToInt32(GridView1.DataKeys[i].Value);
            string STR = "DELETE FROM CART_TABLE WHERE CART_ID=" + getId + "";
            int I = OBJ.fn_nonquery(STR);
            GridView1.EditIndex = -1;
            bind_grid();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string str = "select PRO_ID FROM CART_TABLE WHERE USER_ID=" + Session["reg_id"] + " and CART_STATUS=1";
            SqlDataReader dr = OBJ.fn_reader(str);
            List<int> productid = new List<int>();
            while (dr.Read())
            {
                productid.Add(Convert.ToInt32(dr["PRO_ID"]));
            }
            foreach(int PID in productid)
            {
                string str1 = "select * from CART_TABLE where USER_ID=" + Session["reg_id"] + " and  PRO_ID=" + PID + "";
                int qua = 0;
                int sub = 0;
                SqlDataReader dr1 = OBJ.fn_reader(str1);
                while (dr1.Read())
                {
                    qua = Convert.ToInt32(dr1["QUANTITY"]);
                    sub= Convert.ToInt32(dr1["SUBTOTAL"]);
                }
                string STR2 = "insert into [ORDER] values (" + Session["reg_id"] + "," + PID + "," + qua + "," + sub + ",'" + DateTime.Now + "','order')";
                int i = OBJ.fn_nonquery(STR2);
                string str4= "update CART_TABLE SET CART_STATUS=0 WHERE USER_ID=" + Session["reg_id"] + "and PRO_ID=" + PID + "";
                int up = OBJ.fn_nonquery(str4);
            }
            string STR5 = "SELECT SUM(SUBTOTAL) FROM [ORDER]";
            int GRAND = Convert.ToInt32(OBJ.fn_scalar(STR5));
            string str3 = "insert into BILLTB values("+Session["reg_id"]+","+GRAND+",'"+DateTime.Now+"')";
            int iI = OBJ.fn_nonquery(str3);
            Response.Redirect("viewbill.aspx");
        }
    }
    }
