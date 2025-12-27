using AutoMapper;
using EmployeeManagement.Models;
using EmployeeManagment.Webb.Services;
using EmployeeManagment.Webb.ViewModels;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagment.Webb.Pages
{
    public class EditEmployeeBase : ComponentBase
    {
        [Inject]
        public IEmployeeService EmployeeService { get; set; }

        [Inject]
        public IDepartmentService DepartmentService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IMapper Mapper { get; set; }

        [Parameter]
        public string Id { get; set; }

        public EditEmployeeModel EditEmployeeModel { get; set; } = new EditEmployeeModel();

        public IEnumerable<Department> Departments { get; set; } = new List<Department>();

        public string PageHeaderText { get; set; }= string.Empty;

        protected async override Task OnInitializedAsync()
        {
            Departments = await DepartmentService.GetDepartments();

            int employeeId = int.Parse(Id);

            if (employeeId != 0)
            {
                PageHeaderText = "Edit Employee";
                Employee employee = await EmployeeService.GetEmployee(employeeId);

                if (employee != null)
                {
                    EditEmployeeModel = Mapper.Map<EditEmployeeModel>(employee);
                }
            }
            else
            {
                PageHeaderText = "Create Employee";
                EditEmployeeModel = new EditEmployeeModel
                {
                    DepartmentId = 1,
                    DateOfBirth = DateTime.Now,
                    PhotoPath = "images/nophoto.jpg"
                };
            }
        }

        protected async Task HandleValidSubmit()
        {
            Employee employee = Mapper.Map<Employee>(EditEmployeeModel);

            Employee result = null;

            if (employee.EmployeeId != 0)
            {
                result = await EmployeeService.UpdateEmployee(employee);
            }
            else
            {
                result = await EmployeeService.CreateEmployee(employee);
            }

            if (result != null)
            {
                NavigationManager.NavigateTo("/employeelist");
            }
        }

        protected void Cancel_Click()
        {
            NavigationManager.NavigateTo("/employeelist");
        }

        protected async Task Delete_Click()
        {
            await EmployeeService.DeleteEmployee(EditEmployeeModel.EmployeeId);
            NavigationManager.NavigateTo("/employeelist");
        }
    }
}