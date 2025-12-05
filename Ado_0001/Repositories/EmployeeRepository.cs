using Ado_0001.Model;
using Microsoft.Data.SqlClient;

namespace Ado_0001.Repositories
{
    public class EmployeeRepository: IEmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public IEnumerable<Employee> GetAll()
        {
            var employees = new List<Employee>();
            const string sql = "SELECT EmpID, EmpName, Salary, DeptID FROM Employees";
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, con);
            con.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                employees.Add(new Employee
                {
                    EmpID = (int)reader["EmpID"],
                    EmpName = reader["EmpName"].ToString(),
                    Salary = (int)reader["Salary"],
                    DeptID = (int)reader["DeptID"]
                });
            }
            return employees;

        }
        public Employee GetById(int id)
        {
            const string sql = "SELECT EmpID, EmpName, Salary, DeptID FROM Employees WHERE EmpID = @EmpID";
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@EmpID", id);
            con.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Employee
                {
                    EmpID = (int)reader["EmpID"],
                    EmpName = reader["EmpName"].ToString(),
                    Salary = (int)reader["Salary"],
                    DeptID = (int)reader["DeptID"]
                };
            }
            return null;
        }
        public void Add(Employee employee)
        {
            const string sql = "INSERT INTO Employees (EmpName, Salary, DeptID,EmpID) VALUES (@EmpName, @Salary, @DeptID,@EmpID)";
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@EmpName", employee.EmpName);
            cmd.Parameters.AddWithValue("@Salary", employee.Salary);
            cmd.Parameters.AddWithValue("@DeptID", employee.DeptID);
            cmd.Parameters.AddWithValue("@EmpID", employee.EmpID);
            con.Open();
            cmd.ExecuteNonQuery();
        }
        public void Update(Employee employee)
        {
            const string sql = "UPDATE Employees SET EmpName = @EmpName, Salary = @Salary, DeptID = @DeptID WHERE EmpID = @EmpID";
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@EmpName", employee.EmpName);
            cmd.Parameters.AddWithValue("@Salary", employee.Salary);
            cmd.Parameters.AddWithValue("@DeptID", employee.DeptID);
            cmd.Parameters.AddWithValue("@EmpID", employee.EmpID);
            con.Open();
            cmd.ExecuteNonQuery();
        }
        public void Delete(int id)
        {
            const string sql = "DELETE FROM Employees WHERE EmpID = @EmpID";
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@EmpID", id);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
