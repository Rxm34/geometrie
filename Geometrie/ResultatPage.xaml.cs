using Geometrie;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Geometrie
{
    public partial class ResultatPage : Page
    {
        private List<(string questionText, string userAnswer, string correctAnswer, string detailedCalculation)> recapitulatif;
        private int bonnesReponses;
        private ClasseCalcul calcul = new ClasseCalcul();

        public ResultatPage(int bonnesReponses, List<(string questionText, string userAnswer, string correctAnswer, string detailedCalculation)> recapitulatif)
        {
            InitializeComponent();
            this.recapitulatif = recapitulatif;
            this.bonnesReponses = bonnesReponses;

            TxtScore.Text = $"Tu as obtenu {bonnesReponses} / 20 🎉";

            if (bonnesReponses == 20)
                TxtMessage.Text = "Parfait ! 👑";
            else if (bonnesReponses >= 15)
                TxtMessage.Text = "Excellent travail ! 🌟";
            else if (bonnesReponses >= 10)
                TxtMessage.Text = "Pas mal ! Continue comme ça ! 💪";
            else
                TxtMessage.Text = "Tu peux faire mieux ! Réessaie 😊";
        }

        private void BtnAccueil_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Window.GetWindow(this)?.Close();
        }

        private void BtnQuitter_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void BtnVoirRecap_Click(object sender, RoutedEventArgs e)
        {
            var recapWithCalculations = new List<(string questionText, string userAnswer, string correctAnswer, string detailedCalculation)>();

            foreach (var item in recapitulatif)
            {
                string detailedCalculation = item.detailedCalculation;

                if (detailedCalculation.Contains("x"))
                {
                    int randomValue = calcul.Init();
                    detailedCalculation += $" => Exemple de calcul avec valeur aléatoire : {randomValue}";
                }

                recapWithCalculations.Add((item.questionText, item.userAnswer, item.correctAnswer, detailedCalculation));
            }

            // ✅ On passe aussi bonnesReponses ici
            RecapitulatifPage recapitulatifPage = new RecapitulatifPage(recapWithCalculations, bonnesReponses);
            NavigationService.Navigate(recapitulatifPage);
        }

        private void NavigationFrame_Navigated(object sender, NavigationEventArgs e)
        {
            // Optionnel : logique si besoin
        }
    }
}
