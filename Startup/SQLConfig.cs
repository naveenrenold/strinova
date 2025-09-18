using Microsoft.Data.SqlClient;
using System.Data;

namespace Strinova.Startup
{
    public static class SQLConfig
    {
        public static void AddSqlConnection(this WebApplicationBuilder builder, string connectionString)
        {
            builder.Services.AddTransient<IDbConnection>((serviceProvider) => new SqlConnection(connectionString));
        }
    }
}
