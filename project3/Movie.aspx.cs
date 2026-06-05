using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace project3
{
    public partial class Movie : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        internal void Show()
        {
            throw new NotImplementedException();
        }


        protected void Button1_Click(object sender, EventArgs e)
        {
            string lang = DropDownList1.Text;
            string genre = DropDownList2.Text;
            SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Movies;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("select M.Moviename,M.MovieID from Movies M JOIN Ratings R ON M.MovieID=R.MovieId where Language=@l AND Genre=@g ORDER BY R.Ratings DESC", con);
            cmd.Parameters.AddWithValue("@l", lang);
            cmd.Parameters.AddWithValue("@g", genre);
            if ((lang == "Select") || (genre == "Select"))
            {
                Label3.Text = "Select language or genre";
            }
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);


            if (dt.Rows.Count > 0)
            {
                GridView1.DataSource = dt;
                GridView1.DataBind();
                Label4.Text = "";
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
                Label4.Text = "No movies found for this selection.";
            }
        }
    }
}
