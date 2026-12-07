using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;

namespace WebApplication2
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            //SqlConnection MyConnection = new SqlConnection();
            //MyConnection.ConnectionString = "Data Source = DESKTOP-A6RFH6A\\MSSQLSERVER2; AttachDbFilename = C:\\Users\\Basko\\SqlBases\\ProvisorBase.mdf; Integrated Security = True; Connect Timeout = 20";
            //String MyCommandText = "Select Id, DataDoc, NomerDoc, Kontragent, Kontragent.Naimenovanie as KontragentName, From TableDoc left join Kontragent On TableDoc.Kontragent=Kontragent.Id";
            //SqlDataSource Ssestr1 = new SqlDataSource(MyConnection.ConnectionString, MyCommandText);

            //GridView1.DataSource = Ssestr1;
            //GridView1.DataBind();
 
        }

        private void Button_Click1(object sender, EventArgs e)
        {
            string url1 = "WebForm3.aspx?n1=" + HttpUtility.UrlEncode("3");
            Response.Redirect(url1);
        } 

    }
    

    //public class Kontragent
    //{
    //    int Id { get; set; }
    //    string Naimenovanie { get; set; }

    //    public virtual DataSet3.KontragentDataTable GetData()
    //    {
    //        DataSet3 ds = new DataSet3();
    //        DataSet3TableAdapters.KontragentTableAdapter kontta = new DataSet3TableAdapters.KontragentTableAdapter();
    //        DataSet3.KontragentDataTable dataTable = new DataSet3.KontragentDataTable();
    //        kontta.Fill(dataTable);

    //        return dataTable;
    //    }
    //}

    public class TableDoc
    {
        int Id { get; set; }
        DateTime DataDoc { get; set; }
        string NomerDoc { get; set; }
        int Kontragent { get; set; }
        int Uid { get; set; }

        public virtual DataSet1.TableDocDataTable GetData()
        {
            DataSet1 ds = new DataSet1();
            DataSet1TableAdapters.TableDocTableAdapter tabledta = new DataSet1TableAdapters.TableDocTableAdapter();
            DataSet1.TableDocDataTable dataTable = new DataSet1.TableDocDataTable();
            tabledta.Fill(dataTable);
            return dataTable;
        }

        public int Update(int Id, DateTime DataDoc, string NomerDoc, Int32 Kontragent, Int32 Uid)
        {
            SqlConnection _connection = new global::System.Data.SqlClient.SqlConnection();
            _connection.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["C__USERS_BASKO_SQLBASES_PROVISORBASE_MDFConnectionString"].ConnectionString;

            _connection.Open();


            SqlCommand DAUpdateCmd;


            DAUpdateCmd = new SqlCommand("Update TableDoc set DataDoc = @pDataDoc, NomerDoc=@pNomerDoc,  kontragent=@pKont where id=@pId", _connection);

            ////Create and append the parameters for the Update command
            DAUpdateCmd.Parameters.AddWithValue("@pDataDoc", DataDoc);
            DAUpdateCmd.Parameters.AddWithValue("@pNomerDoc", NomerDoc);
            DAUpdateCmd.Parameters.AddWithValue("@pKont", Kontragent);
            DAUpdateCmd.Parameters.AddWithValue("@pId", Id);

            DAUpdateCmd.ExecuteNonQuery();
            
                       
            return 1;
        }
    }
}

    
