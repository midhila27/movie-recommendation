using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace project3
{
    public partial class Login : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Movies;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string users = TextBox1.Text;
            string pass = TextBox2.Text;
            SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Movies;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("select*from Users where Username=@u AND Password=@p", con);
            cmd.Parameters.AddWithValue("@u", users);
            cmd.Parameters.AddWithValue("@p", pass);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())

            {
                bool isAdmin = Convert.ToBoolean(reader ["isAdmin"]);
                Label3.Text = "Login Successful";
                if (isAdmin)
                {
                    Response.Redirect("Admin.aspx");
                }
                else
                {
                    Response.Redirect("Movie.aspx");
                }
            }
            else
            {
                Label3.Text = "Invalid username or password";
            }
            con.Close();

        }
    }
}