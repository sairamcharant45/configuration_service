using ConfigurationServices.Core.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Repositories
{
    public interface IFieldOptionsRepository : IGenericRepository<FieldOption>
    {
        public Task<FieldOption> GetFieldOptionByNameAsync(string fieldName);
    }
}
