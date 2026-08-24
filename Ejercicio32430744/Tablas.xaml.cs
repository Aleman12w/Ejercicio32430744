namespace Ejercicio32430744;

public partial class Tablas : ContentPage
{
	public Tablas()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
        string resultado = "";

        
        for (int i = 1; i <= 10; i++)
        {
            resultado += $"TABLA DEL {i}\n\n";

            
            for (int j = 1; j <= 10; j++)
            {
                int multiplicacion = i * j;

                resultado += $"{i} x {j} = {multiplicacion}\n";
            }

            resultado += "\n";
        }

        
        lblResultado.Text = resultado;
    }
}