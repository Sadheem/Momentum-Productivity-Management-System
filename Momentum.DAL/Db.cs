using System.Configuration;
using System.Data.SqlClient;

namespace Momentum.DAL
{
    public static class Db
    {
        public static SqlConnection Open()
        {
            var setting = ConfigurationManager.ConnectionStrings["MomentumDB"];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString)) throw new ConfigurationErrorsException("MomentumDB connection string is missing.");
            var connection = new SqlConnection(setting.ConnectionString);
            connection.Open();
            return connection;
        }
    }
}
