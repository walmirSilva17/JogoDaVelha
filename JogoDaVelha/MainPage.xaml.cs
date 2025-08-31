using System;

namespace JogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "x";
        Button[,] botoes;

        public MainPage()
        {
            InitializeComponent();

            // Inicializa a matriz de botões com os nomes definidos no XAML
            botoes = new Button[3, 3]
            {
                { btn10, btn11, btn12 },
                { btn20, btn21, btn22 },
                { btn30, btn31, btn32 }
            };
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.Text = vez;
            btn.IsEnabled = false;

            if (VerificarVencedor())
            {
                DisplayAlert("Resultado", $"Jogador {vez} venceu!", "OK");
                DesabilitarTodosOsBotoes();
            }
            else
            {
                vez = (vez == "x") ? "o" : "x";
            }
        }

        private bool VerificarVencedor()
        {
            // Verifica linhas
            for (int i = 0; i < 3; i++)
            {
                if (botoes[i, 0].Text == vez &&
                    botoes[i, 1].Text == vez &&
                    botoes[i, 2].Text == vez)
                    return true;
            }

            // Verifica colunas
            for (int i = 0; i < 3; i++)
            {
                if (botoes[0, i].Text == vez &&
                    botoes[1, i].Text == vez &&
                    botoes[2, i].Text == vez)
                    return true;
            }

            // Verifica diagonais
            if (botoes[0, 0].Text == vez &&
                botoes[1, 1].Text == vez &&
                botoes[2, 2].Text == vez)
                return true;

            if (botoes[0, 2].Text == vez &&
                botoes[1, 1].Text == vez &&
                botoes[2, 0].Text == vez)
                return true;

            return false;
        }

        private void DesabilitarTodosOsBotoes()
        {
            foreach (var btn in botoes)
            {
                btn.IsEnabled = false;
            }
        }
    }
}
