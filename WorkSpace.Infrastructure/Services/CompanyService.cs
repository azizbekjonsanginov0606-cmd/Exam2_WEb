using Dapper;
using Microsoft.Extensions.Logging;
using WorkSpace.Domain.Dtos;
using WorkSpace.Domain.Entities;
using WorkSpace.Infrastructure.Interfaces;

namespace WorkSpace.Infrastructure.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly IDbConnectionContext _context;
        private readonly ILogger<CompanyService> _logger;

        public CompanyService(IDbConnectionContext context, ILogger<CompanyService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Company>> GetAllAsync()
        {
            using var db = _context.CreateConnection();

            var companies = await db.QueryWithLogAsync<Company>(
                "SELECT * FROM companies",
                null,
                _logger
            );

            return companies.ToList();
        }

        public async Task<Company?> GetByIdAsync(int id)
        {
            using var db = _context.CreateConnection();

            var company = await db.QueryWithLogAsync<Company>(
                "SELECT * FROM companies WHERE id = @Id",
                new { Id = id },
                _logger
            );

            return company.FirstOrDefault();
        }

        public async Task<ActionService<Company>> CreateAsync(Company company)
        {
            try
            {
                using var db = _context.CreateConnection();
                var sql = @"
            INSERT INTO companies(name, phone, email, created_at)
            VALUES (@Name, @Phone, @Email, now())
            RETURNING id;
        ";

                var id = await db.ExecuteScalarWithLogAsync<int>(sql, company, _logger);

                company.Id = id;

                return new ActionService<Company>
                {
                    Success = true,
                    Message = "Company successfully created",
                    Data = company
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating company");
                return new ActionService<Company>
                {
                    Success = false,
                    Message = "Failed to create company",
                    Data = null
                };
            }
        }

        public async Task<ActionService<Company>> UpdateAsync(int id, Company company)
        {
            try
            {
                using var db = _context.CreateConnection();
                var sql = @"
            UPDATE companies
            SET name = @Name,
                phone = @Phone,
                email = @Email
            WHERE id = @Id
        ";

                var rows = await db.ExecuteWithLogAsync(sql, new { company.Name, company.Phone, company.Email, Id = id }, _logger);

                if (rows == 0)
                    return new ActionService<Company>
                    {
                        Success = false,
                        Message = "Company not found",
                        Data = null
                    };

                company.Id = id;
                return new ActionService<Company>
                {
                    Success = true,
                    Message = "Company successfully updated",
                    Data = company
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating company");
                return new ActionService<Company>
                {
                    Success = false,
                    Message = "Failed to update company",
                    Data = null
                };
            }
        }

        public async Task<ActionService<Company>> DeleteAsync(int id)
        {
            try
            {
                using var db = _context.CreateConnection();
                var sql = "DELETE FROM companies WHERE id = @Id";
                var rows = await db.ExecuteWithLogAsync(sql, new { Id = id }, _logger);

                return new ActionService<Company>
                {
                    Success = rows > 0,
                    Message = rows > 0 ? "Company successfully deleted" : "Company not found",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting company");
                return new ActionService<Company>
                {
                    Success = false,
                    Message = "Failed to delete company",
                    Data = null
                };
            }
        }

        
    }
}