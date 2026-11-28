using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GroupFinalsActivity_FIESTA_IGNACIO
{
    public partial class RecipeCardControl : UserControl
    {
        public RecipeCardControl()
        {
            InitializeComponent();
        }

        public void LoadRecipe(Recipe recipe)
        {
            if (recipe == null) return;

            lbl_recipe_name.Text = recipe.Name;
            lbl_author_name.Text = "Made By: " + recipe.Author;
            lbl_category.Text = "Category: " + recipe.Category;
            lbl_difficulty.Text = "Difficulty: " + recipe.Difficulty;
            lbl_prep_time.Text = "Prep Time: " + recipe.PrepTime + " mins";
            lbl_serving.Text = "Servings: " + recipe.Servings;
            lbl_cuisine.Text = recipe.Cuisine;
            DisplayDietaryTags(recipe);

            if (!string.IsNullOrEmpty(recipe.ImagePath) &&
                System.IO.File.Exists(recipe.ImagePath))
            {
                using (Image image = Image.FromFile(recipe.ImagePath))
                {
                    pbx_recipe_img.Image = new Bitmap(image);
                }
            }
            else
            {
                pbx_recipe_img.Image = null;
            }
        }
        private void DisplayDietaryTags(Recipe recipe)
        {
            flow_diet_tag.Controls.Clear();
            lbl_cuisine.AutoSize = true;
            lbl_cuisine.BackColor = Color.NavajoWhite;
            lbl_cuisine.ForeColor = Color.Black;
            lbl_cuisine.Padding = new Padding(8, 4, 8, 4);
            lbl_cuisine.Margin = new Padding(3);

            flow_diet_tag.Controls.Add(lbl_cuisine);

            if (recipe.DietaryTags == null || recipe.DietaryTags.Count == 0)
            {
                Label noneLabel = new Label();
                noneLabel.Text = "None";
                noneLabel.AutoSize = true;
                noneLabel.BackColor = Color.LightGray;
                noneLabel.ForeColor = Color.Black;
                noneLabel.Padding = new Padding(8, 4, 8, 4);
                noneLabel.Margin = new Padding(3);

                flow_diet_tag.Controls.Add(noneLabel);
                return;
            }

            foreach (string tag in recipe.DietaryTags)
            {
                Label tagLabel = new Label();
                tagLabel.Text = tag.Replace(" ", "-");
                tagLabel.AutoSize = true;
                tagLabel.ForeColor = Color.Black;
                tagLabel.Padding = new Padding(8, 4, 8, 4);
                tagLabel.Margin = new Padding(3);

                switch (tag)
                {
                    case "Vegetarian":
                        tagLabel.BackColor = Color.LightGreen;
                        break;
                    case "Vegan":
                        tagLabel.BackColor = Color.LightBlue;
                        break;
                    case "Dairy Free":
                        tagLabel.BackColor = Color.Plum;
                        break;
                    case "Low Carb":
                        tagLabel.BackColor = Color.Khaki;
                        break;
                    case "Gluten Free":
                        tagLabel.BackColor = Color.LightSkyBlue;
                        break;
                    case "Low Sodium":
                        tagLabel.BackColor = Color.LightCoral;
                        break;
                    default:
                        tagLabel.BackColor = Color.LightGray;
                        break;
                }

                flow_diet_tag.Controls.Add(tagLabel);
            }
        }

        private void lbl_author_name_Click(object sender, EventArgs e)
        {

        }
    }
}