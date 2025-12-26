using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Controllers
{
    [Authorize(Roles = "Employee")] // REQ: Secure access for Employees only
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EmployeeController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Helper method to find the currently logged-in employee's profile
        private async Task<EmployeeModel?> GetCurrentEmployee()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return null;
            return await _context.Employees.FirstOrDefaultAsync(e => e.IdentityUserId == user.Id);
        }

        // --- PROFILE MANAGEMENT ---

        // Requirement: View Profile
        public async Task<IActionResult> MyProfile()
        {
            var emp = await GetCurrentEmployee();
            if (emp == null) return NotFound("Employee profile not found.");

            // Security check: Deactivated employees shouldn't access
            if (!emp.IsActive) return RedirectToAction("AccessDenied", "Account");

            return View(emp);
        }

        // Requirement: Update Profile (Restricted Fields)
        [HttpPost]
        public async Task<IActionResult> MyProfile(EmployeeModel model)
        {
            var emp = await GetCurrentEmployee();
            if (emp != null)
            {
                // Requirement: Only update Department & Designation
                // Name, CNIC, and Email are ignored here
                emp.Department = model.Department;
                emp.Designation = model.Designation;

                await _context.SaveChangesAsync();
                ViewBag.Message = "Profile Updated Successfully";
                return View(emp);
            }
            return View(model);
        }

        // --- LEAVE MANAGEMENT ---

        // Requirement: Apply for Leave (GET)
        public IActionResult ApplyLeave()
        {
            return View();
        }

        // Requirement: Apply for Leave (POST)
        [HttpPost]
        public async Task<IActionResult> ApplyLeave(LeaveModel model)
        {
            var emp = await GetCurrentEmployee();
            if (emp == null) return RedirectToAction("Login", "Account");

            // Validation: End date cannot be before start date
            if (model.EndDate < model.StartDate)
            {
                ModelState.AddModelError("EndDate", "End Date cannot be before Start Date");
            }

            if (ModelState.IsValid)
            {
                model.EmployeeId = emp.EmployeeId;
                model.Status = "Pending"; // Requirement: Default to Pending
                model.CreatedDate = DateTime.Now;

                _context.LeaveRequests.Add(model);
                await _context.SaveChangesAsync();

                // Redirect to the list of their leaves
                return RedirectToAction("MyLeaves");
            }
            return View(model);
        }

        // Requirement: View Own Leaves (My Leaves)
        public async Task<IActionResult> MyLeaves()
        {
            var emp = await GetCurrentEmployee();

            // Filter: Only show leaves for this specific employee
            var myLeaves = _context.LeaveRequests
                                   .Where(l => l.EmployeeId == emp.EmployeeId)
                                   .OrderByDescending(l => l.CreatedDate)
                                   .ToList();
            return View(myLeaves);
        }
    }
}