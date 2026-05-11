using Demo.BusinessLogic.DataTransferObjects.EmployeeDtos;
using Demo.BusinessLogic.Services.EmployeeServices;
using Demo.DataAccess.Models.EmployeeModel;
using Demo.DataAccess.Models.Shared.Enums;
using Demo.Presentation.Services.FileServices;
using Demo.Presentation.ViewModels.EmployeeViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    [Authorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class EmployeesController(IEmployeeService _employee, IFileService _fileService, IWebHostEnvironment _environment, ILogger<EmployeesController> _logger) : Controller
    {
        public async Task<IActionResult> Index(string? EmployeeSearchName)
        {
            var employees = await _employee.GetAllEmployeeAsync(EmployeeSearchName);
            return View(employees);
        }

        public async Task<IActionResult> Search(string? EmployeeSearchName)
        {
            var employees = await _employee.GetAllEmployeeAsync(EmployeeSearchName);
            return PartialView("_EmployeeRowsPartial", employees);
        }

        #region Create

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeeViewModel employeeViewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string? uploadedImagePath = null;

                    var createdEmployee = new CreatedEmployeeDto
                    {
                        Name = employeeViewModel.Name,
                        Age = employeeViewModel.Age,
                        Address = employeeViewModel.Address,
                        Salary = employeeViewModel.Salary,
                        IsActive = employeeViewModel.IsActive,
                        Email = employeeViewModel.Email,
                        PhoneNumber = employeeViewModel.PhoneNumber,
                        HiringDate = employeeViewModel.HiringDate,
                        EmployeeType = employeeViewModel.EmployeeType,
                        Gender = employeeViewModel.Gender,
                        DepartmentId = employeeViewModel.DepartmentId
                    };

                    if (employeeViewModel.Image is not null)
                    {
                        uploadedImagePath = await _fileService.SaveImageAsync(employeeViewModel.Image);
                        createdEmployee.ImagePath = uploadedImagePath;
                    }

                    int Result = await _employee.CreateEmployeeAsync(createdEmployee);
                    if (Result > 0) return RedirectToAction("Index");
                    else
                    {
                        _fileService.DeleteFile(uploadedImagePath);
                        ModelState.AddModelError("", "Failed to create employee.");
                    }
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError(nameof(employeeViewModel.Image), ex.Message);
                }
                catch (Exception ex)
                {
                    if (_environment.IsDevelopment())
                        ModelState.AddModelError("", ex.Message);
                    else
                        _logger.LogError(ex, "An error occurred while creating an employee.");
                }
            }
            return View(employeeViewModel);
        }

        #endregion Create

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var employee = await _employee.GetEmployeeByIdAsync(id.Value);
            if (employee is null) return NotFound();
            var employeeViewModel = new EmployeeViewModel()
            {
                Name = employee.Name,
                Age = employee.Age,
                Address = employee.Address,
                Salary = employee.Salary,
                IsActive = employee.IsActive,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                HiringDate = employee.HiringDate,
                Gender = Enum.Parse<Gender>(employee.Gender),
                EmployeeType = Enum.Parse<EmployeeType>(employee.EmployeeType),
                DepartmentId = employee.DepartmentId,
                ImagePath = employee.ImagePath
            };
            return View(employeeViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int? id, EmployeeViewModel employeeViewModel)
        {
            if (!id.HasValue) return BadRequest();
            if (!ModelState.IsValid) return View(employeeViewModel);
            try
            {
                var employeeDetails = await _employee.GetEmployeeByIdAsync(id.Value);
                if (employeeDetails is null) return NotFound();

                var oldImagePath = employeeDetails.ImagePath;
                var imagePath = oldImagePath;
                var isNewImageUploaded = false;

                if (employeeViewModel.Image is not null)
                {
                    imagePath = await _fileService.SaveImageAsync(employeeViewModel.Image);
                    isNewImageUploaded = true;
                }

                var employeeDto = new UpdatedEmployeeDto
                {
                    Id = id.Value,
                    Name = employeeViewModel.Name,
                    Age = employeeViewModel.Age,
                    Address = employeeViewModel.Address,
                    Salary = employeeViewModel.Salary,
                    IsActive = employeeViewModel.IsActive,
                    Email = employeeViewModel.Email,
                    PhoneNumber = employeeViewModel.PhoneNumber,
                    HiringDate = employeeViewModel.HiringDate,
                    EmployeeType = employeeViewModel.EmployeeType,
                    Gender = employeeViewModel.Gender,
                    DepartmentId = employeeViewModel.DepartmentId,
                    ImagePath = imagePath
                };

                var Result = await _employee.UpdatedEmployeeAsync(employeeDto);
                if (Result > 0)
                {
                    if (isNewImageUploaded)
                    {
                        _fileService.DeleteFile(oldImagePath);
                    }

                    return RedirectToAction("Index");
                }
                else
                {
                    if (isNewImageUploaded)
                    {
                        _fileService.DeleteFile(imagePath);
                    }

                    ModelState.AddModelError("", "Failed to update employee.");
                    return View(employeeViewModel);
                }
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(nameof(employeeViewModel.Image), ex.Message);
                return View(employeeViewModel);
            }
            catch (Exception ex)
            {
                if (_environment.IsDevelopment())
                {
                    ModelState.AddModelError("", ex.Message);
                    return View(employeeViewModel);
                }
                else
                {
                    _logger.LogError(ex.Message);
                    return View("ErrorView", ex);
                }
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var employee = await _employee.GetEmployeeByIdAsync(id.Value);
            return employee is null ? NotFound() : View(employee);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return BadRequest();
            try
            {
                var employeeDetails = await _employee.GetEmployeeByIdAsync(id);
                var Deleted = await _employee.DeleteEmployeeAsync(id);
                if (Deleted)
                {
                    _fileService.DeleteFile(employeeDetails?.ImagePath);
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Failed to delete employee.");
                    return RedirectToAction(nameof(Index), new { id = id });
                }
            }
            catch (Exception ex)
            {
                if (_environment.IsDevelopment())
                    return RedirectToAction(nameof(Index));
                else
                {
                    _logger.LogError(ex.Message);
                    return View("Error", ex);
                }
            }
        }
    }
}