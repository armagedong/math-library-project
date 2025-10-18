using System.Diagnostics.Eventing.Reader;
using System.Security.Policy;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BMI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Input.Click += Input_Click;
            
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void Input_Click(object sender, RoutedEventArgs e)
        {
            double bml = Math.Round(double.Parse(weight.Text) / Math.Pow(double.Parse(height.Text) / 100, 2), 2);
            BML.Text = bml.ToString();
            if (bml > 20 && bml < 25)
            {
                power.Text = "Bдеальный вес, риски для здоровья минимальны.";
                move.Text = "Нет";
            }
            //ghjdthtregdjfgbjdfg
            else if (bml > 25 && bml < 30)
            {
                power.Text = "Наличие лишнего веса; для активных мужчин до 27 – это может быть нормой, но для большинства людей рекомендуется стремление к норме.";
                move.Text = "Желательно уменьшение веса";
            }
            else if (bml > 30 && bml < 35)
            {
                power.Text = "Первая стадия ожирения, значительное увеличение рисков для здоровья.";
                move.Text = "Крайне желательно уменьшение массы тела";
            }
            else if (bml > 35)
            { 
                power.Text = "Продвинутое ожирение, крайне важно обратиться к врачу и начать программу коррекции веса.";
                move.Text = "Необходимы срочные меры по уменьшению массы тела";
            }
            else
            {
                power.Text = "Дефицит массы тела";
                move.Text = "Рекомендуется набрать вес";
            }


        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <returns></returns>

        private bool ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selected = ComboBox.SelectedItem.ToString();
            if (selected == "Мужчина")
                return true;
            else
                return false;
        }
        private bool abc(bool a)
        {
            return a;
        }
        
        

    }
}