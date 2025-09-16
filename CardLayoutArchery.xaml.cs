using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PFGA_Cards
{
    /// <summary>
    /// Interaction logic for CardLayoutArchery.xaml
    /// </summary>
    public partial class CardLayoutArchery : UserControl
    {
        public CardLayoutArchery()
        {
            
        }

        public CardLayoutArchery(Card card)
        {
            InitializeComponent();

            this.ExpiryDate.Text = card.Expires;
            this.FirstName.Text = card.FirstName;
            this.LastName.Text = card.LastName;
            this.CardNumber.Text = card.CardNumber;
            this.CardPicture.Source = card.Picture;
        }
    }
}
