using Demo.BusinessLogic.DataTransferObjects.DepartmentDtos;
using Demo.BusinessLogic.Services.DepartmentServices;
using Demo.Presentation.ViewModels.DepartmentViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    [Authorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class DepartmentController(IDepartmentService _departmentService, ILogger<DepartmentController> _logger, IWebHostEnvironment _environment) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var Departments = await _departmentService.GetAllAsync();
            return View(Departments);
        }

        #region Create

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(DepartmentViewModel departmentView)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var departmentDto = new CreatedDepartmentDto()
                    {
                        Name = departmentView.Name,
                        Code = departmentView.Code,
                        Description = departmentView.Description,
                        DateOfCreation = departmentView.DateOfCreation
                    };
                    int Result = await _departmentService.AddDepartmentAsync(departmentDto);
                    string Message = Result > 0 ? $"Department {departmentDto.Name} Created Successfully" : $"Failed to Create Department {departmentDto.Name}";
                    TempData["Message"] = Message;
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    if (_environment.IsDevelopment())
                        ModelState.AddModelError("", ex.Message);
                    else
                        _logger.LogError(ex.Message);
                }
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion Create

        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue) return BadRequest(); // 400
            var department = await _departmentService.GetDepartmentByIdAsync(id.Value);
            if (department is null) return NotFound(); // 404
            return View(department);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var department = await _departmentService.GetDepartmentByIdAsync(id.Value);
            if (department is null) return NotFound();
            return View(new DepartmentViewModel
            {
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                DateOfCreation = department.DateOfCreation
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, DepartmentViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var UpdatedDepartment = new UpdatedDepartmentDto()
                    {
                        Id = id,
                        Code = viewModel.Code,
                        Name = viewModel.Name,
                        Description = viewModel.Description,
                        DateOfCreation = viewModel.DateOfCreation
                    };
                    int Result = await _departmentService.UpdateDepartmentAsync(UpdatedDepartment);
                    if (Result > 0)
                        return RedirectToAction(nameof(Index));
                    else
                    {
                        ModelState.AddModelError("", "Failed to update department.");
                    }
                }
                catch (Exception ex)
                {
                    if (_environment.IsDevelopment())
                        ModelState.AddModelError("", ex.Message);
                    else
                    {
                        _logger.LogError(ex.Message);
                        return View(viewModel);
                    }
                }
            }
            return View(viewModel);
        }

        /*[HttpGet]
        public IActionResult Delete(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var department = _departmentService.GetDepartmentById(id.Value);
            if (department is null) return NotFound();
            return View(department);
        }*/

        [HttpPost]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            try
            {
                bool Result = await _departmentService.DeleteDepartmentAsync(id);
                if (Result)
                    return RedirectToAction(nameof(Index));
                else
                {
                    ModelState.AddModelError("", "Failed to delete department.");
                    return RedirectToAction(nameof(Delete), new { id });
                }
            }
            catch (Exception ex)
            {
                if (_environment.IsDevelopment())
                {
                    ModelState.AddModelError("", ex.Message);
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    _logger.LogError(ex.Message);
                    return View("ErrorView", ex);
                }
            }
        }
    }
}