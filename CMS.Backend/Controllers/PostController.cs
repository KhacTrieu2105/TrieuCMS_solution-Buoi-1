using Microsoft.AspNetCore.Mvc;
using CMS.Data; // Thêm dòng này để gọi ApplicationDbContext
using Microsoft.EntityFrameworkCore; // Thêm dòng này để dùng Include hoặc ToListAsync nếu cần

namespace CMS.Backend.Controllers
{
    public class PostController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Inject ApplicationDbContext vào Controller thông qua Constructor
        public PostController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Post
        public IActionResult Index()
        {
            // Lấy toàn bộ danh sách bài viết THẬT từ SQL Server
            var posts = _context.Posts.ToList();

            return View(posts);
        }

        // GET: /Post/Details/1
        public IActionResult Details(int id)
        {
            // Tìm bài viết theo Id trong Database
            var post = _context.Posts.FirstOrDefault(p => p.Id == id);

            // Nếu không tìm thấy bài viết, trả về trang lỗi 404
            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }
    }
}