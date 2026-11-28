using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GroupFinalsActivity_FIESTA_IGNACIO
{
    public partial class MainForm : Form
    {
        private List<Recipe> allRecipes = new List<Recipe>();
        public MainForm()
        {
            InitializeComponent();

            txt_search_box.PlaceholderText = "Search Recipe...";

            LoadSampleRecipe();
            SetupFilters();

            ApplyFilters();

            btn_search_box.Click += (s, e) => ApplyFilters();

            txt_search_box.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    ApplyFilters();
                    e.SuppressKeyPress = true;
                }
            };

            cmb_cuisine_filter.SelectedIndexChanged += (s, e) => ApplyFilters();
            cmb_meal_type_filter.SelectedIndexChanged += (s, e) => ApplyFilters();
            cmb_difficulty_filter.SelectedIndexChanged += (s, e) => ApplyFilters();
            cm_diet_tag_filter.SelectedIndexChanged += (s, e) => ApplyFilters();

            btn_clear_filters.Click += (s, e) => ClearFilters();
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void helpToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void quitToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void AddRecipeCard(Recipe recipe)
        {
            RecipeCardControl card = new RecipeCardControl();

            card.LoadRecipe(recipe);

            card.Cursor = Cursors.Hand;

            card.Click += (sender, e) =>
            {
                using (RecipeDetailsForm details = new RecipeDetailsForm(recipe))
                {
                    details.ShowDialog(this);
                }
            };

            foreach (Control control in card.Controls)
            {
                control.Click += (sender, e) =>
                {
                    using (RecipeDetailsForm details = new RecipeDetailsForm(recipe))
                    {
                        details.ShowDialog(this);
                    }
                };
            }

            flow_recipes_list.Controls.Add(card);
        }

        private void LoadSampleRecipe()
        {
            allRecipes = new List<Recipe>
    {
        new Recipe
        {
            Name = "Homemade Margherita Pizza",
            Cuisine = "Italian",
            Category = "Dinner",
            Difficulty = "Medium",
            Author = "Recipe Admin",
            PrepTime = 30,
            Servings = 4,
            Ingredients = "Pizza dough\nTomato sauce\nMozzarella cheese\nFresh basil\nOlive oil",
            Instructions = "1. Prepare the pizza dough.\n\n" +
                           "2. Spread tomato sauce over the dough.\n\n" +
                           "3. Add mozzarella cheese.\n\n" +
                           "4. Bake until golden.\n\n" +
                           "5. Add fresh basil and serve.",
            DietaryTags = new List<string> { "Vegetarian" }
        },

        new Recipe
        {
            Name = "Classic Beef Burger",
            Cuisine = "American",
            Category = "Lunch",
            Difficulty = "Easy",
            Author = "Recipe Admin",
            PrepTime = 25,
            Servings = 2,
            Ingredients = "Ground beef\nBurger buns\nLettuce\nTomato\nCheese",
            Instructions = "1. Form beef patties.\n\n" +
                           "2. Cook the patties.\n\n" +
                           "3. Toast the buns.\n\n" +
                           "4. Assemble the burger and serve.",
            DietaryTags = new List<string>()
        },

        new Recipe
        {
            Name = "Japanese Vegetable Ramen",
            Cuisine = "Japanese",
            Category = "Dinner",
            Difficulty = "Medium",
            Author = "Recipe Admin",
            PrepTime = 40,
            Servings = 2,
            Ingredients = "Ramen noodles\nVegetable broth\nMushrooms\nCarrots\nSpring onions",
            Instructions = "1. Prepare the vegetable broth.\n\n" +
                           "2. Cook the noodles.\n\n" +
                           "3. Add the vegetables.\n\n" +
                           "4. Combine and serve.",
            DietaryTags = new List<string> { "Vegan", "Dairy Free" }
        },

        new Recipe
        {
            Name = "Grilled Chicken Salad",
            Cuisine = "Mediterranean",
            Category = "Other",
            Difficulty = "Easy",
            Author = "Recipe Admin",
            PrepTime = 20,
            Servings = 1,
            Ingredients = "Chicken breast\nLettuce\nCucumber\nTomatoes\nOlive oil",
            Instructions = "1. Season the chicken.\n\n" +
                           "2. Grill until fully cooked.\n\n" +
                           "3. Prepare the vegetables.\n\n" +
                           "4. Slice the chicken and serve over the salad.",
            DietaryTags = new List<string> { "Low Carb", "Gluten Free" }
        }
    };

            ApplyFilters();
        }

        private void SetupFilters()
        {
            cmb_cuisine_filter.Items.Add("All Cuisines");
            cmb_meal_type_filter.Items.Add("All Meal Types");
            cmb_difficulty_filter.Items.Add("All Difficulties");
            cm_diet_tag_filter.Items.Add("All Dietary Tags");

            foreach (string cuisine in allRecipes.Select(r => r.Cuisine)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct())
                cmb_cuisine_filter.Items.Add(cuisine);

            foreach (string category in allRecipes.Select(r => r.Category)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct())
                cmb_meal_type_filter.Items.Add(category);

            foreach (string difficulty in allRecipes.Select(r => r.Difficulty)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct())
                cmb_difficulty_filter.Items.Add(difficulty);

            foreach (string tag in allRecipes
                .Where(r => r.DietaryTags != null)
                .SelectMany(r => r.DietaryTags)
                .Distinct())
                cm_diet_tag_filter.Items.Add(tag);

            cmb_cuisine_filter.SelectedIndex = 0;
            cmb_meal_type_filter.SelectedIndex = 0;
            cmb_difficulty_filter.SelectedIndex = 0;
            cm_diet_tag_filter.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            string search = txt_search_box.Text.Trim();

            if (search == "Search Recipe")
                search = "";

            string cuisine = cmb_cuisine_filter.Text;
            string category = cmb_meal_type_filter.Text;
            string difficulty = cmb_difficulty_filter.Text;
            string dietary = cm_diet_tag_filter.Text;

            var filteredRecipes = allRecipes.Where(recipe =>

                (string.IsNullOrEmpty(search) ||
                 recipe.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)

                && (cuisine == "All Cuisines" || recipe.Cuisine == cuisine)

                && (category == "All Meal Types" || recipe.Category == category)

                && (difficulty == "All Difficulties" || recipe.Difficulty == difficulty)

                && (dietary == "All Dietary Tags" ||
                    (recipe.DietaryTags != null &&
                     recipe.DietaryTags.Contains(dietary)))

            ).ToList();

            flow_recipes_list.Controls.Clear();

            foreach (Recipe recipe in filteredRecipes)
            {
                AddRecipeCard(recipe);
            }
        }

        private void ClearFilters()
        {
            txt_search_box.Clear();

            cmb_cuisine_filter.SelectedIndex = 0;
            cmb_meal_type_filter.SelectedIndex = 0;
            cmb_difficulty_filter.SelectedIndex = 0;
            cm_diet_tag_filter.SelectedIndex = 0;

        }

        private void pbx_logo_Click(object sender, EventArgs e)
        {

        }
    }
}