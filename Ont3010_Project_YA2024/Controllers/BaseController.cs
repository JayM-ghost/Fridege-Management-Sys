using Microsoft.AspNetCore.Mvc;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Data.Helpers;
using Ont3010_Project_YA2024.Models.admin;
using System;
using System.Threading.Tasks;

public class BaseController : Controller
{
    protected readonly BusinessService _businessService;
    protected readonly ApplicationDbContext _context;

    public BaseController(BusinessService businessService, ApplicationDbContext context)
    {
        _businessService = businessService;
        _context = context;
    }

    protected async Task SetLayoutData()
    {
        var business = await _businessService.GetBusinessAsync();
        var setting = await _businessService.GetSettingAsync();

        ViewBag.BusinessName = setting?.BusinessName ?? "Default Name";
        ViewBag.ContactEmail = setting?.ContactEmail ?? "default@example.com";
        ViewBag.ContactPhone = setting?.ContactPhone ?? "000-000-0000";
        ViewBag.Address = $"{setting?.Business.Street}, {setting?.Business.City},  {setting?.Business.PostalCode}, {setting?.Business.StateProvince}, {setting?.Business.Country}"; // if iwant to use the whole address
        ViewBag.Street = setting?.Business.Street ?? "Default Street";
        ViewBag.City = setting?.Business.City ?? "Default City";
        ViewBag.StateProvince = setting?.Business.StateProvince ?? "Default Province";
        ViewBag.Country = setting?.Business.Country ?? "Default Country";
        ViewBag.Slogan = business?.Slogan ?? "Your business slogan goes here.";

        if (setting?.BusinessLogo != null)
        {
            string businessLogoBase64 = Convert.ToBase64String(setting.BusinessLogo);
            ViewBag.BusinessLogo = $"data:image/jpeg;base64,{businessLogoBase64}";
        }
        else
        {
            ViewBag.BusinessLogo = "/path/to/default/logo.png"; // Provide a default logo path if needed
        }

        if (setting?.CoverPhoto != null)
        {
            string coverPhotoBase64 = Convert.ToBase64String(setting.CoverPhoto);
            ViewBag.CoverPhoto = $"data:image/jpeg;base64,{coverPhotoBase64}";
        }
        else
        {
            ViewBag.CoverPhoto = "/path/to/default/cover/photo.jpg"; // Provide a default cover photo path if needed
        }


    }
}
