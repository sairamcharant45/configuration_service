using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Persistence.Repositories
{
    public class FieldOptionsRepository : GenericRepository<FieldOption, configurationsContext>,
        IFieldOptionsRepository
    {
        private readonly ILogger _logger;
        public FieldOptionsRepository(configurationsContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }
        public async Task<FieldOption> GetFieldOptionByNameAsync(string fieldName)
        {
            try
            {
                return await Context.FieldOptions.Where(u => u.Name == fieldName).FirstOrDefaultAsync();
            }
            catch (Exception error)
            {
                return null;
            }
        }
    }
}
