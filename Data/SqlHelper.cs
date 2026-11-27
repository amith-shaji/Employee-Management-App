using EmployeeManagement.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeManagement.Data
{
    public static class SqlHelper
    {
        public static void AddDecimal(SqlCommand command, string name, decimal? value, byte precision, byte scale)
        {
            SqlParameter param = command.Parameters.Add(name, SqlDbType.Decimal);
            param.Precision = precision;
            param.Scale = scale;
            param.Value = value.HasValue? value : DBNull.Value;
        }

    }
}
