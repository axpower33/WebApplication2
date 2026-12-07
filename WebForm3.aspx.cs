using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;


namespace WebApplication2
{   
    
    public partial class TableTableChast: System.Web.UI.Page
    {
        string value;
        int Id { get; set; }
        int Nomenklatura { get; set; }
        int EdIzm { get; set; }
        decimal Kolichsetvo { get; set; }
        decimal Cena { get; set; }
        decimal Summa { get; set; }
        int Uid { get; set; }

        public void Page_Load(object sender, EventArgs e) => value = Request.QueryString["n1"];

        public virtual DataSet4.TableTableChastDataTable GetData()
        {
            DataSet4 ds = new DataSet4();
            DataSet4TableAdapters.TableTableChastTableAdapter tablechastta = new DataSet4TableAdapters.TableTableChastTableAdapter();
            DataSet4.TableTableChastDataTable dataTable = new DataSet4.TableTableChastDataTable();

            tablechastta.Fill(dataTable);
            DataView dv = new DataView(dataTable);
           
            //dv.RowFilter = "Id=" + value;

            return dataTable;
        }


        public int Update(int Id, Int32 Nomenklatura, Int32 EdIzm, decimal Kolichestvo, decimal Cena, decimal Summa, Int32 Uid)
        {
            SqlConnection _connection = new global::System.Data.SqlClient.SqlConnection();
            _connection.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["C__USERS_BASKO_SQLBASES_PROVISORBASE_MDFConnectionString"].ConnectionString;

            _connection.Open();

            SqlCommand DAUpdateCmd;


            DAUpdateCmd = new SqlCommand("Update TableTableChast set Nomenklatura = @pNomen, EdIzm=@pEdIzm,  Kolichestvo=@pKolichestvo, Cena=@pCena, Summa=@pSumma where id=@pId", _connection);

            ////Create and append the parameters for the Update command
            DAUpdateCmd.Parameters.AddWithValue("@pNomen", Nomenklatura);
            DAUpdateCmd.Parameters.AddWithValue("@pEdizm", EdIzm);
            DAUpdateCmd.Parameters.AddWithValue("@pKolichestvo", Kolichestvo);
            DAUpdateCmd.Parameters.AddWithValue("@pCena", Cena);
            DAUpdateCmd.Parameters.AddWithValue("@pSumma", Summa);
            DAUpdateCmd.Parameters.AddWithValue("@pId", Id);
            DAUpdateCmd.Parameters.AddWithValue("@pUid", Uid);


            DAUpdateCmd.ExecuteNonQuery();

            return 1;
        }
    }
}