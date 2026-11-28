
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;

namespace GroupFinalsActivity_FIESTA_IGNACIO
{
    public partial class RecipeDetailsForm : Form
    {
        private TextBox txtIngredientsDisplay;
        private TextBox txtInstructionsDisplay;

        private Label lblCategoryValue;
        private Label lblDifficultyValue;
        private Label lblAuthorValue;
        private Label lblPrepTimeValue;
        private Label lblServingsValue;

        public RecipeDetailsForm()
        {
            InitializeComponent();

            SetupDisplayControls();

            btn_cancel.Click += btn_cancel_Click;
            btn_edit.Click += btn_edit_Click;

            Text = "Recipe Details";
            StartPosition = FormStartPosition.CenterParent;
        }

        public RecipeDetailsForm(Recipe recipe) : this()
        {
            LoadRecipe(recipe);
        }

        private void SetupDisplayControls()
        {
            lblCategoryValue = CreateValueLabel("lblCategoryValue", 440, 150);
            lblDifficultyValue = CreateValueLabel("lblDifficultyValue", 440, 180);
            lblAuthorValue = CreateValueLabel("lblAuthorValue", 435, 117);
            lblPrepTimeValue = CreateValueLabel("lblPrepTimeValue", 670, 117);
            lblServingsValue = CreateValueLabel("lblServingsValue", 675, 150);

            flow_diet_tags.AutoSize = false;
            flow_diet_tags.AutoScroll = false;
            flow_diet_tags.WrapContents = false;
            flow_diet_tags.FlowDirection = FlowDirection.TopDown;
            flow_diet_tags.Location = new Point(360, 49);
            flow_diet_tags.Size = new Size(450, 65);
            flow_diet_tags.Padding = Padding.Empty;

            label11.Visible = false;

            txtIngredientsDisplay = new TextBox
            {
                Name = "txtIngredientsDisplay",
                Location = new Point(18, 26),
                Size = new Size(349, 180),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                WordWrap = true,
                BorderStyle = BorderStyle.None,
                BackColor = grp_ingredient.BackColor
            };

            grp_ingredient.Controls.Add(txtIngredientsDisplay);

            label12.Visible = false;

            txtInstructionsDisplay = new TextBox
            {
                Name = "txtInstructionsDisplay",
                Location = new Point(18, 26),
                Size = new Size(349, 180),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                WordWrap = true,
                BorderStyle = BorderStyle.None,
                BackColor = grp_instruction.BackColor
            };

            grp_instruction.Controls.Add(txtInstructionsDisplay);

            pbx_recipe_pic.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private Label CreateValueLabel(string name, int x, int y)
        {
            Label lbl = new Label
            {
                Name = name,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F)
            };

            grp_recipe.Controls.Add(lbl);

            return lbl;
        }

        private void LoadRecipe(Recipe recipe)
        {
            if (recipe == null)
                throw new ArgumentNullException(nameof(recipe));

            lbl_recipe_name.Text = recipe.Name;

            lblCategoryValue.Text = recipe.Category;
            lblDifficultyValue.Text = recipe.Difficulty;
            lblAuthorValue.Text = recipe.Author;
            lblPrepTimeValue.Text = recipe.PrepTime + " minutes";
            lblServingsValue.Text = recipe.Servings.ToString();

            DisplayDietaryTags(recipe);

            txtIngredientsDisplay.Text = recipe.Ingredients;
            txtInstructionsDisplay.Text = recipe.Instructions;

            // Load recipe picture
            pbx_recipe_pic.SizeMode = PictureBoxSizeMode.StretchImage;

            if (!string.IsNullOrWhiteSpace(recipe.ImagePath)
                && File.Exists(recipe.ImagePath))
            {
                using (Image image = Image.FromFile(recipe.ImagePath))
                {
                    pbx_recipe_pic.Image?.Dispose();
                    pbx_recipe_pic.Image = new Bitmap(image);
                }
            }
            else
            {
                pbx_recipe_pic.Image?.Dispose();
                pbx_recipe_pic.Image = null;
            }
        }


        private void DisplayDietaryTags(Recipe recipe)
        {
            flow_diet_tags.SuspendLayout();
            flow_diet_tags.Controls.Clear();

            List<Label> tags = new List<Label>();

            // Add cuisine as the first badge
            if (!string.IsNullOrWhiteSpace(recipe.Cuisine))
            {
                Label cuisineLabel = new Label
                {
                    Text = recipe.Cuisine,
                    AutoSize = true,
                    Padding = new Padding(8, 4, 8, 4),
                    Margin = new Padding(3),
                    ForeColor = Color.Black,
                    BackColor = Color.NavajoWhite
                };

                tags.Add(cuisineLabel);
            }

            // Add dietary tags
            foreach (string tag in recipe.DietaryTags)
            {
                Label tagLabel = new Label
                {
                    Text = tag.Replace(" ", "-"),
                    AutoSize = true,
                    Padding = new Padding(8, 4, 8, 4),
                    Margin = new Padding(3),
                    ForeColor = Color.Black
                };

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

                tags.Add(tagLabel);
            }

            // Display None if there are no cuisine or dietary tags
            if (tags.Count == 0)
            {
                tags.Add(new Label
                {
                    Text = "None",
                    AutoSize = true,
                    Padding = new Padding(8, 4, 8, 4),
                    Margin = new Padding(3),
                    BackColor = Color.LightGray
                });
            }

            CenterDietaryTags(tags);

            flow_diet_tags.ResumeLayout();
        }


        private void CenterDietaryTags(List<Label> tags)
        {
            int availableWidth = flow_diet_tags.ClientSize.Width;
            int currentY = 0;
            int index = 0;

            while (index < tags.Count)
            {
                List<Label> rowTags = new List<Label>();
                int rowWidth = 0;
                int rowHeight = 0;

                while (index < tags.Count)
                {
                    Label tag = tags[index];
                    int tagWidth = tag.Width + tag.Margin.Horizontal;

                    if (rowWidth + tagWidth > availableWidth && rowTags.Count > 0)
                        break;

                    rowTags.Add(tag);
                    rowWidth += tagWidth;
                    rowHeight = Math.Max(
                        rowHeight,
                        tag.Height + tag.Margin.Vertical);

                    index++;
                }

                Panel rowPanel = new Panel
                {
                    Width = availableWidth,
                    Height = rowHeight,
                    Margin = Padding.Empty,
                    Padding = Padding.Empty
                };

                int currentX = Math.Max(0, (availableWidth - rowWidth) / 2);

                foreach (Label tag in rowTags)
                {
                    tag.Location = new Point(
                        currentX + tag.Margin.Left,
                        tag.Margin.Top);

                    rowPanel.Controls.Add(tag);

                    currentX += tag.Width + tag.Margin.Horizontal;
                }

                flow_diet_tags.Controls.Add(rowPanel);
                currentY += rowHeight;
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Recipe editing will be connected in the next stage.",
                "Recipe Manager",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void label8_Click(object sender, EventArgs e)
        {
        }

        private void lbl_cuisine_Click(object sender, EventArgs e)
        {

        }
    }
}
