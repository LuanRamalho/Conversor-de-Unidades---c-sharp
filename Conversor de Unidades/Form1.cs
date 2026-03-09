using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Conversor_de_Unidades
{
    public partial class Form1 : Form
    {
        private Dictionary<string, string[]> units = new Dictionary<string, string[]>
        {
            { "massa", new[] { "miligrama", "grama", "quilograma", "onça", "libra" } },
            { "volume", new[] { "mililitro", "metro cúbico", "litro" } },
            { "combustível", new[] { "litro", "galão", "galão britânico" } },
            { "velocidade", new[] { "kmh", "mph", "ms" } },
            { "dado", new[] { "bit", "byte", "kilobyte", "megabyte", "gigabyte", "terabyte" } },
            { "comprimento", new[] { "picômetro", "nanômetro", "micrômetro", "milímetro", "centímetro", "metro", "pé", "jarda", "polegada", "quilômetro", "milha náutica" } },
            { "temperatura", new[] { "Celsius", "Fahrenheit", "Kelvin" } },
            { "tempo", new[] { "milissegundos", "segundos", "minutos", "horas", "dias", "semanas", "meses", "anos", "décadas", "séculos" } },
            { "frequência", new[] { "Hertz", "quilohertz", "megahertz", "gigahertz" } },
            { "área", new[] { "quilômetro quadrado", "metro quadrado", "milha quadrada", "jarda quadrada", "pé quadrado", "polegada quadrada", "hectare", "acre" } }
        };

        private ComboBox cbMeasureType = null!;
        private ComboBox cbUnitFrom = null!;
        private ComboBox cbUnitTo = null!;
        private TextBox txtValue = null!;
        private Label lblResult = null!;
        private Button btnConvert = null!;

        public Form1()
        {
            InitializeComponentManual();
            this.Text = "Conversor de Unidades";
            this.BackColor = Color.Cyan;
            this.Size = new Size(450, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitializeComponentManual()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25) };
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 7 };

            cbMeasureType = new ComboBox { Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cbMeasureType.DataSource = new List<string>(units.Keys);
            cbMeasureType.SelectedIndexChanged += (s, e) => PopulateUnits();

            cbUnitFrom = new ComboBox { Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cbUnitTo = new ComboBox { Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            txtValue = new TextBox { Width = 200 };
            
            btnConvert = new Button { 
                Text = "CONVERTER", 
                BackColor = Color.DarkGreen, 
                ForeColor = Color.White, 
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Height = 45, Width = 180
            };
            btnConvert.Click += Convert_Click!;

            lblResult = new Label { 
                Text = "Resultado aparecerá aqui", 
                Font = new Font("Segoe UI", 11, FontStyle.Bold), 
                ForeColor = Color.Black, 
                AutoSize = true,
                Padding = new Padding(0, 20, 0, 0)
            };

            layout.Controls.Add(new Label { Text = "Categoria:", Anchor = AnchorStyles.Left }, 0, 0);
            layout.Controls.Add(cbMeasureType, 1, 0);
            layout.Controls.Add(new Label { Text = "De:", Anchor = AnchorStyles.Left }, 0, 1);
            layout.Controls.Add(cbUnitFrom, 1, 1);
            layout.Controls.Add(new Label { Text = "Para:", Anchor = AnchorStyles.Left }, 0, 2);
            layout.Controls.Add(cbUnitTo, 1, 2);
            layout.Controls.Add(new Label { Text = "Valor:", Anchor = AnchorStyles.Left }, 0, 3);
            layout.Controls.Add(txtValue, 1, 3);
            layout.Controls.Add(btnConvert, 0, 5);
            layout.SetColumnSpan(btnConvert, 2);
            layout.Controls.Add(lblResult, 0, 6);
            layout.SetColumnSpan(lblResult, 2);

            panel.Controls.Add(layout);
            this.Controls.Add(panel);
            PopulateUnits();
        }

        private void PopulateUnits()
        {
            if (cbMeasureType.SelectedItem == null) return;
            string type = cbMeasureType.SelectedItem.ToString()!;
            cbUnitFrom.DataSource = (string[])units[type].Clone();
            cbUnitTo.DataSource = (string[])units[type].Clone();
        }

        private void Convert_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtValue.Text, out double value))
            {
                MessageBox.Show("Insira um número válido.", "Erro de Entrada");
                return;
            }

            string type = cbMeasureType.SelectedItem?.ToString() ?? "";
            string from = cbUnitFrom.SelectedItem?.ToString() ?? "";
            string to = cbUnitTo.SelectedItem?.ToString() ?? "";
            
            double result = ExecuteConversion(type, from, to, value);
            lblResult.Text = $"{value} {from} =\n{result:G6} {to}";
        }

        private double ExecuteConversion(string type, string from, string to, double val)
        {
            if (from == to) return val;

            return type switch
            {
                "massa" => ConvertGeneric(val, from, to, new Dictionary<string, double> {
                    {"grama", 1.0}, {"miligrama", 1000.0}, {"quilograma", 0.001}, {"onça", 0.035274}, {"libra", 0.00220462} }),
                
                "comprimento" => ConvertGeneric(val, from, to, new Dictionary<string, double> {
                    {"metro", 1.0}, {"picômetro", 1e12}, {"nanômetro", 1e9}, {"micrômetro", 1e6}, {"milímetro", 1000.0}, 
                    {"centímetro", 100.0}, {"pé", 3.28084}, {"jarda", 1.09361}, {"polegada", 39.3701}, {"quilômetro", 0.001}, {"milha náutica", 0.000539957} }),

                "tempo" => ConvertGeneric(val, from, to, new Dictionary<string, double> {
                    {"segundos", 1.0}, {"milissegundos", 1000.0}, {"minutos", 1.0/60.0}, {"horas", 1.0/3600.0}, {"dias", 1.0/8400.0},
                    {"semanas", 1.0/604800.0}, {"meses", 1.0/2629746.0}, {"anos", 1.0/31556952.0}, {"décadas", 1.0/315569520.0}, {"séculos", 1.0/3155695200.0} }),

                "dado" => ConvertGeneric(val, from, to, new Dictionary<string, double> {
                    {"byte", 1.0}, {"bit", 8.0}, {"kilobyte", 1.0/1024.0}, {"megabyte", 1.0/Math.Pow(1024, 2)}, 
                    {"gigabyte", 1.0/Math.Pow(1024, 3)}, {"terabyte", 1.0/Math.Pow(1024, 4)} }),

                "velocidade" => ConvertGeneric(val, from, to, new Dictionary<string, double> {
                    {"ms", 1.0}, {"kmh", 3.6}, {"mph", 2.23694} }),

                "área" => ConvertGeneric(val, from, to, new Dictionary<string, double> {
                    {"metro quadrado", 1.0}, {"quilômetro quadrado", 1e-6}, {"milha quadrada", 3.861e-7}, 
                    {"jarda quadrada", 1.19599}, {"pé quadrado", 10.7639}, {"polegada quadrada", 1550.0}, {"hectare", 0.0001}, {"acre", 0.000247105} }),

                "frequência" => ConvertGeneric(val, from, to, new Dictionary<string, double> {
                    {"Hertz", 1.0}, {"quilohertz", 0.001}, {"megahertz", 1e-6}, {"gigahertz", 1e-9} }),

                "volume" => ConvertGeneric(val, from, to, new Dictionary<string, double> {
                    {"litro", 1.0}, {"mililitro", 1000.0}, {"metro cúbico", 0.001} }),

                "combustível" => ConvertGeneric(val, from, to, new Dictionary<string, double> {
                    {"litro", 1.0}, {"galão", 0.264172}, {"galão britânico", 0.219969} }),

                "temperatura" => ConvertTemperature(from, to, val),
                _ => val
            };
        }

        private double ConvertGeneric(double val, string from, string to, Dictionary<string, double> rates)
        {
            double baseValue = val / rates[from];
            return baseValue * rates[to];
        }

        private double ConvertTemperature(string from, string to, double val)
        {
            double celsius = from switch {
                "Fahrenheit" => (val - 32) * 5 / 9,
                "Kelvin" => val - 273.15,
                _ => val
            };
            return to switch {
                "Fahrenheit" => (celsius * 9 / 5) + 32,
                "Kelvin" => celsius + 273.15,
                _ => celsius
            };
        }
    }
}