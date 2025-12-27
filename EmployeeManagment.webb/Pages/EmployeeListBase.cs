using EmployeeManagement.Models;
using EmployeeManagment.Webb.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagment.Webb.Pages
{
    public class EmployeeListBase : ComponentBase
    {
        [Inject]
        public IEmployeeService EmployeeService { get; set; }

        public IEnumerable<Employee> Employees { get; set; }

        protected override async Task OnInitializedAsync()
        {
            Employees = (await EmployeeService.GetEmployees()).ToList();
        }
    }
}