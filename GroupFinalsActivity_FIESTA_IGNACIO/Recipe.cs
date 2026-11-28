
using System.Collections.Generic;

namespace GroupFinalsActivity_FIESTA_IGNACIO
{
    public class Recipe
    {
        public string Name { get; set; } = "";
        public string Cuisine { get; set; } = "";
        public string Category { get; set; } = "";
        public string Difficulty { get; set; } = "";

        public string Author { get; set; } = "";

        public int PrepTime { get; set; }
        public int Servings { get; set; }

        public string Ingredients { get; set; } = "";
        public string Instructions { get; set; } = "";

        public string ImagePath { get; set; } = "";

        public List<string> DietaryTags { get; set; } = new();
    }
}
