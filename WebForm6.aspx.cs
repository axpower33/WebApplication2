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
    public partial class WebForm6 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DataSet MyDataSet = new DataSet();
            //string con2 = @"Provider=SQLOLEDB; Data Source = DESKTOP-A6RFH6A\MSSQLSERVER2; AttachDbFilename = ""C:\Users\Basko\SqlBases\ProvisorBase.mdf""; Integrated Security = True; Connect Timeout = 20";
            SqlConnection _connection = new global::System.Data.SqlClient.SqlConnection();
            _connection.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["C__USERS_BASKO_SQLBASES_PROVISORBASE_MDFConnectionString"].ConnectionString;
 
            string sSql = @" SELECT  Kontragent.Naimenovanie AS Kontragent, Nomenklatura.Naimenovanie AS Nomenklatura, EdIzm.Naimenovanie AS EdIzm, SUM(TableTableChast.Kolichestvo) AS Kolichestvo, SUM(TableTableChast.Summa) " +
               " AS Summa " +
" FROM           TableTableChast LEFT OUTER JOIN " +
               " Nomenklatura AS Nomenklatura ON TableTableChast.Nomenklatura = Nomenklatura.Id LEFT OUTER JOIN " +
               " EdIzm AS EdIzm ON TableTableChast.EdIzm = EdIzm.Id LEFT OUTER JOIN " +
               " TableDoc AS TableDoc ON TableDoc.Id = TableTableChast.Id LEFT OUTER JOIN " +
               " Kontragent AS Kontragent ON TableDoc.Kontragent = Kontragent.Id " +
" GROUP BY Kontragent.Naimenovanie, Nomenklatura.Naimenovanie, EdIzm.Naimenovanie " +
" UNION " +
" SELECT        Kontragent_1.Naimenovanie AS Kontragent, Nomenklatura_1.Naimenovanie AS Nomenklatura, EdIzm_1.Naimenovanie AS EdIzm, SUM(- TableTableChast2.Kolichestvo) AS Kolichestvo, " +
"                         SUM(- TableTableChast2.Summa) AS Summa " +
" FROM            TableTableChast2 LEFT OUTER JOIN " +
               " Nomenklatura AS Nomenklatura_1 ON TableTableChast2.Nomenklatura = Nomenklatura_1.Id LEFT OUTER JOIN " +
               " EdIzm AS EdIzm_1 ON TableTableChast2.EdIzm = EdIzm_1.Id LEFT OUTER JOIN " +
               " TableDoc2 AS TableDoc2 ON TableDoc2.Id = TableTableChast2.Id LEFT OUTER JOIN " +
               " Kontragent AS Kontragent_1 ON TableDoc2.Kontragent = Kontragent_1.Id " +
  " GROUP BY Kontragent_1.Naimenovanie, Nomenklatura_1.Naimenovanie, EdIzm_1.Naimenovanie ";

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
                ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Report4.rdlc");
                ReportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet2", MyDataSet.Tables[0]));
            }
        }
    }
}