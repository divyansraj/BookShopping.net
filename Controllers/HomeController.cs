using System.Diagnostics;
using BookShopping.Models;
using BookShopping.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BookShopping.Controllers
{
    public class HomeController : Controller
    {
        public readonly ILogger<HomeController> _logger;
        public readonly IHomeRespository _homeRespository;
        public HomeController(ILogger<HomeController> logger, IHomeRespository homeRespository)
        {
            _homeRespository = homeRespository;
            _logger = logger;

        }
        public async Task <IActionResult> Index(string sterm="",int genreId=0)
        {
            IEnumerable<Book> books =await _homeRespository.GetBooks(sterm, genreId);
            IEnumerable<Genre> genres = await _homeRespository.GetGenres();
            BookDisplayModel bookModel = new BookDisplayModel
            {
                Books = books,
                Genres = genres,
                Sterm = sterm,
                GenreId = genreId
            };
            return View(bookModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
