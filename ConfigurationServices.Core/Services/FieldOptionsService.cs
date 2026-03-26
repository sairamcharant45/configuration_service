using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Repositories;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Services
{
    public class FieldOptionsService : IFieldOptionsService
    {
        private IUnitOfWork _unitOfWork;
        private readonly ILogger<FieldOptionsService> _logger;
        public FieldOptionsService(IUnitOfWork unitOfWork, ILogger<FieldOptionsService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<ServiceResult> GetFieldOptionsByNameAsync(string fieldName)
        {
            var fieldOptionsinDb = await _unitOfWork.FieldOptions.GetFieldOptionByNameAsync(fieldName);

            if (fieldOptionsinDb != null)
            {
                return new ServiceResult(true, "Get FieldOptionsByName successfull", fieldOptionsinDb);
            }
            else
            {
                return new ServiceResult(false, "Failed to get FieldOptionsByName");
            }
        }

        //public async Task<ServiceResult> UpdateFieldOptionsByNameAsync(FieldOption fieldData)
        //{
        //    try
        //    {
        //        var dbData = await _unitOfWork.FieldOptions.GetFieldOptionByNameAsync(fieldData.Name);
        //        if (dbData == null)
        //        {
        //            return new ServiceResult(false, "Failed to get FieldOptionsByName", null);
        //        }
        //        dbData.Value = fieldData.Value;

        //        _unitOfWork.FieldOptions.Update(dbData);
        //        await _unitOfWork.SaveAsync();
        //        return new ServiceResult(true, "Updated FieldOptionsByName Successfully", dbData);
        //    }
        //    catch (Exception ex)
        //    {
        //        return new ServiceResult(false, ex.Message);
        //    }
        //}
    }
}
