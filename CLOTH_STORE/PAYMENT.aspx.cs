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
    public partial class PAYMENT : System.Web.UI.Page
    {
        CONNECTIONCLS obj = new CONNECTIONCLS();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            PAYINGSERVICE.ServiceClient OB = new PAYINGSERVICE.ServiceClient();
            //  ACCO_BALACESERVICE.ServiceClient OB = new ACCO_BALACESERVICE.ServiceClient();
            string BAL_AMT = OB.Balance_check(TextBox1.Text);
            Label1.Text = BAL_AMT;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string userid = Session["reg_id"].ToString();
            UPDATESERVICE.ServiceClient OB1 = new UPDATESERVICE.ServiceClient();
            OB1.Update_bal(TextBox1.Text, userid);
            Label2.Visible = true;
            Label2.Text = "PAYMENT SUCCESSFULL";
            string ST = "SELECT PRO_ID FROM [ORDER] WHERE USER_ID=" + Session["reg_id"] + " and ORDER_STATUS='order'";
            List<int> productid = new List<int>();
            SqlDataReader dr = obj.fn_reader(ST);
            while (dr.Read())
            {
                productid.Add(Convert.ToInt32(dr["PRO_ID"]));
            }
            foreach (int PID in productid)
            {
                string strr = "update [ORDER] SET ORDER_STATUS='PAID' WHERE USER_ID=" + Session["reg_id"] + " and PRO_ID=" + PID + "";
                obj.fn_nonquery(strr);
                string STT = "SELECT STOCK FROM PRODUCT WHERE PRO_ID=" + PID + "";
                int STOCK = Convert.ToInt32(obj.fn_scalar(STT));
                string STR1 = "SELECT QUANTITY FROM [ORDER] WHERE USER_ID=" + Session["reg_id"] + " and PRO_ID=" + PID + "";
                int QUANTITY = Convert.ToInt32(obj.fn_scalar(STR1));
                int NEWSTOCK = STOCK - QUANTITY;
                string up = "update PRODUCT SET STOCK=" + NEWSTOCK + " WHERE PRO_ID=" + PID + "";
                obj.fn_nonquery(up);



            }

        }

    }
}