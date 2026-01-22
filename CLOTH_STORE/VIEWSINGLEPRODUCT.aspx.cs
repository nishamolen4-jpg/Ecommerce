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
    public partial class VIEWSINGLEPRODUCT : System.Web.UI.Page
    {
        CONNECTIONCLS OBJ = new CONNECTIONCLS();
       
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                string STR = "SELECT PRO_NAME,DESCRIPTION,PRO_IMAGE,PRICE FROM PRODUCT WHERE PRO_ID='" + Session["PRO_ID"] + "'";
                SqlDataReader DR = OBJ.fn_reader(STR);
                while(DR.Read())
                {
                    Label2.Text = DR["PRO_NAME"].ToString();
                    Label3.Text = DR["DESCRIPTION"].ToString();
                    Label4.Text = DR["PRICE"].ToString();
                    Image1.ImageUrl = DR["PRO_IMAGE"].ToString();
                }
                TextBox1.Text = "0";

            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {



            int Q = Convert.ToInt32(TextBox1.Text);
            int QUA = Q + 1;

            TextBox1.Text = QUA.ToString();
            
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            if(Convert.ToInt32(TextBox1.Text)>0)
            {
                int Q = Convert.ToInt32(TextBox1.Text);
                int QUA = Q - 1;
                TextBox1.Text = QUA.ToString();
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Response.Redirect("USERHOME.aspX");
        }

        protected void Button3_Click(object sender, EventArgs e)
        { string STR1= "SELECT STOCK,PRICE FROM PRODUCT WHERE  PRO_ID='" + Session["PRO_ID"] + "'";
            string S = OBJ.fn_scalar(STR1);
            int STOCK = Convert.ToInt32(S);
            if(STOCK>= Convert.ToInt32(TextBox1.Text))
            {
                int Q = Convert.ToInt32(TextBox1.Text);
                int PRICE = Convert.ToInt32(Label4.Text);
              int   subtotal = Q * PRICE;
                string STR2 = "INSERT INTO CART_TABLE VALUES("+ Session["reg_id"] + "," + Session["PRO_ID"] + "," + TextBox1.Text + "," + subtotal + ",'1')";
                int I = OBJ.fn_nonquery(STR2);
                if(I==1)
                {
                    Label7.Text = "ADDED SUCCESSFULLY";

                }
                
            }
            else
            {
                Label7.Text = "INVALID";

            }

        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            Response.Redirect("viewcart.aspx");
        }
    }
}