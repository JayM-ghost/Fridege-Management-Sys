using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Ont3010_Project_YA2024.Data;
using Ont3010_Project_YA2024.Models.admin;
using System.Threading.Tasks;

namespace Ont3010_Project_YA2024.Data
{
    public class BusinessService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BusinessService> _logger;

        public BusinessService(ApplicationDbContext context, ILogger<BusinessService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Business> GetBusinessAsync()
        {
            try
            {
                return await _context.Businesses.FirstOrDefaultAsync(b => b.BusinessId == 1);
            }
            catch (Exception ex)
            {
                // Log the exception
                _logger.LogError(ex, "Error retrieving business.");
                throw;
            }
        }

        public async Task<Setting> GetSettingAsync()
        {
            try
            {
                return await _context.Settings.Include(s => s.Business).FirstOrDefaultAsync(s => s.SettingId == 1);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "An error occurred while getting the setting.");
                throw;
            }
        }
    }
}
