namespace C1AGUILUZ
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnInvertirClicked(object sender, EventArgs e)
        {
            // Intentar convertir los campos a números
            bool v1 = double.TryParse(txtNum1.Text, out double n1);
            bool v2 = double.TryParse(txtNum2.Text, out double n2);
            bool v3 = double.TryParse(txtNum3.Text, out double n3);
            bool v4 = double.TryParse(txtNum4.Text, out double n4);

            // Verificar que todos sean números válidos
            if (v1 && v2 && v3 && v4)
            {
                lblResultado.TextColor = Color.FromArgb("#22C55E"); // Verde Neón
                lblResultado.Text = $"Resultado: {n4}, {n3}, {n2}, {n1}";
            }
            else
            {
                lblResultado.TextColor = Color.FromArgb("#EF4444"); // Rojo
                lblResultado.Text = "Por favor ingresa los 4 números";
            }
        }
    }
}