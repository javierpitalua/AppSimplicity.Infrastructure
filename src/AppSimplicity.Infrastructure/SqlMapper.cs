using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public abstract class SqlMapper<T> where T: class
    {
        private readonly DbContext _db;

        protected SqlMapper(DbContext db)
        {
            _db = db;
        }

        protected async Task<IEnumerable<T>> MapFromStoredProcedure(string storedProcedure, Dictionary<string, object> parameters,
            CancellationToken cancellationToken)
        {
            var connection = _db.Database.GetDbConnection();
            
            var closeConnection = false;
            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync(cancellationToken);
                closeConnection = true;
            }

            var items = 
                await connection.QueryAsync<T>(
                    storedProcedure, 
                    parameters, 
                    commandType: CommandType.StoredProcedure);
            
            if (closeConnection)
            {
                await connection.CloseAsync();
            }
            
            return items;
        }
        
        public async Task<IEnumerable<T>> MapFromStoredProcedure(string storedProcedure, CancellationToken cancellationToken)
        {
            var connection = _db.Database.GetDbConnection();
            
            var closeConnection = false;
            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync(cancellationToken);
                closeConnection = true;
            }

            var items = 
                await connection.QueryAsync<T>(
                    storedProcedure, 
                    commandType: CommandType.StoredProcedure);
            
            if (closeConnection)
            {
                await connection.CloseAsync();
            }
            
            return items;
        }
    }
}