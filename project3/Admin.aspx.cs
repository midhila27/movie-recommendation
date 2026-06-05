using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace project3
{
    public partial class Admin : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Movies;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            con.Open();
            string id = TextBox1.Text;
            string name = TextBox2.Text;
            string lang = TextBox3.Text;
            string genre = TextBox4.Text;
            string dir = TextBox5.Text;
            string act = TextBox6.Text;
            double rate = 0;
            SqlCommand cmd = new SqlCommand("insert into Movies values(@i,@n,@l,@g,@d,@a)", con);
            SqlCommand rcmd = new SqlCommand("insert into Ratings values(@i,@n,@r)", con);
            cmd.Parameters.AddWithValue("@i", id);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@l", lang);
            cmd.Parameters.AddWithValue("@g", genre);
            cmd.Parameters.AddWithValue("@d", dir);
            cmd.Parameters.AddWithValue("@a", act);
            rcmd.Parameters.AddWithValue("@i", id);
            rcmd.Parameters.AddWithValue("@n", name);
            rcmd.Parameters.AddWithValue("@r", rate);
            cmd.ExecuteNonQuery();
            rcmd.ExecuteNonQuery();
            Label7.Text = "Movie added Successfully";
            con.Close();

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            con.Open();
            string id = TextBox1.Text;
            string name = TextBox2.Text;
            string lang = TextBox3.Text;
            string genre = TextBox4.Text;
            string dir = TextBox5.Text;
            string act = TextBox6.Text;
            double rate = 0;
            SqlCommand cmd = new SqlCommand("delete from Movies where MovieID=@i", con);
            SqlCommand rcmd = new SqlCommand("delete from Ratings values(@i,@n,@r)", con);
            cmd.Parameters.AddWithValue("@i", id);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@l", lang);
            cmd.Parameters.AddWithValue("@g", genre);
            cmd.Parameters.AddWithValue("@d", dir);
            cmd.Parameters.AddWithValue("@a", act);
            rcmd.Parameters.AddWithValue("@i", id);
            rcmd.Parameters.AddWithValue("@n", name);
            rcmd.Parameters.AddWithValue("@r", rate);
            cmd.ExecuteNonQuery();
            rcmd.ExecuteNonQuery();
            Label7.Text = "Movie deleted Successfully";
            con.Close();

        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            con.Open();
            string id = TextBox1.Text;
            string name = TextBox2.Text;
            string lang = TextBox3.Text;
            string genre = TextBox4.Text;
            string dir = TextBox5.Text;
            string act = TextBox6.Text;
            SqlCommand cmd = new SqlCommand("Update Movies Set Moviename=@n,Lang=@l,Genre=@g,Director=@d,Actor=@a where MovieId=@i", con);
            cmd.Parameters.AddWithValue("@i", id);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@l", lang);
            cmd.Parameters.AddWithValue("@g", genre);
            cmd.Parameters.AddWithValue("@d", dir);
            cmd.Parameters.AddWithValue("@a", act);
            cmd.ExecuteNonQuery();
            Label7.Text = "Movie edited Successfully";
            con.Close();


        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(@"
                SELECT TOP 5 m.Moviename, 
                             m.Language, 
                             m.Genre, 
                             m.Director, 
                             m.Actor, 
                             r.Ratings 
                FROM Movies m 
                INNER JOIN Ratings r ON m.MovieId = r.MovieId 
                ORDER BY r.Ratings DESC", con);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            GridView1.DataSource = dt;
            GridView1.DataBind();

            if (dt.Rows.Count == 0)
                Label8.Text = "No movies with ratings found.";

            con.Close();

        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}