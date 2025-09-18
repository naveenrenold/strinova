using Strinova.Model;

namespace Strinova.DataLayer.Interface
{
    public interface IFormDL
    {
        Task<IEnumerable<FormResponse>> GetForm(QueryFilter<FormResponse> filter);        
    }
}