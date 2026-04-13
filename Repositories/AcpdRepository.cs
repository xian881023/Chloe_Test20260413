using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using Chloe_Test20260413.Models;

namespace Chloe_Test20260413.Repositories
{
    public class AcpdRepository
    {
        private readonly string _connectionString;
        public AcpdRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IEnumerable<Acpd>> GetAllAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            string sql = "SELECT * FROM MyOffice_ACPD";
            return await conn.QueryAsync<Acpd>(sql);
        }

        public async Task<string> CreateAsync(Acpd entity)
        {
            using var conn = new SqlConnection(_connectionString);

            var p = new DynamicParameters();
            p.Add("@TableName", "MyOffice_ACPD");
            p.Add("@ReturnSID", dbType: DbType.String, direction: ParameterDirection.Output, size: 20);

            await conn.ExecuteAsync("NEWSID", p, commandType: CommandType.StoredProcedure);
            string newId = p.Get<string>("@ReturnSID");

            string sql = @"INSERT INTO MyOffice_ACPD (ACPD_SID, ACPD_Cname, ACPD_LoginID, ACPD_Status) 
                           VALUES (@sid, @name, @loginId, 0)";

            await conn.ExecuteAsync(sql, new { sid = newId, name = entity.ACPD_Cname, loginId = entity.ACPD_LoginID });

            return newId;
        }
        public async Task<Acpd?> GetByIdAsync(string id)
        {
            using var conn = new SqlConnection(_connectionString);
            string sql = "SELECT * FROM MyOffice_ACPD WHERE ACPD_SID = @sid";
            return await conn.QueryFirstOrDefaultAsync<Acpd>(sql, new { sid = id });
        }

        public async Task<bool> UpdateAsync(string id, Acpd entity)
        {
            using var conn = new SqlConnection(_connectionString);
            string sql = @"UPDATE MyOffice_ACPD 
                           SET ACPD_Cname = @name, 
                               ACPD_Email = @email,
                               ACPD_UPDDateTime = GETDATE()
                           WHERE ACPD_SID = @sid";

            int rows = await conn.ExecuteAsync(sql, new
            {
                sid = id,
                name = entity.ACPD_Cname,
                email = entity.ACPD_Email
            });
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            using var conn = new SqlConnection(_connectionString);
            string sql = "DELETE FROM MyOffice_ACPD WHERE ACPD_SID = @sid";
            int rows = await conn.ExecuteAsync(sql, new { sid = id });
            return rows > 0;
        }

    }
}