using System;
using System.Data;
using System.Data.OleDb;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace Analisisderesultado20253446
{
    public partial class Employee_20253446 : System.Web.UI.Page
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
            TextBox11.Text = "";
            TextBox12.Text = "";
            Label1.Text = "";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            if (!ValidarEmployee()) return;

            using (OleDbConnection con = Conexion())
            {
                string sql = "INSERT INTO Employee (LastName, FirstName, MiddleInitial, Address, City, [State], ZipCode, Phone, EmailAddress, [Password], [Status]) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";
                OleDbCommand cmd = new OleDbCommand(sql, con);
                AgregarParametrosEmployee(cmd, false);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Employee Saved')", true);
            MostrarEmployees();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (TextBox1.Text.Trim() == "")
            {
                Label1.Text = "Debe buscar o escribir el EmployeeID";
                return;
            }

            if (!ValidarEmployee()) return;

            using (OleDbConnection con = Conexion())
            {
                string sql = "UPDATE Employee SET LastName=?, FirstName=?, MiddleInitial=?, Address=?, City=?, [State]=?, ZipCode=?, Phone=?, EmailAddress=?, [Password]=?, [Status]=? WHERE EmployeeID=?";
                OleDbCommand cmd = new OleDbCommand(sql, con);
                AgregarParametrosEmployee(cmd, true);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Employee Updated')", true);
            MostrarEmployees();
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            if (TextBox1.Text.Trim() == "")
            {
                Label1.Text = "Debe escribir el EmployeeID";
                return;
            }

            using (OleDbConnection con = Conexion())
            {
                OleDbCommand cmd = new OleDbCommand("DELETE FROM Employee WHERE EmployeeID=?", con);
                cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(TextBox1.Text));
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Employee Deleted')", true);
            Button1_Click(sender, e);
            MostrarEmployees();
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            MostrarEmployees();
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            bool temp = false;

            using (OleDbConnection con = Conexion())
            {
                OleDbCommand cmd = new OleDbCommand("SELECT * FROM Employee WHERE EmployeeID=?", con);
                cmd.Parameters.AddWithValue("@p1", Convert.ToInt32(TextBox1.Text));
                con.Open();
                OleDbDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    TextBox2.Text = dr["LastName"].ToString();
                    TextBox3.Text = dr["FirstName"].ToString();
                    TextBox4.Text = dr["MiddleInitial"].ToString();
                    TextBox5.Text = dr["Address"].ToString();
                    TextBox6.Text = dr["City"].ToString();
                    TextBox7.Text = dr["State"].ToString();
                    TextBox8.Text = dr["ZipCode"].ToString();
                    TextBox9.Text = dr["Phone"].ToString();
                    TextBox10.Text = dr["EmailAddress"].ToString();
                    TextBox11.Text = dr["Password"].ToString();
                    TextBox12.Text = dr["Status"].ToString();
                    temp = true;
                }
            }

            if (temp == false)
            {
                Label1.Text = "Employee not found";
            }
        }

        private void MostrarEmployees()
        {
            using (OleDbConnection con = Conexion())
            {
                OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM Employee", con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                GridView1.DataSource = ds.Tables[0];
                GridView1.DataBind();
            }
        }

        private bool ValidarEmployee()
        {
            if (TextBox2.Text.Trim() == "" || TextBox3.Text.Trim() == "")
            {
                Label1.Text = "LastName y FirstName son obligatorios";
                return false;
            }

            if (TextBox4.Text.Trim().Length > 1)
            {
                Label1.Text = "MiddleInitial solo debe tener una letra";
                return false;
            }

            if (!Regex.IsMatch(TextBox10.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                Label1.Text = "EmailAddress no tiene formato valido";
                return false;
            }

            if (TextBox11.Text.Trim().Length < 4 || TextBox11.Text.Trim().Length > 10)
            {
                Label1.Text = "Password debe tener entre 4 y 10 caracteres";
                return false;
            }

            string estado = TextBox12.Text.Trim().ToUpper();
            if (estado != "A" && estado != "I")
            {
                Label1.Text = "Status debe ser A o I";
                return false;
            }

            return true;
        }

        private void AgregarParametrosEmployee(OleDbCommand cmd, bool incluirId)
        {
            cmd.Parameters.AddWithValue("@p1", TextBox2.Text);
            cmd.Parameters.AddWithValue("@p2", TextBox3.Text);
            cmd.Parameters.AddWithValue("@p3", TextBox4.Text.ToUpper());
            cmd.Parameters.AddWithValue("@p4", TextBox5.Text);
            cmd.Parameters.AddWithValue("@p5", TextBox6.Text);
            cmd.Parameters.AddWithValue("@p6", TextBox7.Text.ToUpper());
            cmd.Parameters.AddWithValue("@p7", TextBox8.Text);
            cmd.Parameters.AddWithValue("@p8", TextBox9.Text);
            cmd.Parameters.AddWithValue("@p9", TextBox10.Text);
            cmd.Parameters.AddWithValue("@p10", TextBox11.Text);
            cmd.Parameters.AddWithValue("@p11", TextBox12.Text.ToUpper());

            if (incluirId)
            {
                cmd.Parameters.AddWithValue("@p12", Convert.ToInt32(TextBox1.Text));
            }
        }
    }
}
