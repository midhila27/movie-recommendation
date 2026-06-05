using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace project3
{
    public partial class Moviedetails : System.Web.UI.Page
    {
        protected int MovieID
        {
            get { return ViewState["MovieID"] != null ? (int)ViewState["MovieID"] : 0; }
            set { ViewState["MovieID"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string movieIdStr = Request.QueryString["MovieID"];
                int movieId;
                if (int.TryParse(movieIdStr, out movieId))
                {
                    MovieID = movieId;
                }
            }
            }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            double newRating;
            if (!double.TryParse(TextBox1.Text, out newRating) || newRating < 0 || newRating > 10)
            {
                Label3.Text = "Enter a valid rating between 0 and 10.";
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Movies;Integrated Security=True");
            try
            {
                con.Open();

                // Get old rating
                SqlCommand getOldRating = new SqlCommand("SELECT Ratings FROM Ratings WHERE MovieID=@id", con);
                getOldRating.Parameters.AddWithValue("@id", MovieID);
                object result = getOldRating.ExecuteScalar();

                if (result == null)
                {
                    Label3.Text = "Rating entry not found for this movie.";
                    return;
                }

                double oldRating = Convert.ToDouble(result);
                double updatedRating = (oldRating + newRating) / 2;

                // Update Ratings table
                SqlCommand updateCmd = new SqlCommand("UPDATE Ratings SET Ratings=@r WHERE MovieID=@id", con);
                updateCmd.Parameters.AddWithValue("@r", updatedRating);
                updateCmd.Parameters.AddWithValue("@id", MovieID);
                updateCmd.ExecuteNonQuery();

                Label3.Text = $"Rating updated successfully! New Rating: {updatedRating:F1}";
            }
            catch (Exception ex)
            {
                Label2.Text = "Error: " + ex.Message;
            }
            finally
            {
                con.Close();
            }
        }
    }
    }