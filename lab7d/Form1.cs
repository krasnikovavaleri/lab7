using System;
using System.Windows.Forms;

namespace lab7d
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboProduct.Items.Add("Помада");
            cboProduct.Items.Add("Румяна");
            cboProduct.Items.Add("Хайлайтер");
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (cboProduct.SelectedItem == null)
            {
                lblResult.Text = "Оберіть засіб.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtShade.Text))
            {
                lblResult.Text = "Введіть відтінок.";
                return;
            }

            string shade = txtShade.Text.Trim();
            Cosmetic c;

            switch (cboProduct.SelectedItem.ToString())
            {
                case "Помада":
                    c = new Lipstick(shade);
                    break;

                case "Румяна":
                    c = new Blush(shade);
                    break;

                default:
                    c = new Highlighter(shade);
                    break;
            }

            lblResult.Text = c.Apply();
        }
    }

    // ===== Класи розташовані ПІСЛЯ Form1, щоб Designer працював =====

    public class Cosmetic
    {
        public string Shade { get; set; }
        public Cosmetic(string shade)
        {
            Shade = shade;
        }

        public virtual string Apply()
        {
            return $"Нанесено відтінок: {Shade}.";
        }
    }

    public class Lipstick : Cosmetic
    {
        public Lipstick(string shade) : base(shade) { }
        public override string Apply()
        {
            return $"Помада нанесена. Відтінок: {Shade}.";
        }
    }

    public class Blush : Cosmetic
    {
        public Blush(string shade) : base(shade) { }
        public override string Apply()
        {
            return $"Румяна нанесені. Відтінок: {Shade}.";
        }
    }

    public class Highlighter : Cosmetic
    {
        public Highlighter(string shade) : base(shade) { }
        public override string Apply()
        {
            return $"Хайлайтер нанесений. Відтінок: {Shade}.";
        }
    }
}
