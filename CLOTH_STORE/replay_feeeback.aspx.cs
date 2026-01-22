using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;

namespace CLOTH_STORE
{
    public partial class replay_feeeback : System.Web.UI.Page
    { CONNECTIONCLS obj = new CONNECTIONCLS();
        private static object quot;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string STR1 = "SELECT * FROM ADMIN_REGISTERATION WHERE ADMIN_ID=" + Session["reg_id"] + "";
                SqlDataReader dr1 = obj.fn_reader(STR1);
                while (dr1.Read())
                {
                    TextBox1.Text = dr1["ADMIN_NAME"].ToString();
                    TextBox2.Text = dr1["ADMIN_EMAIL"].ToString();

                }
                string STR = "SELECT * FROM USER_REGISTER WHERE USER_ID=" + Session["user_id"] + "";
                SqlDataReader dr = obj.fn_reader(STR);
                while (dr.Read())
                {
                    TextBox3.Text = dr["USER_NAME"].ToString();
                    TextBox4.Text = "nishamolen4@gmail.com";

                }

            }


        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            SendEmail2(TextBox1.Text, TextBox2.Text, "ataz gpog rxnq zfet", TextBox3.Text, TextBox4.Text, TextBox5.Text, TextBox6.Text);
            string str = "update FEEDBACK SET REPLAY_MSG='" + TextBox6.Text + "',STATUS=0 WHERE USER_ID="+Session["user_id"]+"" ;
            obj.fn_nonquery(str);


       }
        public static void SendEmail2(string yourName, string yourGmailUserName,
string yourGmailPassword, string toName, string toEmail, string subject, string
body)

        {
            string to = toEmail; //To address
            string from = yourGmailUserName; //From address
            MailMessage message = new MailMessage(from, to);

            string mailbody = body;
            message.Subject = subject;
            message.Body = mailbody;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            SmtpClient client = new SmtpClient("smtp.gmail.com", 587); //Gmail
       
System.Net.NetworkCredential basicCredential1 = new
System.Net.NetworkCredential(yourGmailUserName, yourGmailPassword);
            client.EnableSsl = true;
            client.UseDefaultCredentials = true;
            client.Credentials = basicCredential1;
            try
            {
                client.Send(message);
            }

            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}