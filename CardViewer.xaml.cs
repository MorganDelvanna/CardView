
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
            string printStage = "starting";
            string printerName = "unknown";

            try { 
                ErrorLogger.Log("Card print requested.", null, false);

                // get a print dialog, defaulted to default printer and default printer's preferences.
                printStage = "getting the default printer";
                PrintDialog printDialog = new PrintDialog();
                printDialog.PrintQueue = LocalPrintServer.GetDefaultPrintQueue();
                if (printDialog.PrintQueue == null)
                {
                    throw new InvalidOperationException("No default printer was available.");
                }

                printerName = printDialog.PrintQueue.Name;
                ErrorLogger.Log(String.Format("Default printer selected: {0}; offline: {1}; print ticket: {2}.",
                    printerName, printDialog.PrintQueue.IsOffline, printDialog.PrintQueue.DefaultPrintTicket), null, false);
                printDialog.PrintTicket = printDialog.PrintQueue.DefaultPrintTicket;
                printDialog.UserPageRangeEnabled = true;
                printDialog.CurrentPageEnabled = true;
                printDialog.PrintTicket.PageOrientation = PageOrientation.Landscape;

                printStage = "showing the print dialog";
                if (printDialog.ShowDialog() == true)
                {
                    ErrorLogger.Log(String.Format("Print dialog confirmed for printer {0}. Page range selection: {1}.",
                        printerName, printDialog.PageRangeSelection), null, false);

                    // set the print ticket for the document sequence and write it to the printer.
                    printStage = "creating the document paginator";
                    DocumentPaginator paginator = this.documentViewer1.Document.DocumentPaginator;

                    if (printDialog.PageRangeSelection == PageRangeSelection.UserPages)
                    {
                        ErrorLogger.Log(String.Format("Printing user page range {0}-{1}.",
                            printDialog.PageRange.PageFrom, printDialog.PageRange.PageTo), null, false);
                        paginator = new PageRangeDocumentPaginator(
                                         this.documentViewer1.Document.DocumentPaginator,
                                         printDialog.PageRange);
                    }
                    else if (printDialog.PageRangeSelection == PageRangeSelection.CurrentPage)
                    {
                        PageRange range = new PageRange(this.documentViewer1.MasterPageNumber);
                        ErrorLogger.Log(String.Format("Printing current page {0}.",
                            this.documentViewer1.MasterPageNumber), null, false);
                        paginator = new PageRangeDocumentPaginator(this.documentViewer1.Document.DocumentPaginator, range);
                    }

                    printStage = "sending the document to the printer";
                    printDialog.PrintDocument(paginator, "PFGA Membership Cards");
                    ErrorLogger.Log(String.Format("Card print submitted successfully to printer {0}.", printerName), null, false);
                }
                else
                {
                    ErrorLogger.Log(String.Format("Card print canceled from the print dialog for printer {0}.",
                        printerName), null, false);
                }

                if (OnButtonClick != null)
                    OnButtonClick(this, retvals);
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(String.Format("Error trying to print cards during {0}. Printer: {1}.",
                    printStage, printerName), ex, true);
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
