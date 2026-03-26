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
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConfigurationServices.Core.Services
{
    public class OnboardingMethodsService : IOnboardingMethodsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OnboardingMethodsService> _logger;
        public OnboardingMethodsService(IUnitOfWork unitOfWork, ILogger<OnboardingMethodsService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ServiceResult> CreateOnboardingMethod(OnboardingMethodDTO config)
        {
            try
            {
                var db = await _unitOfWork.OnboardingMethods.GetOnboardingMethodByNameAsync(config.Name);
                if (db != null)
                {
                    return new ServiceResult(false, "CreateOnboardingMethod failed - MethodName already exists");
                }
                OnboardingMethod dbData = new OnboardingMethod();
                dbData.Name = config.Name;
                dbData.Loa = config.LOA;
                dbData.MethodId = config.methodId;
                dbData.NfcSupported = config.NfcSupported;
                dbData.CaptureIdImage = config.CaptureIdImage;
                dbData.ApplicableStakeHolder = config.ApplicableStakeHolder;
                dbData.DataCapturingMethods = JsonConvert.SerializeObject(config.DataCapturingMethods);
                dbData.CreatedBy = config.CreatedBy;
                dbData.CreatedTime = DateTime.Now;

                await _unitOfWork.OnboardingMethods.AddAsync(dbData);

                await _unitOfWork.SaveAsync();

                return new ServiceResult(true, "OnboardingMethod Created Successfully");
            }
            catch (Exception ex)
            {
                return new ServiceResult(true, "Failed to Create OnboardingMethod");
            }
        }
        public async Task<ServiceResult> GetOnboardingMethodsListAsync()
        {
            var dblist = await _unitOfWork.OnboardingMethods.GetOnboardingMethodsListAsync();
            if (dblist != null)
            {
                List<OnboardingMethodDTO> methodslist = new List<OnboardingMethodDTO>();
                foreach(var method in dblist)
                {
                    var data = new OnboardingMethodDTO()
                    {
                        Id = method.Id,
                        Name = method.Name,
                        LOA = method.Loa,
                        methodId = method.MethodId,
                        NfcSupported = method.NfcSupported,
                        CaptureIdImage = method.CaptureIdImage,
                        ApplicableStakeHolder = method.ApplicableStakeHolder,
                        DataCapturingMethods = JsonConvert.DeserializeObject<List<string>>(method.DataCapturingMethods),
                    };
                    methodslist.Add(data);
                }

                return new ServiceResult(true, "Get OnboardingMethods List successfull", methodslist);
            }
            else
            {
                return new ServiceResult(false, "Failed to get OnboardingMethods List");
            }
        }

        public async Task<ServiceResult> GetOnboardingMethodByNameAsync(string methodName)
        {
            var db = await _unitOfWork.OnboardingMethods.GetOnboardingMethodByNameAsync(methodName);
            if (db != null)
            {
                var methodData = new OnboardingMethodDTO()
                {
                    Id = db.Id,
                    Name = db.Name,
                    LOA = db.Loa,
                    methodId = db.MethodId,
                    NfcSupported = db.NfcSupported,
                    CaptureIdImage = db.CaptureIdImage,
                    ApplicableStakeHolder = db.ApplicableStakeHolder,
                    DataCapturingMethods = JsonConvert.DeserializeObject<List<string>>(db.DataCapturingMethods),
                };
                return new ServiceResult(true, "Get OnboardingMethodByName successfull", methodData);
            }
            else
            {
                return new ServiceResult(false, "Failed to get OnboardingMethodByName");
            }
        }

        public async Task<ServiceResult> GetOnboardingMethodByIdAsync(int id)
        {
            var db = await _unitOfWork.OnboardingMethods.GetOnboardingMethodByIdAsync(id);
            if (db != null)
            {
                var methodData = new OnboardingMethodDTO()
                {
                    Id = db.Id,
                    Name = db.Name,
                    LOA = db.Loa,
                    methodId = db.MethodId,
                    NfcSupported = db.NfcSupported,
                    CaptureIdImage = db.CaptureIdImage,
                    ApplicableStakeHolder = db.ApplicableStakeHolder,
                    DataCapturingMethods = JsonConvert.DeserializeObject<List<string>>(db.DataCapturingMethods)
                };

                return new ServiceResult(true, "Get OnboardingMethodById successfull", methodData);
            }
            else
            {
                return new ServiceResult(false, "Failed to get OnboardingMethodById");
            }
        }

        public async Task<ServiceResult> UpdateOnboardingMethodDetailsByIdAsync(OnboardingMethodDTO config)
        {
            try
            {
                var dbData = await _unitOfWork.OnboardingMethods.GetOnboardingMethodByIdAsync(config.Id);
                if (dbData == null)
                {
                    return new ServiceResult(false, "Failed to get OnboardingMethod", null);
                }
                dbData.Name = config.Name;
                dbData.Loa = config.LOA;
                dbData.MethodId = config.methodId;
                dbData.NfcSupported = config.NfcSupported;
                dbData.CaptureIdImage = config.CaptureIdImage;
                dbData.ApplicableStakeHolder = config.ApplicableStakeHolder;
                dbData.DataCapturingMethods = JsonConvert.SerializeObject(config.DataCapturingMethods);
                dbData.UpdatedBy = config.UpdatedBy;
                dbData.UpdatedTime = DateTime.Now;

                _unitOfWork.OnboardingMethods.Update(dbData);
                await _unitOfWork.SaveAsync();
                return new ServiceResult(true, "Updated OnboardingMethodById Successfully", config);
            }
            catch (Exception ex)
            {
                return new ServiceResult(false, ex.Message);
            }
        }
    }
}
