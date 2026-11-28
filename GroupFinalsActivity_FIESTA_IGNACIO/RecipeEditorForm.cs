using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace GroupFinalsActivity_FIESTA_IGNACIO
{
    public partial class RecipeEditorForm : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(
            IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private const int EM_SETCUEBANNER = 0x1501;

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            SendMessage(textBox.Handle, EM_SETCUEBANNER,
                (IntPtr)1, placeholder);
        }
        public RecipeEditorForm()


        {
            InitializeComponent();

            SetPlaceholder(txt_recipe_name, "Enter recipe name...");
            SetPlaceholder(txt_author_name, "Enter author name...");
            SetPlaceholder(textBox2, "Enter ingredients...");
            SetPlaceholder(textBox3, "Enter instructions...");

            cmb_category.Items.Insert(0, "Select meal category...");
            cmb_difficulty.Items.Insert(0, "Select difficulty...");
            cmb_cuisine.Items.Insert(0, "Select cuisine...");

            cmb_category.SelectedIndex = 0;
            cmb_difficulty.SelectedIndex = 0;
            cmb_cuisine.SelectedIndex = 0;
        }


        private bool ValidateRecipeFields()
        {
            error_check.Clear();

            bool isValid = true;

            // Recipe Name: 3–80 characters
            string recipeName = txt_recipe_name.Text.Trim();

            if (recipeName.Length < 3 || recipeName.Length > 20)
            {
                error_check.SetError(txt_recipe_name,
                    "Recipe name must be between 3 and 20 characters.");
                isValid = false;
            }

            // Author: 2–60 characters
            string author = txt_author_name.Text.Trim();

            if (author.Length < 2 || author.Length > 20)
            {
                error_check.SetError(txt_author_name,
                    "Author name must be between 2 and 20 characters.");
                isValid = false;
            }

            // Category
            if (cmb_category.SelectedIndex <= 0)
            {
                error_check.SetError(cmb_category,
                    "Please select a meal category.");
                isValid = false;
            }

            // Difficulty
            if (cmb_difficulty.SelectedIndex <= 0)
            {
                error_check.SetError(cmb_difficulty,
                    "Please select a difficulty level.");
                isValid = false;
            }

            // Prep Time: 1–1440 minutes
            if (!int.TryParse(txt_prep_time.Text, out int prepTime) ||
                prepTime < 1 || prepTime > 1440)
            {
                error_check.SetError(txt_prep_time,
                    "Prep time must be between 1 and 1440 minutes.");
                isValid = false;
            }

            // Servings: 0-20
            if (!int.TryParse(lst_serving.SelectedItem?.ToString(),
                out int servings) || servings < 0 || servings > 21)
            {
                error_check.SetError(lst_serving,
                    "Please select a valid serving amount.");
                isValid = false;
            }

            // Ingredients: 5–3000 characters
            string ingredients = textBox2.Text.Trim();

            if (ingredients.Length < 5 || ingredients.Length > 3000)
            {
                error_check.SetError(textBox2, "");
                MessageBox.Show(
                    "Ingredients must contain between 5 and 3000 characters.",
                    "Invalid Ingredients",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                isValid = false;
            }

            // Instructions: 10–10000 characters
            string instructions = textBox3.Text.Trim();

            if (instructions.Length < 10 || instructions.Length > 10000)
            {
                error_check.SetError(textBox3, "");
                MessageBox.Show(
                    "Instructions must contain between 10 and 10000 characters.",
                    "Invalid Instructions",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                isValid = false;
            }

            return isValid;
        }

        private void ClearValidationErrors()
        {
            error_check.Clear();
        }


        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_browse_pic_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    pbx_recipe_pic.Image?.Dispose();

                    using (Image image = Image.FromFile(dialog.FileName))
                    {
                        pbx_recipe_pic.Image = new Bitmap(image);
                    }

                    selectedImagePath = dialog.FileName;

                    pbx_recipe_pic.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }


        private void btn_remove_pic_Click(object sender, EventArgs e)
        {
            pbx_recipe_pic.Image?.Dispose();
            pbx_recipe_pic.Image = null;
            selectedImagePath = "";
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!ValidateRecipeFields())
            {
                MessageBox.Show(
                    "Please correct the highlighted fields before saving.",
                    "Invalid Recipe",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Recipe recipe = new Recipe();

            recipe.Name = txt_recipe_name.Text;
            recipe.Cuisine = cmb_cuisine.Text;
            recipe.Category = cmb_category.Text;
            recipe.Difficulty = cmb_difficulty.Text;
            recipe.Author = txt_author_name.Text;
            recipe.Ingredients = textBox2.Text;
            recipe.Instructions = textBox3.Text;

            recipe.PrepTime = int.TryParse(txt_prep_time.Text, out int prep) ? prep : 0;
            recipe.Servings = int.TryParse(lst_serving.SelectedItem?.ToString(), out int servings) ? servings : 1;
            recipe.ImagePath = selectedImagePath;

            if (chk_vegetarian.Checked) recipe.DietaryTags.Add("Vegetarian");
            if (chk_vegan.Checked) recipe.DietaryTags.Add("Vegan");
            if (chk_low_carb.Checked) recipe.DietaryTags.Add("Low Carb");
            if (chk_dairy_free.Checked) recipe.DietaryTags.Add("Dairy Free");
            if (chk_gluten_free.Checked) recipe.DietaryTags.Add("Gluten Free");
            if (chk_low_sodium.Checked) recipe.DietaryTags.Add("Low Sodium");

            using (RecipeDetailsForm details = new RecipeDetailsForm(recipe))
            {
                details.ShowDialog(this);
            }
        }

        private void btn_remove_Click(object sender, EventArgs e)
        {
            // Recipe deletion will be implemented with the database.
        }
        private string selectedImagePath = "";
    
    
    }
}
