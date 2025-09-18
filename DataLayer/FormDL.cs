using Dapper;
using Strinova.DataLayer.Interface;
using Strinova.Model;
using Strinova.Startup;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using Query = Strinova.Constants.Query;

namespace Strinova.DataLayer
{
    public class FormDL(IDbConnection dbconnection, IOptions<AppSettings> appSettings) : BaseRepository, IFormDL
    {
        private readonly IDbConnection conn = dbconnection;

        public async Task<IEnumerable<FormResponse>> GetForm(QueryFilter<FormResponse> filter)
        {
            var query = Query.Form.getForm;
            var form = new DynamicParameters();
            query = BuildQuery(filter, query, ref form);
            return await conn.QueryAsync<FormResponse>(query, form);            
        }
    }
}
