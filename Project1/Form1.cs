using System.Drawing;
using System.Data;
using Microsoft.Data.SqlClient;


namespace Project1
{


    public partial class Form1 : Form
    {


        SqlConnection con;
        public Form1()
        {
            InitializeComponent();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {


            //try
            //{
            //    string dbConnect = "Data Source=DESKTOP-8592A7E;Initial Catalog=Shoping;Persist Security Info=True;User ID=sa;Password=Sipa@123;Encrypt=True;TrustServerCertificate=True";

            //    using (SqlConnection con = new SqlConnection(dbConnect))
            //    {
            //        con.Open();

            //        string query = "INSERT INTO Item (Item_code, Name, qty, price) VALUES (@Item_code, @Name, @qty, @price)";

            //        using (SqlCommand command = new SqlCommand(query, con))
            //        {
            //            command.Parameters.AddWithValue("@Item_code", txtItem.Text);
            //            command.Parameters.AddWithValue("@Name", txtName.Text);
            //            command.Parameters.AddWithValue("@qty", int.Parse(txtQty.Text));
            //            command.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));

            //            command.ExecuteNonQuery();
            //        }
            //    }

            //    MessageBox.Show("Insert Successful!");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error: " + ex.Message);
            //}






            try
            {

                con = ConnectionManager.GetConnection();
                con.Open();
                String query = "INSERT INTO Item (Item_code, Name, qty, price) VALUES (@Item_code,@Name,@qty,@price)";
                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("@Item_code", txtItem.Text);
                command.Parameters.AddWithValue("@Name", txtName.Text);
                command.Parameters.AddWithValue("@qty", int.Parse(txtQty.Text));
                command.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                command.ExecuteNonQuery();




                MessageBox.Show("Added successfully", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();

                // Refresh the table
                LoadTableData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }

        }


        private void LoadTableData()
        {

            try
            {
                con = ConnectionManager.GetConnection();
                con.Open();
                string loadQuery = "SELECT * FROM Item";
                SqlDataAdapter da = new SqlDataAdapter(loadQuery, con);
                SqlCommandBuilder cmd = new SqlCommandBuilder(da);
                DataTable dt = new DataTable();
                da.Fill(dt);
                Table.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

                if (con != null && con.State == ConnectionState.Open)
                {
                    con.Close();
                }

            }





            }
        private void ClearFields()
        {
            txtItem.Clear();
            txtName.Clear();
            txtQty.Clear();
            txtPrice.Clear();
            txtItem.Focus(); // Set focus back to the first field
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {





        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void txtRead_Click(object sender, EventArgs e)
        {
            

            


        }
    }
}
