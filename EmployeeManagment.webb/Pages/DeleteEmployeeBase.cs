using EmployeeManagement.Models;
using EmployeeManagment.Webb.Services;
using Microsoft.AspNetCore.Components;

namespace EmployeeManagment.Webb.Pages
{
    public class DeleteEmployeeBase : ComponentBase
    {
        [Inject]
        public IEmployeeService EmployeeService { get; set; } = null!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;

        [Parameter]
        public string Id { get; set; } = string.Empty;

        public Employee Employee { get; set; } = new Employee();

        protected async override Task OnInitializedAsync()
        {
            Id = Id ?? "1";
            Employee = await EmployeeService.GetEmployee(int.Parse(Id));
        }

        protected async Task Delete_Click()
        {
            await EmployeeService.DeleteEmployee(int.Parse(Id));
            NavigationManager.NavigateTo("/employeelist");
        }

        protected void Cancel_Click()
        {
            NavigationManager.NavigateTo("/employeelist");
        }
    }
}