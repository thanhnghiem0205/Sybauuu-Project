using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System.Threading.Tasks;

namespace Project.Pages.Admin.Accounts
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public NguoiDung UserToDelete { get; set; } = new NguoiDung();

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (id == null) return NotFound();
            var user = await _context.NguoiDungs.FindAsync(id);
            if (user == null) return NotFound();
            UserToDelete = user;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string id)
        {
            if (id == null) return NotFound();
            var user = await _context.NguoiDungs.FindAsync(id);
            if (user == null) return NotFound();
            _context.NguoiDungs.Remove(user);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã xóa tài khoản thành công!";
            return RedirectToPage("Index");
        }
    }
} 