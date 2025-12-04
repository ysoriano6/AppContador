namespace AppContador
{
    public partial class MainPage : ContentPage
    {
        public List<string> ListaOpciones { get; set; }
        int count1 = 0;
        int count2 = 0;

        public MainPage()
        {
            InitializeComponent();

            PickerOpciones1.SelectedIndexChanged += (s, e) =>
            {
                if (PickerOpciones1.SelectedIndex != -1)
                {
                    string sel = PickerOpciones1.SelectedItem.ToString();

                    switch(sel)
                    {
                        case "America":
                            img1.Source = "america.png";
                            break;
                        case "Atlas":
                            img1.Source = "atlas.png";
                            break;
                        case "Chivas":
                            img1.Source = "chivas.png";
                            break;
                        case "Cruz Azul":
                            img1.Source = "cruzazul.png";
                            break;
                        case "Juarez":
                            img1.Source = "juarez.png";
                            break;
                        case "Leon":
                            img1.Source = "leonfc.png";
                            break;
                        case "Mazatlan":
                            img1.Source = "mazatlan.png";
                            break;
                        case "Necaxa":
                            img1.Source = "necaxa.png";
                            break;
                        case "Pachuca":
                            img1.Source = "pachuca.png";
                            break;
                        case "Puebla":
                            img1.Source = "puebla.png";
                            break;
                        case "Pumas":
                            img1.Source = "pumas.png";
                            break;
                        case "Queretaro":
                            img1.Source = "queretaro.png";
                            break;
                        case "Rayados":
                            img1.Source = "rayados.png";
                            break;
                        case "San Luiz":
                            img1.Source = "sanluiz.png";
                            break;
                        case "Santos Laguna":
                            img1.Source = "santoslaguna.png";
                            break;
                        case "Toluca":
                            img1.Source = "toluca.png";
                            break;
                        case "Xolos de Tijuana":
                            img1.Source = "xolostijuana.png";
                            break;
                        default:
                            img1.Source = "santoslaguna.png";
                            break;
                    }
                }
            };
            PickerOpciones2.SelectedIndexChanged += (s, e) =>
            {
                if (PickerOpciones2.SelectedIndex != -1)
                {
                    string sel = PickerOpciones2.SelectedItem.ToString();

                    switch (sel)
                    {
                        case "America":
                            img2.Source = "america.png";
                            break;
                        case "Atlas":
                            img2.Source = "atlas.png";
                            break;
                        case "Chivas":
                            img2.Source = "chivas.png";
                            break;
                        case "Cruz Azul":
                            img2.Source = "cruzazul.png";
                            break;
                        case "Juarez":
                            img2.Source = "juarez.png";
                            break;
                        case "Leon":
                            img2.Source = "leonfc.png";
                            break;
                        case "Mazatlan":
                            img2.Source = "mazatlan.png";
                            break;
                        case "Necaxa":
                            img2.Source = "necaxa.png";
                            break;
                        case "Pachuca":
                            img2.Source = "pachuca.png";
                            break;
                        case "Puebla":
                            img2.Source = "puebla.png";
                            break;
                        case "Pumas":
                            img2.Source = "pumas.png";
                            break;
                        case "Queretaro":
                            img2.Source = "queretaro.png";
                            break;
                        case "Rayados":
                            img2.Source = "rayados.png";
                            break;
                        case "San Luiz":
                            img2.Source = "sanluiz.png";
                            break;
                        case "Santos Laguna":
                            img2.Source = "santoslaguna.png";
                            break;
                        case "Toluca":
                            img2.Source = "toluca.png";
                            break;
                        case "Xolos de Tijuana":
                            img2.Source = "xolostijuana.png";
                            break;
                        default:
                            img2.Source = "santoslaguna.png";
                            break;
                    }
                }
            };
        }

        private void btnSumar1_Clicked(object? sender, EventArgs e)
        {
            count1++;
            
            lblContador1.Text = count1.ToString();
            SemanticScreenReader.Announce(lblContador1.Text);
        }
        private void btnRestar1_Clicked(object sender, EventArgs e)
        {
            if (count1 > 0)
            {
                count1--;
                lblContador1.Text = count1.ToString();
                
            }
        }
        private void btnSumar2_Clicked(object? sender, EventArgs e)
        {
            count2++;

            lblContador2.Text = count2.ToString();
            SemanticScreenReader.Announce(lblContador2.Text);
        }
        private void btnRestar2_Clicked(object sender, EventArgs e)
        {
            if (count2 > 0)
            {
                count2--;
                lblContador2.Text = count2.ToString();

            }
        }
    }
}
