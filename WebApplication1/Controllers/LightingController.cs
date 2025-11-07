using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;


namespace WebApplication1.Controllers
{
    public class LightingController : Controller
    {

        // GET: Lighting
        public ActionResult GetLights()
        {
            // Example: fetch data from database or mock data
            List<LightsDetails> lights = new List<LightsDetails>
        {
        new LightsDetails { LightID = 1, LightName = "LED Bulb", Description = "Eco-friendly bulb", Price = 200 , ImagePath = "light1.jpg" },
        new LightsDetails { LightID = 2, LightName = "Ceiling Light", Description = "Modern design", Price = 1500, ImagePath = "images.jpg"  },
        new LightsDetails { LightID = 2, LightName = "Ceiling Light", Description = "Modern design", Price = 1500, ImagePath = "hall.jpg"  },
        new LightsDetails { LightID = 1, LightName = "LED Bulb", Description = "Eco-friendly bulb", Price = 200, ImagePath = "light1.jpg" },
        new LightsDetails { LightID = 2, LightName = "Ceiling Light", Description = "Modern design", Price = 1500, ImagePath = "images.jpg" },
        new LightsDetails { LightID = 3, LightName = "Hall Lamp", Description = "Perfect for living room", Price = 1200, ImagePath = "hall.jpg" },
        new LightsDetails { LightID = 4, LightName = "Wall Light", Description = "Elegant and modern", Price = 900, ImagePath = "walllight.jpg" },
        new LightsDetails { LightID = 5, LightName = "Chandelier", Description = "Luxury crystal chandelier", Price = 4500, ImagePath = "chandelier.jpg" },
        new LightsDetails { LightID = 6, LightName = "Outdoor Light", Description = "Weather-resistant LED light", Price = 800, ImagePath = "outdoor.jpg" },
        new LightsDetails { LightID = 7, LightName = "Desk Lamp", Description = "Adjustable LED lamp for study", Price = 500, ImagePath = "desklamp.jpg" },
        new LightsDetails { LightID = 8, LightName = "Spot Light", Description = "Bright focused lighting", Price = 1100, ImagePath = "spotlight.jpg" },
        new LightsDetails { LightID = 9, LightName = "Garden Light", Description = "Solar powered garden lamp", Price = 750, ImagePath = "gardenlight.jpg" },
        new LightsDetails { LightID = 10, LightName = "Tube Light", Description = "Energy-efficient tube light", Price = 400, ImagePath = "tubelight.jpg" }

         };

            return View(lights);  // ✅ Pass data to view
        }
        public ActionResult Details(int id)
        {
            // Normally you'd fetch from DB. Example static data for demo:
            var light = new LightsDetails
            {
                LightID = id,
                LightName = "Ceiling Light",
                Description = "Modern design ceiling light suitable for homes and offices.",
                Price = 1500,
                ImagePath = "ceiling1.jpg",
                Manufacturer = "Mamatha Industries",
                PowerConsumption = "15W",
                Luminance = "1200 lumens",
                LightIntensity = "High",
                ColorTemperature = "3000K - Warm White",
                Material = "Aluminum Body",
                Warranty = "2 Years"
            };

            return View(light);
        }


    }
}