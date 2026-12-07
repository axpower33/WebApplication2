using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;


namespace WebApplication2
{
    public partial class WebForm1 : System.Web.UI.Page
    {

        public static void Page_Load(object sender, EventArgs e)
        {
            //SqlConnection MyConnection = new SqlConnection();
            //MyConnection.ConnectionString = "Data Source = DESKTOP-A6RFH6A\\MSSQLSERVER2; AttachDbFilename = C:\\Users\\Basko\\SqlBases\\ProvisorBase.mdf; Integrated Security = True; Connect Timeout = 20";
            //String MyCommandText = "Select ID, Naimenovanie as Nomenklatura, Kontragent, KontragentName, EdIzm, EdIzmName  From Nomenklatura";
            //SqlDataSource Ssestr1 = new SqlDataSource(MyConnection.ConnectionString, MyCommandText);

            //GridView1.DataSource = Ssestr1;
            //GridView1.DataBind();
        }
    }
    public class Kontragent
    {
        int Id { get; set; }
        string Naimenovanie { get; set; }

        public virtual DataSet3.KontragentDataTable GetData()
        {
            DataSet3 ds = new DataSet3();
            DataSet3TableAdapters.KontragentTableAdapter kontta = new DataSet3TableAdapters.KontragentTableAdapter();
            DataSet3.KontragentDataTable dataTable = new DataSet3.KontragentDataTable();
            kontta.Fill(dataTable);
            return dataTable;
        }
    }
    public class EdIzm
    {
        int Id { get; set; }
        string Naimenovanie { get; set; }

        public virtual DataSet5.EdIzmDataTable GetData()
        {
            DataSet5 ds = new DataSet5();
            DataSet5TableAdapters.EdIzmTableAdapter edizmta = new DataSet5TableAdapters.EdIzmTableAdapter();
   
            DataSet5.EdIzmDataTable dataTable = new DataSet5.EdIzmDataTable();
            edizmta.Fill(dataTable);
            return dataTable;
        }
    }

    public class Nomenklatura
    {
        int Id { get; set; }
        string Naimenovanie { get; set; }
        int Kontragent { get; set; }
        int Edizm { get; set; }
        string KontragentName { get; set; }
        string EdizmName { get; set; }

        public virtual DataSet2.NomenklaturaDataTable GetData()
        {
            DataSet2 ds = new DataSet2();
            DataSet2TableAdapters.NomenklaturaTableAdapter nomenta = new DataSet2TableAdapters.NomenklaturaTableAdapter();
            DataSet2.NomenklaturaDataTable dataTable = new DataSet2.NomenklaturaDataTable();
            nomenta.Fill(dataTable);
            return dataTable;
        }

        public int Update(int Original_Id, string Nomenklatura, Int32 Kontragent, Int32 EdIzm, Int32 Id)
        {
            SqlConnection _connection = new global::System.Data.SqlClient.SqlConnection();
            _connection.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["C__USERS_BASKO_SQLBASES_PROVISORBASE_MDFConnectionString"].ConnectionString;

            _connection.Open();

            SqlCommand DAUpdateCmd;


            DAUpdateCmd = new SqlCommand("Update Nomenklatura set naimenovanie = @pNaim, edizm=@pEdIzm,  kontragent=@pKont where id=@pId", _connection);

            ////Create and append the parameters for the Update command
            DAUpdateCmd.Parameters.AddWithValue("@pNaim", Nomenklatura);
            DAUpdateCmd.Parameters.AddWithValue("@pKont", Kontragent);
            DAUpdateCmd.Parameters.AddWithValue("@pEdIzm", EdIzm);
            DAUpdateCmd.Parameters.AddWithValue("@pId", Id);

            DAUpdateCmd.ExecuteNonQuery();

            return 1;
        }
    }
    
}