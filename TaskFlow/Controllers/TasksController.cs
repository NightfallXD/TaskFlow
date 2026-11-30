using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Models;
using System.Security.Claims;

namespace TaskFlow.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<TasksController> _logger;

        public TasksController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<TasksController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }


        // GET: /Tasks
        public async Task<IActionResult> Index(
            string? searchString,
            string? status,
            string? sortOrder)
        {
            var userId = _userManager.GetUserId(User);

            var tasks = _context.Tasks
                .Where(t => t.UserId == userId)
                .Include(t => t.Category)
                .AsQueryable();

            // Search tasks
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                tasks = tasks.Where(t =>
                    t.Title.Contains(searchString));
            }

            // Filter by status
            if (!string.IsNullOrWhiteSpace(status))
            {
                tasks = tasks.Where(t => t.Status == status);
            }

            // Sort tasks
            tasks = sortOrder switch
            {
                "title" => tasks.OrderBy(t => t.Title),
                "due" => tasks.OrderBy(t => t.DueDate),
                "priority" => tasks.OrderByDescending(t => t.Priority),
                _ => tasks.OrderByDescending(t => t.CreatedDate)
            };

            ViewBag.SearchString = searchString;
            ViewBag.Status = status;
            ViewBag.SortOrder = sortOrder;

            return View(await tasks.ToListAsync());
        }
        // GET: /Tasks/Create
        public IActionResult Create()
        {
            LoadCategories();
            LoadStatuses();

            return View();
        }

        // POST: /Tasks/Create
        [Authorize(Roles = "Admin,User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Title,Description,DueDate,Priority,Status,CategoryId")]
    TodoTask todoTask)
        {
            // Assign the logged-in user
            todoTask.UserId = _userManager.GetUserId(User)!;

            // Generate a unique task code
            todoTask.TaskCode = "TASK-" +
                Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

            // Set creation date
            todoTask.CreatedDate = DateTime.Now;

            // Check validation
            if (!ModelState.IsValid)
            {
                LoadCategories(todoTask.CategoryId);
                LoadStatuses(todoTask.Status);

                return View(todoTask);
            }

            try
            {
                _context.Tasks.Add(todoTask);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Task created successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while creating a task.");

                ModelState.AddModelError(
                    "",
                    "The task could not be saved. Please check the information and try again.");

                LoadCategories(todoTask.CategoryId);
                LoadStatuses(todoTask.Status);

                return View(todoTask);
            }
        }
        // GET: /Tasks/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);

            var todoTask = await _context.Tasks
                .Include(t => t.Category)
                .Include(t => t.Comments)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(t =>
                    t.TaskId == id && t.UserId == userId);

            if (todoTask == null)
            {
                return NotFound();
            }

            return View(todoTask);
        }
        // GET: /Tasks/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User);

            var todoTask = await _context.Tasks
                .FirstOrDefaultAsync(t =>
                    t.TaskId == id && t.UserId == userId);

            if (todoTask == null)
            {
                return NotFound();
            }

            LoadCategories(todoTask.CategoryId);
            LoadStatuses(todoTask.Status);

            return View(todoTask);
        }

        // POST: /Tasks/Edit/5
        [Authorize(Roles = "Admin,User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Title,Description,DueDate,Priority,Status,CategoryId")]
    TodoTask updatedTask)
        {
            var userId = _userManager.GetUserId(User);

            var existingTask = await _context.Tasks
                .FirstOrDefaultAsync(t =>
                    t.TaskId == id && t.UserId == userId);

            if (existingTask == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                LoadCategories(updatedTask.CategoryId);
                LoadStatuses(updatedTask.Status);

                return View(updatedTask);
            }

            try
            {
                existingTask.Title = updatedTask.Title;
                existingTask.Description = updatedTask.Description;
                existingTask.DueDate = updatedTask.DueDate;
                existingTask.Priority = updatedTask.Priority;
                existingTask.Status = updatedTask.Status;
                existingTask.CategoryId = updatedTask.CategoryId;

                if (existingTask.Status == "Completed" &&
                    existingTask.CompletedDate == null)
                {
                    existingTask.CompletedDate = DateTime.Now;
                }
                else if (existingTask.Status != "Completed")
                {
                    existingTask.CompletedDate = null;
                }

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Task updated successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while editing a task.");

                ModelState.AddModelError(
                    "",
                    "The task could not be updated. Please try again.");

                LoadCategories(updatedTask.CategoryId);
                LoadStatuses(updatedTask.Status);

                return View(updatedTask);
            }
        }

        // GET: /Tasks/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);

            var todoTask = await _context.Tasks
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t =>
                    t.TaskId == id && t.UserId == userId);

            if (todoTask == null)
            {
                return NotFound();
            }

            return View(todoTask);
        }

        // POST: /Tasks/Delete/5
        [Authorize(Roles = "Admin,User")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);

            var todoTask = await _context.Tasks
                .FirstOrDefaultAsync(t =>
                    t.TaskId == id && t.UserId == userId);

            if (todoTask == null)
            {
                return NotFound();
            }

            try
            {
                _context.Tasks.Remove(todoTask);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Task deleted successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while deleting a task.");

                TempData["ErrorMessage"] =
                    "The task could not be deleted. Please try again.";

                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Tasks/AddComment/5
        [Authorize(Roles = "Admin,User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(
            int id,
            [Bind("Content")] TaskComment comment)
        {
            var userId = _userManager.GetUserId(User);

            // Check that the task exists and belongs to the logged-in user
            var todoTask = await _context.Tasks
                .FirstOrDefaultAsync(t =>
                    t.TaskId == id && t.UserId == userId);

            if (todoTask == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] =
                    "Your comment is invalid. Please enter a comment.";

                return RedirectToAction("Details", new { id });
            }

            try
            {
                comment.TaskId = id;
                comment.UserId = userId!;
                comment.CreatedDate = DateTime.Now;

                _context.TaskComments.Add(comment);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Comment added successfully!";

                return RedirectToAction("Details", new { id });
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex,
                    "Database error while adding a task comment.");

                TempData["ErrorMessage"] =
                    "The comment could not be saved. Please try again.";

                return RedirectToAction("Details", new { id });
            }
        }
        // Load category dropdown
        private void LoadCategories(int? selectedCategory = null)
        {
            ViewBag.CategoryId = new SelectList(
                _context.Categories.OrderBy(c => c.Name),
                "CategoryId",
                "Name",
                selectedCategory);
        }

        // Load status dropdown
        private void LoadStatuses(string? selectedStatus = null)
        {
            ViewBag.Status = new SelectList(
                new[] { "Pending", "In Progress", "Completed" },
                selectedStatus);
        }
    }

}