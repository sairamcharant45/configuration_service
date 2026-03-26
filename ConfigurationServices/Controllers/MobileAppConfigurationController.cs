using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using ConfigurationServices.Core.Services;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;

namespace ConfigurationServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MobileAppConfigurationController : ControllerBase
    {
        private readonly IMobileAppConfigurationService _mobileAppConfigurationService;
        private readonly IConfigStatusService _configStatusService;
        public MobileAppConfigurationController(IMobileAppConfigurationService mobileAppConfigurationService,
            IConfigStatusService configStatusService)
        {
            _mobileAppConfigurationService = mobileAppConfigurationService;
            _configStatusService = configStatusService;
        }

        [HttpGet]
        [Route("GetMobileAppConfigList")]
        public async Task<IActionResult> GetMobileAppConfigList(string? LastUpdatedDate,
    [FromHeader(Name = "Token")] string? token)
        {
            try
            {
                APIResponse response = new APIResponse();
                var authHeader = token;

                string isConfigUpdated = string.Empty;

                var result = await _mobileAppConfigurationService.GetMobileAppConfigList();
                if(result == null)
                {
                    response.Success = false;
                    response.Message = "Internal Error";
                }

                MobileAppConfigDataDTO mobileAppConfigurationUpdateDTO = new MobileAppConfigDataDTO();

                //var configStatus = await _configStatusService.GetConfigStatusDTO();

                //if(configStatus == null)
                //{
                //    response.Success = false;
                //    response.Message = "Internal Error";
                //}

                foreach (var item in result)
                {
                    if (item.ConfigName == "GENERAL_CONFIG" && (string.IsNullOrEmpty(LastUpdatedDate)|| DateTime.Parse(LastUpdatedDate)<item.UpdatedDate))
                    {
                        mobileAppConfigurationUpdateDTO.GeneralConfig = JsonConvert.DeserializeObject<GeneralConfiguration>(item.ConfigValue);
                        mobileAppConfigurationUpdateDTO.GeneralConfigUpdate = true;
                    }
                    if (item.ConfigName == "APP_URLS" && (string.IsNullOrEmpty(LastUpdatedDate) || DateTime.Parse(LastUpdatedDate) < item.UpdatedDate))
                    {
                        mobileAppConfigurationUpdateDTO.AppUrls = JsonConvert.DeserializeObject<List<UrlObject>>(item.ConfigValue);
                        mobileAppConfigurationUpdateDTO.AppUrlConfigUpdate = true;
                    }
                    if (item.ConfigName == "SPLASH_SCREENS" && (string.IsNullOrEmpty(LastUpdatedDate) || DateTime.Parse(LastUpdatedDate) < item.UpdatedDate))
                    {
                        mobileAppConfigurationUpdateDTO.SplashScreens = JsonConvert.DeserializeObject<List<ImageData>>(item.ConfigValue);
                        mobileAppConfigurationUpdateDTO.SplashScreensConfigUpdate = true;
                    }
                    if (item.ConfigName == "BANNERS" && (string.IsNullOrEmpty(LastUpdatedDate) || DateTime.Parse(LastUpdatedDate) < item.UpdatedDate))
                    {
                        mobileAppConfigurationUpdateDTO.Banners = JsonConvert.DeserializeObject<List<ImageData>>(item.ConfigValue);
                        mobileAppConfigurationUpdateDTO.BannersConfigUpdate = true;
                    }
                }


                //var response1 = await _configStatusService.UpdateAll();

                //if(response1==null || !response1.Success)
                //{
                //    response.Success = false;
                //    response.Message = "Internal Error";
                //}
                var date=DateTime.Now.ToString();

                mobileAppConfigurationUpdateDTO.LastUpdatedDate = date;
                response.Success = true;
                response.Result = mobileAppConfigurationUpdateDTO;
                response.Message = "Successfully retrieved Mobile App Config data";

                return Ok(response);
            }
            catch (Exception ex)
            {
                APIResponse response = new APIResponse();
                response.Success = false;
                response.Result = null;
                response.Message = "Failed to retrieve Mobile App Config data ";
                return Ok(response);
            }
        }

        [HttpGet]
        [Route("GetGeneralConfig")]
        public async Task<IActionResult> GetGeneralConfig()
        {
            try
            {
                var result = await _mobileAppConfigurationService.GetMobileAppConfigList();

                GeneralConfiguration generalConfigDTO = new GeneralConfiguration();

                foreach (var item in result)
                {
                    if (item.ConfigName == "GENERAL_CONFIG")
                    {
                        generalConfigDTO = JsonConvert.DeserializeObject<GeneralConfiguration>(item.ConfigValue);
                    }
                }

                APIResponse response = new APIResponse()
                {
                    Success = true,
                    Result = generalConfigDTO,
                    Message = "Successfully retrieved General Mobile App Config data"
                };
                
                return Ok(response);
            }
            catch(Exception ex)
            {
                APIResponse response = new APIResponse()
                {
                    Success = false,
                    Result = null,
                    Message = "Failed to retrieve General Mobile App Config data " + ex
                };
                
                return Ok(response);
            }
        }

        [HttpGet]
        [Route("GetAppUrlsConfig")]
        public async Task<IActionResult> GetAppUrlsConfig()
        {
            try
            {
                var result = await _mobileAppConfigurationService.GetMobileAppConfigList();

                List<UrlObject> appUrls = new List<UrlObject>();

                foreach (var item in result)
                {
                    if (item.ConfigName == "APP_URLS")
                    {
                        appUrls = JsonConvert.DeserializeObject<List<UrlObject>>(item.ConfigValue);
                    }
                }

                APIResponse response = new APIResponse()
                {
                    Success = true,
                    Result = appUrls,
                    Message = "Successfully retrieved AppUrls data"
                };
                

                return Ok(response);
            }
            catch (Exception ex)
            {
                APIResponse response = new APIResponse();
                response.Success = false;
                response.Result = null;
                response.Message = "Failed to retrieve AppUrls data " + ex;
                return Ok(response);
            }
        }

        [HttpGet]
        [Route("GetSplashScreensConfig")]
        public async Task<IActionResult> GetSplashScreensConfig()
        {
            try
            {
                var result = await _mobileAppConfigurationService.GetMobileAppConfigList();
                List<ImageData> splashScreens = new List<ImageData>();
                foreach (var item in result)
                {
                    if (item.ConfigName == "SPLASH_SCREENS")
                    {
                        splashScreens = JsonConvert.DeserializeObject<List<ImageData>>(item.ConfigValue);
                    }
                }
                APIResponse response = new APIResponse();
                response.Success = true;
                response.Result = splashScreens;
                response.Message = "Successfully retrieved SplashScreens data";

                return Ok(response);
            }
            catch (Exception ex)
            {
                APIResponse response = new APIResponse();
                response.Success = false;
                response.Result = null;
                response.Message = "Failed to retrieve SplashScreens data " + ex;
                return Ok(response);
            }
        }

        [HttpGet]
        [Route("GetBannersConfig")]
        public async Task<IActionResult> GetBannersConfig()
        {
            try
            {
                var result = await _mobileAppConfigurationService.GetMobileAppConfigList();

                List<ImageData> banners = new List<ImageData>();

                foreach (var item in result)
                {
                    if (item.ConfigName == "BANNERS")
                    {
                        banners = JsonConvert.DeserializeObject<List<ImageData>>(item.ConfigValue);
                    }
                }

                APIResponse response = new APIResponse()
                {
                   Success = true,
                    Result = banners,
                    Message = "Successfully retrieved banners data"
                };
                

                return Ok(response);
            }
            catch (Exception ex)
            {
                APIResponse response = new APIResponse()
                { 
                    Success = false,
                    Result = null,
                    Message = "Failed to retrieve banners data " + ex
                };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("UpdateMobileAppConfig")]
        public async Task<ServiceResult> UpdateMobileAppConfig([FromBody] MobileAppConfigurationUpdateDTO configData)
        {
            var result = await _mobileAppConfigurationService.UpdateMobileConfig(configData);
            return result;
        }

        [HttpPost]
        [Route("UpdateGeneralConfig")]
        public async Task<IActionResult> UpdateGeneralConfig([FromBody] GeneralConfiguration configData)
        {
            var result = await _mobileAppConfigurationService.UpdateGeneralConfig(configData);
            if (result == null)
            {
                return Ok(new APIResponse()
                {
                    Success = false,
                    Message = "Internal Error",
                });
            }
            UpdateConfigDTO updateConfigDTO = new UpdateConfigDTO()
            {
                name = "CONFIGURATION_UPDATE",
                value = "true",
                updatedBy = "System"
            };

            var configResponse = await _mobileAppConfigurationService.UpdateConfigByName(updateConfigDTO);

            if (configResponse == null)
            {
                return Ok(new APIResponse()
                {
                    Success = false,
                    Message = "Internal Error",
                });
            }
            return Ok(result);
        }

        [HttpPost]
        [Route("UpdateAppUrlConfig")]
        public async Task<IActionResult> UpdateAppUrlConfig([FromBody] List<UrlObject> configData)
        {
            var result = await _mobileAppConfigurationService.UpdateAppUrlConfig(configData);
            if (result == null)
            {
                return Ok(new APIResponse()
                {
                    Success = false,
                    Message = "Internal Error",
                });
            }

            UpdateConfigDTO updateConfigDTO = new UpdateConfigDTO()
            {
                name = "CONFIGURATION_UPDATE",
                value = "true",
                updatedBy = "System"
            };
            var configResponse = await _mobileAppConfigurationService.UpdateConfigByName(updateConfigDTO);

            if (configResponse == null)
            {
                return Ok(new APIResponse()
                {
                    Success = false,
                    Message = "Internal Error",
                });
            }
            return Ok(result);
        }

        [HttpPost]
        [Route("UpdateBannerConfig")]
        public async Task<IActionResult> UpdateBannerConfig([FromBody] List<ImageData> configData)
        {
            var result = await _mobileAppConfigurationService.UpdateBannerConfig(configData);

            if (result == null)
            {
                return Ok(new APIResponse()
                {
                    Success = false,
                    Message = "Internal Error",
                });
            }

            UpdateConfigDTO updateConfigDTO = new UpdateConfigDTO()
            {
                name = "CONFIGURATION_UPDATE",
                value = "true",
                updatedBy = "System"
            };

            var configResponse = await _mobileAppConfigurationService.UpdateConfigByName(updateConfigDTO);
            if (configResponse == null)
            {
                return Ok(new APIResponse()
                {
                    Success = false,
                    Message = "Internal Error",
                });
            }

            return Ok(result);
        }

        [HttpPost]
        [Route("UpdateSplashScreenConfig")]
        public async Task<IActionResult> UpdateSplashScreenConfig([FromBody] List<ImageData> configData)
        {
            var result = await _mobileAppConfigurationService.UpdateSplashScreenConfig(configData);
            if (result == null)
            {
                return Ok(new APIResponse()
                {
                    Success = false,
                    Message = "Internal Error",
                });
            }

            UpdateConfigDTO updateConfigDTO = new UpdateConfigDTO()
            {
                name = "CONFIGURATION_UPDATE",
                value = "true",
                updatedBy = "System"
            };

            var configResponse = await _mobileAppConfigurationService.UpdateConfigByName(updateConfigDTO);

            if (configResponse == null)
            {
                return Ok(new APIResponse()
                {
                    Success = false,
                    Message = "Internal Error",
                });
            }
            return Ok(result);
        }

        [HttpGet]
        [Route("GetConfigByName")]
        public async Task<IActionResult> GetConfigByName(string name)
        {
            var result = await _mobileAppConfigurationService.GetConfigByName(name);
            if (result == null)
            {
                return Ok(new APIResponse()
                {
                    Success = false,
                    Message = "Internal Error",
                });
            }
            return Ok(result);
        }

        [HttpPost]
        [Route("UpdateConfigByName")]
        public async Task<IActionResult> UpdateConfigByName(UpdateConfigDTO updateConfigDTO)
        {
            var config = await _mobileAppConfigurationService.UpdateConfigByName(updateConfigDTO);
            APIResponse result = new APIResponse();
            if (config==null || !config.Success)
            {
                result.Success = false;
                result.Message = config.Message;
                return Ok(result);
            }
            var updateConfig=await _configStatusService.UpdateStatus(updateConfigDTO.name,true,updateConfigDTO.updatedBy);

            if(result==null || !result.Success)
            {
                result.Success = false;
                result.Message = config.Message;
            }
            result.Success = true;
            result.Message = config.Message;
            return Ok(result);
        }

        [HttpGet]
        [Route("GetUpdateStatus")]
        public async Task<IActionResult> GetUpdateStatus()
        {
            var result = await _mobileAppConfigurationService.GetConfigByName("CONFIGURATION_UPDATE");
            if (result == null)
            {
                return Ok(new APIResponse()
                {
                    Success = false,
                    Message = "Internal Error",
                });
            }
            var updateResult = (GeneralConfig)result.Resource;
            APIResponse response = new APIResponse()
            {
                Success= result.Success,
                Message= result.Message,
                Result= updateResult.ConfigValue
            };

            return Ok(response);
        }
    }
}