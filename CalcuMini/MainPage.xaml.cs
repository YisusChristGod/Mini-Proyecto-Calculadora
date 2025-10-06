namespace CalcuMini
{
    public partial class MainPage : ContentPage
    {
        string expresion = "";
        bool ultimoEsOperador = false;
        bool hayPunto = false;

        public MainPage()
        {
            InitializeComponent();
        }

        void Numero_Clicked(object sender, EventArgs e)
        {
            var boton = (Button)sender;
            expresion += boton.Text;
            Pantalla.Text = expresion;
            ultimoEsOperador = false;
        }

        void Operacion_Clicked(object sender, EventArgs e)
        {
            var boton = (Button)sender;

            if (string.IsNullOrEmpty(expresion) || ultimoEsOperador)
                return;

            string op = boton.Text switch
            {
                "÷" => "/",
                "×" => "*",
                _ => boton.Text
            };

            expresion += op;
            Pantalla.Text = expresion;
            ultimoEsOperador = true;
            hayPunto = false;
        }

        void Punto_Clicked(object sender, EventArgs e)
        {
            if (hayPunto || ultimoEsOperador || expresion.EndsWith("."))
                return;

            expresion += ".";
            Pantalla.Text = expresion;
            hayPunto = true;
        }

        void Limpiar_Clicked(object sender, EventArgs e)
        {
            expresion = "";
            Pantalla.Text = "";
            ultimoEsOperador = false;
            hayPunto = false;
        }

        void Borrar_Clicked(object sender, EventArgs e)
        {
            if (expresion.Length > 0)
            {
                if (expresion.EndsWith(".")) hayPunto = false;
                expresion = expresion.Remove(expresion.Length - 1);
                Pantalla.Text = expresion;
            }
        }

        void Igual_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (expresion.Contains("/0"))
                {
                    Pantalla.Text = "Error: División por 0";
                    return;
                }

                double resultado = Convert.ToDouble(new System.Data.DataTable().Compute(expresion, null));
                Pantalla.Text = resultado.ToString();
                expresion = resultado.ToString();
                hayPunto = expresion.Contains(".");
            }
            catch
            {
                Pantalla.Text = "Error";
                expresion = "";
            }
        }
    }
}
