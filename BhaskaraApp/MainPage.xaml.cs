
namespace BhaskaraApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularClicked(object sender, EventArgs e)
    {
       
        LabelDelta.Text = string.Empty;
        LabelResultado.Text = string.Empty;

       
        if (!double.TryParse(EntryA.Text, out double a) ||
            !double.TryParse(EntryB.Text, out double b) ||
            !double.TryParse(EntryC.Text, out double c))
        {
            LabelResultado.Text = "Por favor, insira valores numéricos válidos.";
            return;
        }

       
        if (a == 0)
        {
            LabelResultado.Text = "O coeficiente 'A' deve ser diferente de zero.";
            return;
        }

       
        double delta = (b * b) - (4 * a * c);
        LabelDelta.Text = $"Δ (Delta) = {delta:F2}";

     
        if (delta < 0)
        {
            LabelResultado.Text = "A equação não possui raízes reais.";
        }
      
        else if (delta == 0)
        {
            double x = -b / (2 * a);
            LabelResultado.Text = $"Raiz única: X = {x:F2}";
        }
      
        else
        {
            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

            LabelResultado.Text = $"X₁ = {x1:F2}\nX₂ = {x2:F2}";
        }
    }
}