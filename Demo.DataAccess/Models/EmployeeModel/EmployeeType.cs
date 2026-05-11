using System.ComponentModel.DataAnnotations;

namespace Demo.DataAccess.Models.EmployeeModel
{
    public enum EmployeeType
    {
        [Display(Name = "Full Time")]
        FullTime = 1,

        [Display(Name = "Part Time")]
        PartTime = 2,
    }
}