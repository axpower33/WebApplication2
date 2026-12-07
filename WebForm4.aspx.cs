using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using Microsoft.Reporting.WebForms;
using System.Text;
using System.Threading.Tasks;

namespace WebApplication2
{
    public partial class WebForm4 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DataSet MyDataSet = new DataSet();
            //string con2 = @"Provider=SQLOLEDB; Data Source = DESKTOP-A6RFH6A\MSSQLSERVER2; AttachDbFilename = ""C:\Users\Basko\SqlBases\ProvisorBase.mdf""; Integrated Security = True; Connect Timeout = 20";
            SqlConnection _connection = new global::System.Data.SqlClient.SqlConnection();
            _connection.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["C__USERS_BASKO_SQLBASES_PROVISORBASE_MDFConnectionString"].ConnectionString;

            string sSql = @" SELECT TableTableChast.Id, Nomenklatura.Naimenovanie AS Nomenklatura, EdIzm.Naimenovanie AS EdIzm, TableTableChast.Kolichestvo, TableTableChast.Cena, TableTableChast.Summa " +
                            " FROM TableTableChast INNER JOIN " +
                            " Nomenklatura ON TableTableChast.Nomenklatura = Nomenklatura.Id INNER JOIN " +
                            " EdIzm ON TableTableChast.EdIzm = EdIzm.Id ";
           
                try
                {
                    _connection.Open();
                    SqlCommand olecmd = new SqlCommand(sSql, _connection);
                    SqlDataAdapter da = new SqlDataAdapter(olecmd);
                    da.Fill(MyDataSet);
                    _connection.Close();
                }
                catch (Exception exMessage)
                {
                }
            
            if (!IsPostBack)
            {
                ReportViewer1.ProcessingMode = ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Report1.rdlc");
                ReportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", MyDataSet.Tables[0]));
                ReportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet2", MyDataSet.Tables[0]));
           }
        }
    }
}