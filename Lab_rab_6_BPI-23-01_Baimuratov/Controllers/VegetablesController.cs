using Lab_rab_6_BPI_23_01_Baimuratov.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Diagnostics;

namespace Lab_rab_6_BPI_23_01_Baimuratov.Controllers
{
    public class VegetablesController : Controller
    {
        private List<Vegetable> GetVegetables()
        {
            return new List<Vegetable>
        {
            new Vegetable { Id = 1, Name = "Картофель" },
            new Vegetable { Id = 2, Name = "Морковь" },
            new Vegetable { Id = 3, Name = "Лук" },
            new Vegetable { Id = 4, Name = "Капуста" },
            new Vegetable { Id = 5, Name = "Свекла" },
            new Vegetable { Id = 6, Name = "Баклажан" },
            new Vegetable { Id = 7, Name = "Брокколи" }
        };
        }
        public ActionResult FirstViewMethod()
        {
            try
            {
                List<Vegetable> veggies = GetVegetables();

                if (veggies == null || veggies.Count == 0)
                {
                    throw new Exception("Список овощей пуст или не может быть получен.");
                }

                return View(veggies);
            }
            catch (Exception)
            {
                var errorModel = new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
                };

                return View("Error", errorModel);
            }
        }

        public ActionResult SecondViewMethod()
        {
            try
            {
                var sorted = GetVegetables().OrderBy(v => v.Name).ToList();
                return View(sorted);
            }
            catch (Exception)
            {
                var errorModel = new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
                };
                return View("Error", errorModel);
            }
        }


        public ActionResult ThirdViewMethod()
        {
            var grouped = GetVegetables()
                .OrderBy(v => v.Name)
                .GroupBy(v => v.Name[0])
                .ToDictionary(g => g.Key, g => g.ToList());
            return View(grouped);
        }
    }
}