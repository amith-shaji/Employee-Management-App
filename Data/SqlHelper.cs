using EmployeeManagement.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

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

        public static void AddEmployeeParameters(SqlCommand sqlCommand, Employee employee)
        {
            sqlCommand.Parameters.Add("@employeeName", SqlDbType.NVarChar, 100).Value = employee.EmployeeName;
            sqlCommand.Parameters.Add("@DepartmentId", SqlDbType.BigInt).Value = employee.DepartmentId;
            sqlCommand.Parameters.Add("@Position", SqlDbType.NVarChar, 50).Value = employee.Position;
            sqlCommand.Parameters.Add("@JoiningDate", SqlDbType.Date).Value = employee.JoiningDate;

            AddDecimal(sqlCommand, "@Salary", employee.Salary, 10, 2);

            sqlCommand.Parameters.Add("@qualificationId", SqlDbType.BigInt).Value = employee.QualificationId;
            sqlCommand.Parameters.Add("@mobile", SqlDbType.NVarChar, 20).Value = employee.Mobile;
            sqlCommand.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = employee.Email;
        }

        public static bool AttendanceExists(SqlConnection connection, Attendance attendance, long? attendanceId = null)
        {
            StringBuilder query = new StringBuilder(
                @"SELECT COUNT(*) FROM Attendance
          WHERE EmployeeId = @employeeId
          AND AttendanceDate = @date");

            if (attendanceId.HasValue)
            {
                query.Append(" AND Id != @attendanceId");
            }

            using SqlCommand command = new SqlCommand(query.ToString(), connection);

            command.Parameters.Add("@employeeId", SqlDbType.BigInt).Value = attendance.EmployeeId;
            command.Parameters.Add("@date", SqlDbType.Date).Value = attendance.AttendanceDate;

            if (attendanceId.HasValue)
            {
                command.Parameters.Add("@attendanceId", SqlDbType.BigInt).Value = attendanceId.Value;
            }

            int count = (int)command.ExecuteScalar();

            return count > 0;
        }

        public static bool EmployeeExists(SqlConnection connection, string column, string value)
        {
            StringBuilder query = new StringBuilder($@"SELECT COUNT(*) FROM Employee WHERE {column} = @searchWord");
            using SqlCommand command = new SqlCommand(query.ToString(), connection);

            command.Parameters.Add("@searchWord", SqlDbType.NVarChar).Value = value;
            int count = (int)command.ExecuteScalar();
            return count > 0;
        }

    }

}
