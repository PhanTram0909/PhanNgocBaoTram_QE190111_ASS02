using FUNewsManagement.DAL.Models;
using FUNewsManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PhanNgocBaoTramRazorPages.Pages.Staff
{
    public class CategoriesModel : PageModel
    {
        private readonly ICategoryRepository _categoryRepo;

        public List<Category> Categories { get; set; } = new();
        public List<Category> AllCategories { get; set; } = new();
        public string? Keyword { get; set; }

        public CategoriesModel(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        private IActionResult CheckStaff()
        {
            if (HttpContext.Session.GetString("AccountRole") != "Staff")
                return RedirectToPage("/Login");
            return null!;
        }

        public IActionResult OnGet(string? keyword)
        {
            var check = CheckStaff();
            if (check != null) return check;

            Keyword = keyword;
            Categories = _categoryRepo.Search(keyword).ToList();
            AllCategories = _categoryRepo.GetAll().ToList();
            return Page();
        }

        public IActionResult OnPostCreate(string CategoryName, string? CategoryDescription,
            short? ParentCategoryID, bool IsActive)
        {
            var check = CheckStaff();
            if (check != null) return check;

            try
            {
                var category = new Category
                {
                    CategoryName = CategoryName,
                    CategoryDescription = CategoryDescription,
                    ParentCategoryID = ParentCategoryID,
                    IsActive = IsActive
                };
                _categoryRepo.Add(category);
                TempData["SuccessMessage"] = $"Category '{CategoryName}' created successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error creating category: " + ex.Message;
            }
            return RedirectToPage();
        }

        public IActionResult OnPostUpdate(short CategoryID, string CategoryName,
            string? CategoryDescription, short? ParentCategoryID, bool IsActive)
        {
            var check = CheckStaff();
            if (check != null) return check;

            try
            {
                var category = new Category
                {
                    CategoryID = CategoryID,
                    CategoryName = CategoryName,
                    CategoryDescription = CategoryDescription,
                    ParentCategoryID = ParentCategoryID,
                    IsActive = IsActive
                };
                _categoryRepo.Update(category);
                TempData["SuccessMessage"] = $"Category '{CategoryName}' updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating category: " + ex.Message;
            }
            return RedirectToPage();
        }

        public IActionResult OnPostDelete(short CategoryID)
        {
            var check = CheckStaff();
            if (check != null) return check;

            bool deleted = _categoryRepo.Delete(CategoryID);
            if (deleted)
                TempData["SuccessMessage"] = "Category deleted successfully!";
            else
                TempData["ErrorMessage"] = "Cannot delete: This category is already used in news articles.";

            return RedirectToPage();
        }
    }
}
