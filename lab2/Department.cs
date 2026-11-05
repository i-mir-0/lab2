using System.Text;

namespace Lab2
{
    // Отдел: название, начальник, список сотрудников.
    public class Department
    {
        private string title;
        private Employee head;
        private Employee[] employees;
        private int employeesCount;

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public Employee Head
        {
            get { return head; }
            set { head = value; }
        }

        public int EmployeesCount
        {
            get { return employeesCount; }
        }

        public Department() : this(string.Empty)
        {
        }

        public Department(string title)
        {
            this.title = title;
            this.head = null;
            this.employees = new Employee[4];
            this.employeesCount = 0;
        }

        // Добавить сотрудника в отдел (вызывается из Employee).
        public void AddEmployee(Employee employee)
        {
            if (employee == null)
            {
                return;
            }
            if (employeesCount == employees.Length)
            {
                Employee[] bigger = new Employee[employees.Length * 2];
                for (int i = 0; i < employees.Length; i++)
                {
                    bigger[i] = employees[i];
                }
                employees = bigger;
            }
            employees[employeesCount] = employee;
            employeesCount++;
        }

        // Вернуть копию массива сотрудников отдела.
        public Employee[] GetEmployees()
        {
            Employee[] result = new Employee[employeesCount];
            for (int i = 0; i < employeesCount; i++)
            {
                result[i] = employees[i];
            }
            return result;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Отдел ");
            sb.Append(title);
            sb.Append(", начальник: ");
            sb.Append(head != null ? head.Name : "(нет)");
            sb.Append(", сотрудники: ");
            if (employeesCount == 0)
            {
                sb.Append("(нет)");
            }
            else
            {
                for (int i = 0; i < employeesCount; i++)
                {
                    if (i > 0)
                    {
                        sb.Append(", ");
                    }
                    sb.Append(employees[i].Name);
                }
            }
            return sb.ToString();
        }
    }
}