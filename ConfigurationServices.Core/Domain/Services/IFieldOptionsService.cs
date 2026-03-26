using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Services.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Services
{
    public interface IFieldOptionsService
    {
        public Task<ServiceResult> GetFieldOptionsByNameAsync(string fieldName);
        //public Task<ServiceResult> UpdateFieldOptionsByNameAsync(FieldOption fieldData);
    }
}
