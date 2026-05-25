using System;
using System.Data;
using System.Data.OleDb;
using System.Web.UI;

namespace Analisisderesultado20253446
{
    public partial class Product_20253446 : System.Web.UI.Page
    {
        private OleDbConnection Conexion()
        {
            string ruta = Server.MapPath("~/App_Data/BD_Analisisderesultado20253446.accdb");
            return new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""" + ruta + @"""");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
            TextBox7.Text = "";
            TextBox8.Text = "";
            TextBox9.Text = "";
            TextBox10.Text = "";
            Label1.Text = "";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            if (!ValidarProduct()) return;

            using (OleDbConnection con = Conexion())
            {
                string sql = "INSERT INTO Product (CategoryID, SupplierID, [Product], [Description], [Image], Price, NumberInStock, NumberOnOrder, ReorderLevel) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)";
                OleDbCommand cmd = new OleDbCommand(sql, con);
                AgregarParametrosProduct(cmd, false);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Product Saved')", true);
            MostrarProductos();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (TextBox1.Text.Trim() == "")
            {
                Label1.Text = "Debe buscar o escribir el ProductID";
                return;
            }

            if (!ValidarProduct()) return;

            using (OleDbConnection con = Conexion())
            {
                string sql = "UPDATE Product SET CategoryID=?, SupplierID=?, [Product]=?, [Description]=?, [Image]=?, Price=?, NumberInStock=?, NumberOnOrder=?, ReorderLevel=? WHERE ProductID=?";
                OleDbCommand cmd = new OleDbCommand(sql, con);
                AgregarParametrosProduct(cmd, true);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Product Updated')", true);
            MostrarProductos();
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            if (TextBox1.Text.Trim() == "")
            {
                Label1.Text = "Debe escribir el ProductID";
                return;
            }

            using (OleDbConnection con = Conexion())
            {
                OleDbCommand cmd = new OleDbCommand("DELETE FROM Product WHERE ProductID=?", con);
                cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(TextBox1.Text));
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Product Deleted')", true);
            Button1_Click(sender, e);
            MostrarProductos();
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            MostrarProductos();
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            bool temp = false;

            using (OleDbConnection con = Conexion())
            {
                OleDbCommand cmd = new OleDbCommand("SELECT * FROM Product WHERE ProductID=?", con);
                cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(TextBox1.Text));
                con.Open();
                OleDbDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    TextBox2.Text = dr["CategoryID"].ToString();
                    TextBox3.Text = dr["SupplierID"].ToString();
                    TextBox4.Text = dr["Product"].ToString();
                    TextBox5.Text = dr["Description"].ToString();
                    TextBox6.Text = dr["Image"].ToString();
                    TextBox7.Text = Convert.ToDecimal(dr["Price"]).ToString("0.00");
                    TextBox8.Text = dr["NumberInStock"].ToString();
                    TextBox9.Text = dr["NumberOnOrder"].ToString();
                    TextBox10.Text = dr["ReorderLevel"].ToString();
                    temp = true;
                }
            }

            if (temp == false)
            {
                Label1.Text = "Product not found";
            }
        }

        private void MostrarProductos()
        {
            using (OleDbConnection con = Conexion())
            {
                OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM Product", con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                GridView1.DataSource = ds.Tables[0];
                GridView1.DataBind();
            }
        }

        private bool ValidarProduct()
        {
            int numero;
            decimal precio;

            if (!int.TryParse(TextBox2.Text, out numero) || !int.TryParse(TextBox3.Text, out numero))
            {
                Label1.Text = "CategoryID y SupplierID deben ser numeros";
                return false;
            }

            if (TextBox4.Text.Trim() == "")
            {
                Label1.Text = "Product es obligatorio";
                return false;
            }

            if (!decimal.TryParse(TextBox7.Text, out precio))
            {
                Label1.Text = "Price debe ser decimal";
                return false;
            }

            if (!int.TryParse(TextBox8.Text, out numero) || !int.TryParse(TextBox9.Text, out numero) || !int.TryParse(TextBox10.Text, out numero))
            {
                Label1.Text = "NumberInStock, NumberOnOrder y ReorderLevel deben ser numeros";
                return false;
            }

            return true;
        }

        private void AgregarParametrosProduct(OleDbCommand cmd, bool incluirId)
        {
            cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(TextBox2.Text));
            cmd.Parameters.AddWithValue("@p2", Convert.ToInt32(TextBox3.Text));
            cmd.Parameters.AddWithValue("@p3", TextBox4.Text);
            cmd.Parameters.AddWithValue("@p4", TextBox5.Text);
            cmd.Parameters.AddWithValue("@p5", TextBox6.Text);
            cmd.Parameters.AddWithValue("@p6", Convert.ToDecimal(TextBox7.Text));
            cmd.Parameters.AddWithValue("@p7", Convert.ToInt32(TextBox8.Text));
            cmd.Parameters.AddWithValue("@p8", Convert.ToInt32(TextBox9.Text));
            cmd.Parameters.AddWithValue("@p9", Convert.ToInt32(TextBox10.Text));

            if (incluirId)
            {
                cmd.Parameters.AddWithValue("@p10", Convert.ToInt32(TextBox1.Text));
            }
        }
    }
}
