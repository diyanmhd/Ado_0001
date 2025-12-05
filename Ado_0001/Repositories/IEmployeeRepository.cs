using Ado_0001.Model;

namespace Ado_0001.Repositories
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee>GetAll();
        Employee GetById(int id);
        void Add(Employee employee);
        void Update(Employee employee);
        void Delete(int id);
    }
}
