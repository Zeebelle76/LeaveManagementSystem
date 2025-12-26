using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")] // REQ: Secure access for Admin only
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // --- DASHBOARD & EMPLOYEE MANAGEMENT ---

        public IActionResult Index()
        {
            return RedirectToAction("EmployeeList");
        }

        // Requirement: View all employees in tabular format
        public IActionResult EmployeeList()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }

        // GET: Show the Create form
        public IActionResult CreateEmployee()
        {
            return View();
        }

        // POST: Process the Create form
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(EmployeeModel model, string Password)
        {
            // Requirement: Admin cannot duplicate CNIC or Email
            if (_context.Employees.Any(e => e.CNIC == model.CNIC))
            {
                ModelState.AddModelError("CNIC", "This CNIC already exists.");
            }
            if (_context.Employees.Any(e => e.Email == model.Email))
            {
                ModelState.AddModelError("Email", "This Email already exists.");
            }

            if (ModelState.IsValid)
            {
                // 1. Create the Login User (Identity)
                var user = new IdentityUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, Password);

                if (result.Succeeded)
                {
                    // 2. Assign the 'Employee' Role
                    await _userManager.AddToRoleAsync(user, "Employee");

                    // 3. Save the Employee Profile
                    model.IdentityUserId = user.Id;
                    _context.Employees.Add(model);
                    await _context.SaveChangesAsync();

                    return RedirectToAction("EmployeeList");
                }

                // If Identity creation fails (e.g., weak password), show errors
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }

        // Requirement: Activate / Deactivate employees
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp != null)
            {
                emp.IsActive = !emp.IsActive;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("EmployeeList");
        }

        // --- LEAVE MANAGEMENT ---

        // Requirement: View all leave requests
        public IActionResult LeaveRequests()
        {
            // Include Employee data to show names
            var leaves = _context.LeaveRequests
                                 .Include(l => l.Employee)
                                 .OrderByDescending(l => l.CreatedDate)
                                 .ToList();
            return View(leaves);
        }

        // Requirement: Approve or Reject requests
        public async Task<IActionResult> ApproveReject(int id, string status)
        {
            var leave = await _context.LeaveRequests.FindAsync(id);
            if (leave != null)
            {
                leave.Status = status;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("LeaveRequests");
        }
    }
}