using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Data;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

namespace EmployeeManagement.Controllers
{
    public class HomeController(DbConnection dbConnection) : Controller
    {
        private readonly DbConnection _dbConnection = dbConnection;

        public IActionResult Index(string? searchKeyword, EmployeeViewModel employeeViewModel)
        {
            List<EmployeeViewModel> employees = [];
            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();
                StringBuilder query = new StringBuilder(@"
                SELECT e.Id  AS EmployeeId, e.EmployeeName, d.DepartmentName,
                       e.Position, e.JoiningDate, e.Salary,
                       q.QualificationName, e.Mobile, e.Email
                FROM Employee e
                INNER JOIN Department d ON e.DepartmentId = d.Id
                INNER JOIN Qualification q ON e.QualificationId = q.Id WHERE 1=1
            ");
                if (!string.IsNullOrWhiteSpace(searchKeyword))
                {
                    query.Append(@" AND (e.EmployeeName LIKE '%' + @searchKeyword + '%' OR  d.DepartmentName  LIKE '%' + @searchKeyword + '%' OR  e.Position LIKE '%' + @searchKeyword + '%'
                     OR  CONVERT(NVARCHAR(10), e.JoiningDate, 23) LIKE '%' + @searchKeyword + '%' OR  CONVERT(NVARCHAR(20), e.Salary) LIKE '%' + @searchKeyword + '%'
                     OR  q.QualificationName LIKE '%' + @searchKeyword + '%' OR e.Mobile LIKE '%' + @searchKeyword + '%' OR e.Email LIKE '%' + @searchKeyword + '%')");
                }
                if(!string.IsNullOrWhiteSpace(employeeViewModel.EmployeeName))
                {
                    query.Append(@" AND e.EmployeeName LIKE '%' + @EmpName + '%'");
                }
                if (!string.IsNullOrWhiteSpace(employeeViewModel.DepartmentName))
                {
                    query.Append(@" AND d.DepartmentName LIKE '%' + @DepName + '%'");
                }
                if (!string.IsNullOrWhiteSpace(employeeViewModel.Position))
                {
                    query.Append(@" AND e.Position LIKE '%' + @Position + '%'");
                }
                if (employeeViewModel.JoiningDate.HasValue)
                {
                    query.Append(@" AND e.JoiningDate = @Date");
                }
                if (employeeViewModel.Salary.HasValue)
                {
                    query.Append(@" AND e.Salary = @Salary");
                }
                if (!string.IsNullOrWhiteSpace(employeeViewModel.QualificationName))
                {
                    query.Append(@" AND q.QualificationName LIKE '%' + @QualName + '%'");
                }
                if (!string.IsNullOrWhiteSpace(employeeViewModel.Mobile))
                {
                    query.Append(@" AND e.Mobile LIKE '%' + @Mobile + '%'");
                }
                if (!string.IsNullOrWhiteSpace(employeeViewModel.Email))
                {
                    query.Append(@" AND e.Email LIKE '%' + @Email + '%'");
                }
                using (SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection))
                {
                    if (!string.IsNullOrWhiteSpace(searchKeyword))
                        sqlCommand.Parameters.Add("@searchKeyword", SqlDbType.NVarChar, 100).Value = searchKeyword;

                    if (!string.IsNullOrWhiteSpace(employeeViewModel.EmployeeName))
                        sqlCommand.Parameters.Add("@EmpName", SqlDbType.NVarChar, 100).Value = employeeViewModel.EmployeeName;

                    if (!string.IsNullOrWhiteSpace(employeeViewModel.DepartmentName))
                        sqlCommand.Parameters.Add("@DepName", SqlDbType.NVarChar, 50).Value = employeeViewModel.DepartmentName;

                    if (!string.IsNullOrWhiteSpace(employeeViewModel.Position))
                        sqlCommand.Parameters.Add("@Position", SqlDbType.NVarChar, 50).Value = employeeViewModel.Position;

                    if (employeeViewModel.JoiningDate.HasValue)
                        sqlCommand.Parameters.Add("@Date", SqlDbType.Date).Value = employeeViewModel.JoiningDate.Value;


                    if (employeeViewModel.Salary.HasValue)
                    {
                        SqlHelper.AddDecimal(sqlCommand, "@Salary", employeeViewModel.Salary.Value, 10, 2);
                    }

                    if (!string.IsNullOrWhiteSpace(employeeViewModel.QualificationName))
                        sqlCommand.Parameters.Add("@QualName", SqlDbType.NVarChar, 50).Value = employeeViewModel.QualificationName;

                    if (!string.IsNullOrWhiteSpace(employeeViewModel.Mobile))
                        sqlCommand.Parameters.Add("@Mobile", SqlDbType.NVarChar, 20).Value = employeeViewModel.Mobile;

                    if (!string.IsNullOrWhiteSpace(employeeViewModel.Email))
                        sqlCommand.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = employeeViewModel.Email;
                    using SqlDataReader reader = sqlCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        EmployeeViewModel employee = new()
                        {
                            Id = Convert.ToInt64(reader["EmployeeId"]),
                            EmployeeName = reader["EmployeeName"].ToString() ?? "",
                            DepartmentName = reader["DepartmentName"].ToString() ?? "",
                            Position = reader["Position"].ToString() ?? "",
                            JoiningDate = DateOnly.FromDateTime(Convert.ToDateTime(reader["JoiningDate"])),
                            Salary = Convert.ToDecimal(reader["Salary"]),
                            QualificationName = reader["QualificationName"].ToString() ?? "",
                            Mobile = reader["Mobile"].ToString() ?? "",
                            Email = reader["Email"].ToString() ?? ""
                        };
                        employees.Add(employee);
                    }
                }
            }
            return View(employees);
        }

        [HttpGet]
        public IActionResult GetQualifications(long? departmentId)
        {
            
            if (!departmentId.HasValue || departmentId.Value <= 0)
            {
                return BadRequest("Please provide a valid department ID.");
            }

            List<Qualification> qualifications = [];


            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();
                StringBuilder query = new StringBuilder("SELECT Id, QualificationName, DepartmentId from Qualification WHERE DepartmentId = @deptId");
                using (SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection))
                {
                    sqlCommand.Parameters.Add("@deptId", SqlDbType.BigInt).Value = departmentId.Value;
                    using SqlDataReader reader = sqlCommand.ExecuteReader();
                    while(reader.Read())
                    {
                        Qualification qual = new()
                        {
                            Id = Convert.ToInt64(reader["Id"]),
                            QualificationName = reader["QualificationName"].ToString() ?? "",
                            DepartmentId = Convert.ToInt64(reader["DepartmentId"])
                        };
                        qualifications.Add(qual);
                    }
                }
            }
            return Json(qualifications);
        }

        [HttpGet]
        public IActionResult GetDepartments()
        {
            List<Department> departments = [];

            using (SqlConnection connection = _dbConnection.CreateConnection())
            {
                connection.Open();

                StringBuilder query = new StringBuilder("SELECT Id, DepartmentName FROM Department");

                using (SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection))
                {
                    using SqlDataReader reader = sqlCommand.ExecuteReader();

                    while (reader.Read())
                    {
                        departments.Add(new Department
                        {
                            Id = Convert.ToInt64(reader["Id"]),
                            DepartmentName = reader["DepartmentName"].ToString() ?? ""
                        });
                    }
                }
            }

            return Json(departments);
        }

        [HttpGet]
        public IActionResult TestPolymorphism()
        {
            List<Entity> entities = new()
        {
          new Employee { Id = 1, EmployeeName = "Rahul"}, 
          new Department { Id = 2, DepartmentName = "IT"},
          new Qualification{Id = 3,QualificationName = "BCA"}
        };
            Console.WriteLine("RunTime polymorphism");
            foreach (Entity entity in entities)
            {
                Console.WriteLine(entity.DisplayDetails());
            }
            Console.WriteLine("Compile Time polymorphism");
            Employee employee = new Employee { Id = 1, EmployeeName = "Amith", Position = "Software developer trainee", Mobile = "9765769850", Email = "amith@gmail.com"};

            Console.WriteLine(employee.GetEmployee());
            Console.WriteLine(employee.GetEmployee(employee.Id));
            Console.WriteLine(employee.GetEmployee(employee.Email));
            return Content("Check console");

        }


        [HttpGet]
        public IActionResult TestStack()
        {
            Console.WriteLine("Stack Operations");
            Stack<AttendanceHistory> attendanceHistory = new();

            attendanceHistory.Push(new AttendanceHistory
            {
                Action = "Attendance Created",
                AttendanceId = 1,
                ActionDate = DateTime.Now
            });

            attendanceHistory.Push(new AttendanceHistory
            {
                Action = "Attendance Edited",
                AttendanceId = 2,
                ActionDate = DateTime.Now
            });

            attendanceHistory.Push(new AttendanceHistory
            {
                Action = "Attendance Deleted",
                AttendanceId = 3,
                ActionDate = DateTime.Now
            });

            Console.WriteLine("Total operations: " + attendanceHistory.Count);



            Console.WriteLine("Latest operation: " + attendanceHistory.Peek().Action);

            AttendanceHistory latestOperation = attendanceHistory.Pop();

            Console.WriteLine("Removed operation: " + latestOperation.Action);

            Console.WriteLine("Remaining operations: " + attendanceHistory.Count);

            foreach (AttendanceHistory history in attendanceHistory)
            {
                Console.WriteLine($"{history.Action} - Attendance ID: {history.AttendanceId} - Action Date: {history.ActionDate}");
            }

            return Content("Check the application console for Stack output.");
        }

        [HttpGet]
        public IActionResult TestQueue()
        {
            Queue<AttendanceHistory> pendingTasks = new();

            pendingTasks.Enqueue(new AttendanceHistory
            {
                Action = "Attendance Creation",
                AttendanceId = 1,
                ActionDate = DateTime.Now
            });

            pendingTasks.Enqueue(new AttendanceHistory
            {
                Action = "Attendance Updation",
                AttendanceId = 2,
                ActionDate = DateTime.Now
            });

            pendingTasks.Enqueue(new AttendanceHistory
            {
                Action = "Attendance Deletion",
                AttendanceId = 3,
                ActionDate = DateTime.Now
            });

            Console.WriteLine("Total pending tasks: " + pendingTasks.Count);
            Console.WriteLine("Next task: " + pendingTasks.Peek().Action);
            AttendanceHistory nextOperation = pendingTasks.Dequeue();
            Console.WriteLine("Processed task: " + nextOperation.Action);
            Console.WriteLine("Remaining Operation: " + pendingTasks.Count);
            return Content("Check the application console for Queue output");
        }
    }
}
