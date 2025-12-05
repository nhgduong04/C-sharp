using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BookExam_NguyenHoangDuong_22103100098_DHTI16A2HN.Models;

namespace BookExam_NguyenHoangDuong_22103100098_DHTI16A2HN.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult TacGiaView()
    {
        return View(Data.Authors);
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
