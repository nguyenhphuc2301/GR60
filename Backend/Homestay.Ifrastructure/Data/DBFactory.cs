using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homestay.Ifrastructure.Data
{
    //DBFactory dùng để kết nối và quản lý transaction, và connection
    public class DBFactory : IDisposable
    {
        private readonly MySqlConnection _sqlConnection;
        private  MySqlTransaction? _sqlTransaction;
        public MySqlConnection GetConnection => _sqlConnection; 
        public MySqlTransaction? GetTransaction => _sqlTransaction;
        public DBFactory(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            _sqlConnection = new MySqlConnection(connectionString);
            _sqlConnection.Open();
        }  
        public void BeginTransaction()
        {
            if(_sqlTransaction == null)
            {
                _sqlTransaction = _sqlConnection.BeginTransaction();
            }
        }
        public void commit()
        {
            _sqlTransaction?.Commit();
            //Transaction đã xong → dọn dẹp → reset trạng thái về ban đầu
            _sqlTransaction?.Dispose();
            _sqlTransaction = null;
        }
        public void Rollback()
        {
            _sqlTransaction?.Rollback();
            _sqlTransaction?.Dispose();
            _sqlTransaction = null;
        }


        public void Dispose()
        {
            _sqlTransaction?.Dispose();
            _sqlConnection.Dispose();
        }
    }
}
