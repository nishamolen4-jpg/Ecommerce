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
    public partial class viewbill : System.Web.UI.Page
    {
        CONNECTIONCLS obj = new CONNECTIONCLS();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string str1 = "SELECT USER_REGISTER.USER_NAME,USER_REGISTER.USER_ADDRESS,USER_REGISTER.USEER_PHONE,USER_REGISTER.LOCATION, USER_REGISTER.PINCODE,USER_REGISTER.STATE,USER_REGISTER.DISTRICT, BILLTB.GRAND_TOTAL, BILLTB.DATE FROM USER_REGISTER JOIN BILLTB ON USER_REGISTER.USER_ID = BILLTB.USER_ID WHERE BILLTB.USER_ID = "+ Session["reg_id"] + "";;
                SqlDataReader DR = obj.fn_reader(str1);
                while(DR.Read())
                {
                    Label1.Text = DR["USER_NAME"].ToString();
                    Label2.Text = DR["USER_ADDRESS"].ToString();
                    Label3.Text = DR["LOCATION"].ToString();
                    Label4.Text = DR["PINCODE"].ToString();
                    Label6.Text = DR["STATE"].ToString();
                    Label5.Text = DR["DISTRICT"].ToString();
                    Label7.Text = DR["USEER_PHONE"].ToString();
                    Label8.Text = DR["GRAND_TOTAL"].ToString();
                    Label9.Text = DR["DATE"].ToString();

                }
                string str = "SELECT PRODUCT.PRO_NAME, PRODUCT.PRICE,CART_TABLE.QUANTITY,CART_TABLE.SUBTOTAL FROM PRODUCT JOIN CART_TABLE ON PRODUCT.PRO_ID = CART_TABLE.PRO_ID where USER_ID=" + Session["reg_id"] + "";
                DataSet ds = obj.fn_dataset(str);
                GridView1.DataSource = ds;
                GridView1.DataBind();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("ACOUNTDETAILS.aspx");
        }
    }
}