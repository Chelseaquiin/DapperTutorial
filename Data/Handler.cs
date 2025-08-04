using Dapper;
using Dapper.Contrib.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Models;
using System.Data;
using System.Data.SqlClient;

namespace Data
{
    public interface IHandler
    {
        Task<bool> AddPerson(Person person);
        Task<bool> DeletePerson(Person person);
        Task<Person?> GetPerson(string id);
        Task<bool> UpdatePerson(Person person);
    }
    public class Handler : IHandler
    {
        private readonly string _context;
        private readonly IConfiguration _config;
        private readonly ILogger<Handler> _logger;
        public Handler(IConfiguration config)
        {
               _config = config;
            _context = _config["DB:ConnectionStrings"];
        }
        public async Task<Person?> GetPerson(string id)
        {
            var connection = new SqlConnection(_context);
            Person? person = null;
            try
            {
                await connection.OpenAsync();
                var parameters = new DynamicParameters();
                parameters.Add("id", id);
                var Qry = "SELECT TOP(1) * FROM Person WHERE Id = @id";

                //You can use storedprocedure in place of query. If it's stored procedure, change CommandType.Text to CommandType.StoredProcedure
                person = await connection.QueryFirstOrDefaultAsync<Person>(Qry, parameters, null, null, CommandType.Text);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetPerson");
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                    await connection.CloseAsync();
            }

            return person;
        }

        public async Task<bool> AddPerson(Person person)
        {
            var con = new SqlConnection(_context);
            bool result = false;
            try
            {
                await con.OpenAsync();

                await con.InsertAsync<Person>(person);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AddPerson");
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                    await con.CloseAsync();
            }

            return result;
        }

        public async Task<bool> UpdatePerson(Person person)
        {
            var con = new SqlConnection(_context);
            bool result = false;
            try
            {
                await con.OpenAsync();
                var res = await con.UpdateAsync<Person>(person);
                result = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdatePerson");
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                    await con.CloseAsync();
            }
            return result;
        }

        public async Task<bool> DeletePerson(Person person)
        {
            var con = new SqlConnection(_context);
            bool result = false;
            try
            {
                await con.OpenAsync();
                var res = await con.DeleteAsync<Person>(person);
                result = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeletePerson");
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                    await con.CloseAsync();
            }
            return result;
        }

        
    }
}
