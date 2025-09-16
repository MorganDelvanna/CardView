
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Data;
using System.Printing;


namespace PFGA_Cards
{
    /// <summary>
    /// Interaction logic for CardViewer.xaml
    /// </summary>
    public partial class CardViewer : UserControl
    {
        public delegate void CardViewerEventHandler(object sender, CardViewerEventArgs args);
        public event CardViewerEventHandler OnButtonClick;
        private DataTable CardData { get; set; }
        private bool showPending { get; set; }
        private int showPage { get; set; }

        public CardViewer(DataTable cardData)
        {
            CardData = cardData;
            showPending = true;
            showPage = 1;
            InitializeComponent();   
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CardPage page = new CardPage();
           
            this.documentViewer1.Document = page.CreateFrontPage(CardData, showPending);
            this.documentViewer1.FitToWidth();
        }

        private void Print_Click(object sender, RoutedEventArgs e)
        {
            CardViewerEventArgs retvals = new CardViewerEventArgs(true);

            try { 
                // get a print dialog, defaulted to default printer and default printer's preferences.
                PrintDialog printDialog = new PrintDialog();
                printDialog.PrintQueue = LocalPrintServer.GetDefaultPrintQueue();
                printDialog.PrintTicket = printDialog.PrintQueue.DefaultPrintTicket;
                printDialog.UserPageRangeEnabled = true;
                printDialog.CurrentPageEnabled = true;
                printDialog.PrintTicket.PageOrientation = PageOrientation.Landscape;

                if (printDialog.ShowDialog() == true)
                {
                    // set the print ticket for the document sequence and write it to the printer.
                    DocumentPaginator paginator = this.documentViewer1.Document.DocumentPaginator;

                    if (printDialog.PageRangeSelection == PageRangeSelection.UserPages)
                    {
                        paginator = new PageRangeDocumentPaginator(
                                         this.documentViewer1.Document.DocumentPaginator,
                                         printDialog.PageRange);
                    }
                    else if (printDialog.PageRangeSelection == PageRangeSelection.CurrentPage)
                    {
                        PageRange range = new PageRange(this.documentViewer1.MasterPageNumber);
                        paginator = new PageRangeDocumentPaginator(this.documentViewer1.Document.DocumentPaginator, range);
                    }
                    printDialog.PrintDocument(paginator, "PFGA Membership Cards");
                }

                if (OnButtonClick != null)
                    OnButtonClick(this, retvals);
            }
            catch (Exception ex)
            {
                ErrorLogger.Log("Error trying to print cards", ex, true);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            CardViewerEventArgs retvals = new CardViewerEventArgs(false);
            if (OnButtonClick != null)
                OnButtonClick(this, retvals);
        }

        private void CardFront_Checked(object sender, RoutedEventArgs e)
        {
            CardPage page = new CardPage();
            this.showPage = 1;
            this.documentViewer1.Document = page.CreateFrontPage(CardData, showPending);
            this.documentViewer1.FitToWidth();
        }

        private void CardBack_Checked(object sender, RoutedEventArgs e)
        {
            CardPage page = new CardPage();
            this.showPage = 2;
            this.documentViewer1.Document = page.CreateCardBack();
            this.documentViewer1.FitToWidth();
        }

        private void CardBoth_Checked(object sender, RoutedEventArgs e)
        {
            CardPage page = new CardPage();
            this.showPage = 3;
            this.documentViewer1.Document = page.CreateTwoSided(CardData, showPending);
            this.documentViewer1.FitToWidth();
        }

        private void Pending_Checked(object sender, RoutedEventArgs e)
        {
            CardPage page = new CardPage();
            CheckBox ctl = (CheckBox)sender;
            this.showPending = ctl.IsChecked.HasValue && ctl.IsChecked.Value;
            switch (this.showPage)
            {
                case 1:
                    this.documentViewer1.Document = page.CreateFrontPage(CardData, showPending);
                    break;
                case 2:
                    this.documentViewer1.Document = page.CreateCardBack();
                    break;
                case 3:
                    this.documentViewer1.Document = page.CreateTwoSided(CardData, showPending);
                    break;
                default:
                    this.documentViewer1.Document = page.CreateFrontPage(CardData, showPending);
                    break;
            }
            this.documentViewer1.FitToWidth();
        }

    }

    public class CardViewerEventArgs : EventArgs
    {
        private bool _IsOK;

        public CardViewerEventArgs(bool result)
        {
            _IsOK = result;
        }

        public bool IsOK
        {
            get { return _IsOK; }
            set { _IsOK = value; }
        }
    }
}
