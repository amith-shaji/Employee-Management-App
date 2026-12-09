using EmployeeManagement.Data;
using EmployeeManagement.Enums;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

namespace EmployeeManagement.Controllers
{
    public class EmployeeController(DbConnection dbConnection) : Controller
    {
        private readonly DbConnection _dbConnection = dbConnection;
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee)
        {
            if (employee == null || employee.Id < 0)
            {
                return BadRequest("Invalid Employee Details");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();

                if (SqlHelper.EmployeeExists(connection, "Mobile", employee.Mobile))
                {
                    ModelState.AddModelError("Mobile", "Mobile number already exists.");
                }
                if (SqlHelper.EmployeeExists(connection, "Email", employee.Email))
                {
                    ModelState.AddModelError("Email", "Email already exists.");
                }
                if (SqlHelper.EmployeeExists(connection, "EmployeeName", employee.EmployeeName))
                {
                    ModelState.AddModelError("EmployeeName", "Employee with this name already exists.");
                }
                StringBuilder query = new StringBuilder(@"SELECT 1 FROM Department WHERE Id = @DepId");
                using SqlCommand sqldepartmentCommand = new SqlCommand(query.ToString(), connection);
                {
                    sqldepartmentCommand.Parameters.Add("@DepId", SqlDbType.BigInt).Value = employee.DepartmentId;
                    var exists = sqldepartmentCommand.ExecuteScalar();
                    if (exists == null)
                    {
                        ModelState.AddModelError(nameof(employee.DepartmentId), "Selected department does not exist.");
                    }
                }
                StringBuilder checkquery = new StringBuilder(@"SELECT 1 FROM Qualification WHERE Id = @QualificationId");
                using SqlCommand sqlqualificationCommand = new SqlCommand(checkquery.ToString(), connection);
                {
                    sqlqualificationCommand.Parameters.Add("@QualificationId", SqlDbType.BigInt).Value = employee.QualificationId;
                    var exists = sqlqualificationCommand.ExecuteScalar();
                    if (exists == null)
                    {
                        ModelState.AddModelError(nameof(employee.QualificationId), "Selected qualification does not exist.");
                    }
                }
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();
                StringBuilder query = new StringBuilder(@"INSERT INTO Employee (EmployeeName, DepartmentId, Position, JoiningDate, Salary, QualificationID, Mobile, Email) VALUES 
                                           (@employeeName, @departmentId, @position, @joiningDate, @salary, @qualificationId, @mobile, @email)");

                using SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection);
                {
                    SqlHelper.AddEmployeeParameters(sqlCommand, employee);
                    var result = sqlCommand.ExecuteNonQuery();

                    if (result == 0)
                    {
                        return BadRequest("Employee could not be added.");
                    }
                    if (result > 0)
                    {
                        List<(INotification Notification, string Recipient)> notifications = new()
                        {
                           (new EmailNotification(), employee.Email),
                           (new SmsNotification(), employee.Mobile)
                        };

                        foreach (var item in notifications)
                        {
                            item.Notification.Send("Welcome to our company!", item.Recipient);
                        }
                    }
                }

            }
            return Ok(new { message = "Employee Added Successfully" });
        }

        [HttpGet]
        public IActionResult GetEmployee(long? employeeId)
        {
            if (!employeeId.HasValue || employeeId <= 0)
            {
                return BadRequest("Please provide a valid employee ID.");
            }
            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();
                StringBuilder query = new StringBuilder(@"SELECT Id, EmployeeName, DepartmentId,
                       Position, JoiningDate, Salary,
                       QualificationId, Mobile, Email
                FROM Employee WHERE Id = @empId");

                using SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection);
                sqlCommand.Parameters.Add("@empId", SqlDbType.BigInt).Value = employeeId;
                using SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    Employee employee = new()
                    {
                        Id = Convert.ToInt64(reader["Id"]),
                        EmployeeName = reader["EmployeeName"].ToString() ?? "",
                        DepartmentId = Convert.ToInt64(reader["DepartmentId"]),
                        Position = reader["Position"].ToString() ?? "",
                        JoiningDate = DateOnly.FromDateTime(Convert.ToDateTime(reader["JoiningDate"])),
                        Salary = Convert.ToDecimal(reader["Salary"]),
                        QualificationId = Convert.ToInt64(reader["QualificationId"]),
                        Mobile = reader["Mobile"].ToString() ?? "",
                        Email = reader["Email"].ToString() ?? ""
                    };
                    return Json(employee);
                }
            }
            return NotFound();
        }

        [HttpPut]
        [ValidateAntiForgeryToken]
        public IActionResult EditEmployee(Employee employee)
        {
            if (employee.Id <= 0)
            {
                return BadRequest("Invalid employee ID.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();


                if (SqlHelper.EmployeeExists(connection, "Mobile", employee.Mobile))
                {
                    ModelState.AddModelError("Mobile", "Mobile number already exists.");
                }
                if (SqlHelper.EmployeeExists(connection, "Email", employee.Email))
                {
                    ModelState.AddModelError("Email", "Email already exists.");
                }
                if (SqlHelper.EmployeeExists(connection, "EmployeeName", employee.EmployeeName))
                {
                    ModelState.AddModelError("EmployeeName", "Employee with this name already exists.");
                }

                StringBuilder query = new StringBuilder(@"UPDATE Employee SET EmployeeName = @employeeName, DepartmentId = @DepartmentId, Position = @Position, JoiningDate = @JoiningDate,
                 Salary = @Salary, QualificationID = @qualificationId, Mobile = @mobile, Email = @email WHERE Id = @employeeId");

                using SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection);
                {
                    SqlHelper.AddEmployeeParameters(sqlCommand, employee);
                    sqlCommand.Parameters.Add("@employeeId", SqlDbType.BigInt).Value = employee.Id;
                    var result = sqlCommand.ExecuteNonQuery();
                    if (result == 0)
                    {
                        return NotFound("Employee not found.");
                    }
                }
            }
            return Ok(new { message = "Employee Details updated succesfully." });
        }

        [HttpDelete]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromBody] long[] employeeIds)
        {
            if (employeeIds == null || employeeIds.Length == 0)
            {
                return BadRequest("Choose an employee to delete.");
            }
            if (employeeIds.Any(id => id <= 0))
            {
                return BadRequest("Invalid employee ID.");
            }
            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();
                foreach (long employeeId in employeeIds)
                {
                    StringBuilder query = new StringBuilder(@"Delete FROM Employee WHERE Id = @employeeId");
                    using SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection);
                    {
                        sqlCommand.Parameters.Add("@employeeId", SqlDbType.BigInt).Value = employeeId;
                        var result = sqlCommand.ExecuteNonQuery();
                    }

                }
            }
            return Ok(new { message = "Employee deleted successfully!" });
        }

        [HttpGet("Employee/EmployeeDetails/{employeeId}")]
        public IActionResult EmployeeDetails(long? employeeId)
        {
            if (!employeeId.HasValue || employeeId <= 0)
            {
                return BadRequest("Enter a Valid Employee Id");
            }
            EmployeeViewModel? employee = null;
            List<AttendanceViewModel> attendanceDetails = [];
            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();
                StringBuilder query = new StringBuilder(@"
                SELECT e.Id  AS EmployeeId, e.EmployeeName, d.DepartmentName,
                       e.Position, e.JoiningDate, e.Salary,
                       q.QualificationName, e.Mobile, e.Email
                FROM Employee e
                INNER JOIN Department d ON e.DepartmentId = d.Id
                INNER JOIN Qualification q ON e.QualificationId = q.Id WHERE e.iD = @employeeId
            ");
                using SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection);
                sqlCommand.Parameters.Add("@employeeId", SqlDbType.BigInt).Value = employeeId;
                using SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    employee = new EmployeeViewModel();
                    employee.Id = Convert.ToInt64(reader["EmployeeId"]);
                    employee.EmployeeName = reader["EmployeeName"].ToString() ?? "";
                    employee.DepartmentName = reader["DepartmentName"].ToString() ?? "";
                    employee.Position = reader["Position"].ToString() ?? "";
                    employee.JoiningDate = DateOnly.FromDateTime(Convert.ToDateTime(reader["JoiningDate"]));
                    employee.Salary = Convert.ToDecimal(reader["Salary"]);
                    employee.QualificationName = reader["QualificationName"].ToString() ?? "";
                    employee.Mobile = reader["Mobile"].ToString() ?? "";
                    employee.Email = reader["Email"].ToString() ?? "";
                }
                if (employee == null)
                {
                    return NotFound("No Employee Found");
                }

            }

            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();
                StringBuilder query = new StringBuilder(@"
                SELECT a.Id as AttendanceId, a.EmployeeId as EmployeeId, a.AttendanceDate, a.status_id, s.statusName, a.hours, a.leave_type
                FROM Attendance a INNER JOIN Status s ON a.status_id = s.Id WHERE a.employeeId = @employeeId
            ");
                using SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection);
                sqlCommand.Parameters.Add("@employeeId", SqlDbType.BigInt).Value = employeeId;
                DataTable attendanceTable = new DataTable();
                attendanceTable.Load(sqlCommand.ExecuteReader());
                foreach (DataRow row in attendanceTable.Rows)
                {
                    AttendanceViewModel attendance = new AttendanceViewModel();
                    attendance.Id = Convert.ToInt64(row["AttendanceId"]);
                    attendance.EmployeeId = Convert.ToInt64(row["EmployeeId"]);
                    attendance.AttendanceDate = DateOnly.FromDateTime(Convert.ToDateTime(row["AttendanceDate"]));
                    attendance.Hours = row.IsNull("hours") ? null : Convert.ToDecimal(row["hours"]);
                    attendance.StatusName = row["statusName"].ToString() ?? "";
                    string input = row["leave_type"].ToString() ?? "";
                    attendance.LeaveType = Enum.TryParse<LeaveType>(input, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed) ? parsed : null;
                    attendanceDetails.Add(attendance);
                }

            }
            EmployeeDetailsView employeeDetails = new()
            {
                Employeedetails = employee,
                Attendancedetails = attendanceDetails
            };
            return View(employeeDetails);
        }


        [HttpGet]
        public IActionResult GetStatus()
        {
            List<Status> statusList = [];
            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();
                StringBuilder query = new StringBuilder(@"SELECT Id, statusName FROM Status");
                using SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection);
                using SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    Status status = new()
                    {
                        Id = Convert.ToInt64(reader["Id"]),
                        StatusName = reader["statusName"].ToString() ?? ""
                    };
                    statusList.Add(status);
                }
            }
            return Json(statusList);
        }

        [HttpGet]
        public IActionResult GetLeaveTypes()
        {
            string[] leaveTypes = Enum.GetNames<LeaveType>();
            return Json(leaveTypes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddAttendance(Attendance attendance)
        {
            if (attendance == null)
            {
                return BadRequest("Invalid attendance details.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();

                bool exists = SqlHelper.AttendanceExists(connection, attendance);
                if(exists)
                {
                    ModelState.AddModelError(nameof(attendance.AttendanceDate), "Attendance already exists for this employee on this date.");

                    return BadRequest(ModelState);
                }


                StringBuilder query = new StringBuilder(@"INSERT INTO Attendance (EmployeeId, AttendanceDate, status_id, hours, leave_type)
                 VALUES (@employeeId, @date, @status, @hours, @leave_type)");
                using SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection);
                sqlCommand.Parameters.Add("@employeeId", SqlDbType.BigInt).Value = attendance.EmployeeId;
                sqlCommand.Parameters.Add("@date", SqlDbType.Date).Value = attendance.AttendanceDate;
                sqlCommand.Parameters.Add("@status", SqlDbType.BigInt).Value = attendance.StatusId;
                SqlHelper.AddDecimal(sqlCommand, "@hours", attendance.Hours, 4, 2);
                sqlCommand.Parameters.Add("@leave_type", SqlDbType.NVarChar, 30).Value = attendance.LeaveType.HasValue ? attendance.LeaveType.Value.ToString() : DBNull.Value;
                var result = sqlCommand.ExecuteNonQuery();
                if (result == 0)
                {
                    return BadRequest("Attendance could not be added.");
                }
            }

            return Ok(new { message = "Attendance added succesfully" });

        }

        [HttpGet]
        public IActionResult GetAttendanceDetails(long? attendanceId)
        {
            if (!attendanceId.HasValue || attendanceId <= 0)
            {
                return BadRequest("Enter Valid number");
            }
            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();
                StringBuilder query = new StringBuilder(@"SELECT Id, AttendanceDate, status_id, hours, leave_type FROM Attendance WHERE Id = @attendanceId");
                using SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection);
                sqlCommand.Parameters.Add("@attendanceId", SqlDbType.BigInt).Value = attendanceId.Value;
                using SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    string input = reader["leave_type"].ToString() ?? "";
                    Attendance attendance = new()
                    {
                        Id = Convert.ToInt64(reader["Id"]),
                        AttendanceDate = DateOnly.FromDateTime(Convert.ToDateTime(reader["AttendanceDate"])),
                        Hours = reader["hours"] == DBNull.Value ? null : Convert.ToDecimal(reader["hours"]),
                        StatusId = Convert.ToInt64(reader["status_id"]),
                        LeaveType = Enum.TryParse<LeaveType>(input, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed) ? parsed : null
                    };
                    return Json(attendance);
                }
            }
            return NotFound("Attendance record not found");
        }

        [HttpPut]
        [ValidateAntiForgeryToken]
        public IActionResult EditAttendance(Attendance attendance)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();

                bool exists = SqlHelper.AttendanceExists(connection, attendance, attendance.Id);
                if (exists)
                {
                    if (exists)
                    {
                        ModelState.AddModelError(nameof(attendance.AttendanceDate), "Attendance already exists for this employee on this date.");

                        return BadRequest(ModelState);
                    }
                }

                StringBuilder query = new StringBuilder(@"UPDATE Attendance SET AttendanceDate = @date, status_id = @status_id, hours = @hours, leave_type = @leave_type WHERE Id = @attendanceId");
                using SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection);
                sqlCommand.Parameters.Add("@date", SqlDbType.Date).Value = attendance.AttendanceDate;
                sqlCommand.Parameters.Add("@status_id", SqlDbType.BigInt).Value = attendance.StatusId;
                SqlHelper.AddDecimal(sqlCommand, "@hours", attendance.Hours, 4, 2);
                sqlCommand.Parameters.Add("@leave_type", SqlDbType.NVarChar, 30).Value = attendance.LeaveType.HasValue ? attendance.LeaveType.Value.ToString() : DBNull.Value;
                sqlCommand.Parameters.Add("@attendanceId", SqlDbType.BigInt).Value = attendance.Id;
                var result = sqlCommand.ExecuteNonQuery();
                if(result == 0)
                {
                    return NotFound("No attendance details updated");
                }
            }
            return Ok(new { message = "Attendance Details Updated Successfully" });
        }

        [HttpDelete]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAttendance([FromBody] long[] attendanceIds)
        {
            if (attendanceIds == null || attendanceIds.Length == 0)
            {
                return BadRequest("Choose attendance details to delete");
            }
            if (attendanceIds.Any(id => id <= 0))
            {
                return BadRequest("Invalid attendance ID.");
            }
            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();
                StringBuilder query = new StringBuilder(@"DELETE FROM Attendance WHERE Id = @attendanceId");
                using SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection);
                SqlParameter sqlParameter = sqlCommand.Parameters.Add("@attendanceId", SqlDbType.BigInt);
                foreach (long attendance in attendanceIds) {
                 
                    sqlParameter.Value = attendance; 
                    sqlCommand.ExecuteNonQuery();
               }
            }
            return Ok(new { message = "Attendance deleted successfully" });
        }
    }
}
