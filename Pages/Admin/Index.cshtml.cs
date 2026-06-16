using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Project.Pages.Admin
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<NguoiDung> Users { get; set; } = new List<NguoiDung>();

        public async Task OnGetAsync()
        {
            Users = await _context.NguoiDungs
                .OrderByDescending(u => u.LaAdmin)
                .ThenBy(u => u.HoTen)
                .ToListAsync();
        }
    }
} 