    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Linq;
    using System.Security.Policy;
    using System.Web;

    namespace WebApplication1.Models
    {
    public class LightsDetails
    {
        public int LightID { get; set; }
        public string LightName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; } = "bulb1.jpg";
        public string Manufacturer { get; set; }
        public string PowerConsumption { get; set; } // e.g., "12W"
        public string Luminance { get; set; } // e.g., "800 lumens"
        public string LightIntensity { get; set; } // e.g., "High / Medium / Low"
        public string ColorTemperature { get; set; } // e.g., "3000K - Warm White"
        public string Material { get; set; } // e.g., "Aluminum"
        public string Warranty { get; set; } // e.g., "2 Years"
    }

}