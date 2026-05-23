using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Drawing;
using System.Security.Cryptography;
using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.Models.dto;

namespace WebApplication2.Controllers
{
    public class DashboardController(AppDbContext context) : Controller
    {
        public IActionResult Index()
        {
            var list = context.products
            .Select(x => new Productdto
            {
                id = x.id,
                color = x.color,
                Description = x.Description,
                price = x.price,
                Pname = x.Pname
            })
        .ToList();
            return View(list);
        }
        public async Task<IActionResult> UpdateProductForm(int id)
        {
            var data = await context.products
                .Where(x => x.id == id)
                .Select(x => new Productdto
                {
                    id = x.id,
                    color = x.color,
                    Description = x.Description,
                    price = x.price,
                    Pname = x.Pname
                })
                .FirstOrDefaultAsync();

            return View(data);
        }
        public IActionResult product()
        {
            return View();
        }

        public async Task<IActionResult> Create(Productdto dto)

        {
            if (dto == null)
            {
                ViewBag.ErrorMessage = "Please Fill All The Details";
                return View("product");
            }
            context.products.Add(new Models.product
            {
                id = dto.id,
                Pname=dto.Pname,
                Description=dto.Description,
                price=dto.price,
                color = dto.color,


            });
            await context.SaveChangesAsync();
            return RedirectToAction("index");



            
        }
        public async Task<IActionResult> DeleteButton(int productid)
        {
            var Product = await context.products.FirstOrDefaultAsync(x => x.id == productid);
            context.products.Remove(Product);
            await context.SaveChangesAsync();
            return RedirectToAction("index");
        }
        public async Task<IActionResult> Update(Productdto dto)
        {
            if (dto == null)
            {
                ViewBag.ErrorMessage = "Please Fill All The Details";
                return View("UpdateProductForm");
            }
            var data = await context.products.FirstOrDefaultAsync(x => x.id == dto.id);
            data.Pname = dto.Pname;
            data.Description = dto.Description;
            data.price = dto.price;
            data.color = dto.color;

            context.products.Update(data);
            await context.SaveChangesAsync();

            return RedirectToAction("index");
        }
        
    }
}


