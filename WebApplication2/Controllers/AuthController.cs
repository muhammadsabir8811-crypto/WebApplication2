using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using WebApplication2.Data;
using WebApplication2.Models.dto;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication2.Controllers
{
    public class AuthController(AppDbContext context) : Controller
    {
        public IActionResult Login()

        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            return View();
        }

        public IActionResult Register()

        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateUser(Userdto dto)

        {
            if(dto==null || String.IsNullOrEmpty(dto.name) || String.IsNullOrEmpty(dto.email) || String.IsNullOrEmpty(dto.pass))
            {
                ViewBag.ErrorMessage = "Please Fill all the Details";
                return View("Register");
            }
                var ExistingUser = await context.Users.FirstOrDefaultAsync(u => u.email == dto.email);
            if (ExistingUser == null)
            {
                var user = new Models.user
                {
                    email = dto.email,
                    pass = dto.pass,
                    name = dto.name
                };

                context.Users.Add(user);
                await context.SaveChangesAsync();


            }
            else
            {
                ViewBag.ErrorMessage = "User with this mail already exsit";
                return View("Register");
            }
            TempData["SuccessMessage"] = "User created Successfully";
            return RedirectToAction("Login");
        }
        [HttpPost]
        public async Task<IActionResult> loginUser(Userdto dto)
        {
            if (dto == null ||
                string.IsNullOrEmpty(dto.email) ||
                string.IsNullOrEmpty(dto.pass))
            {
                ViewBag.ErrorMessage = "Kindly Fill All Details";
                return View("Login");
            }
            var IsUserExist = await context.Users.FirstOrDefaultAsync(x=>x.email==dto.email);
            if (IsUserExist == null)
            {
                ViewBag.ErrorMessage = "User with this mail doesnot exsit";
                return View("Login");
            }
            else
            {
                if (IsUserExist.pass == dto.pass)
                {
                    return RedirectToAction("Index","Dashboard");
                }
                else
                {
                    ViewBag.ErrorMessage = "Incorrect Password";
                    return View("Login");
                }
            }

        }
    }
}

    