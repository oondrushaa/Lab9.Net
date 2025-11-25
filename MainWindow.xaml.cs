using System;
using System.Windows;

namespace Lab9.Net
{
    public partial class MainWindow : Window, ILogger
    {
        private StockExchange _exchange;
        private OilCompany _oil;
        private InsuranceCompany _ins;
        private TradingBot _bot;

        private bool _marketClosed = false;
        private decimal _lastPrice = 100m;

        public MainWindow()
        {
            InitializeComponent();

            _oil = new OilCompany("MegaOil", this);
            _ins = new InsuranceCompany("SafeIns", this);
            _bot = new TradingBot("AlphaBot", this);

            _exchange = new StockExchange(100m);

            var multicast = PriceActionAggregator.BuildAggregator(_oil, _ins, _bot);

            // Об'єднаний делегат: спершу лог, потім підписники
            _exchange.PriceChanged += (price) =>
            {
                // --- Зміна ціни першою ---
                Log($"--- Зміна ціни: {price} ---");
                UpdatePriceUI(price);

                // --- Виклик підписників ---
                multicast(price);
            };

            _exchange.MarketClosed += OnMarketClosed;

            BtnTick.Click += BtnTick_Click;
            BtnClose.Click += BtnClose_Click;
            BtnReport.Click += BtnReport_Click;

            StatusText.Text = "Статус: ринок відкритий";
        }

        // -------------------------
        //    ЛОГЕР (вивід у журнал)
        // -------------------------
        public void Log(string message)
        {
            LogList.Items.Add($"[{DateTime.Now:T}] {message}");
            LogList.ScrollIntoView(LogList.Items[LogList.Items.Count - 1]);
        }

        // -------------------------
        //    ОНОВЛЕННЯ ІНТЕРФЕЙСУ
        // -------------------------
        private void UpdatePriceUI(decimal newPrice)
        {
            PriceText.Text = $"{newPrice}";

            if (newPrice > _lastPrice)
                PriceText.Foreground = System.Windows.Media.Brushes.Green;
            else if (newPrice < _lastPrice)
                PriceText.Foreground = System.Windows.Media.Brushes.Red;
            else
                PriceText.Foreground = System.Windows.Media.Brushes.Black;

            _lastPrice = newPrice;
        }

        // -------------------------
        //       КНОПКА TICK
        // -------------------------
        private void BtnTick_Click(object sender, RoutedEventArgs e)
        {
            if (_marketClosed) return;

            _exchange.RandomPriceTick();
        }

        // -------------------------
        //      ЗАКРИТТЯ РИНКУ
        // -------------------------
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            if (_marketClosed) return;

            _marketClosed = true;
            _exchange.CloseMarket();

            StatusText.Text = "Статус: ринок закритий";
        }

        private void OnMarketClosed(object sender, EventArgs e)
        {
            Log("Ринок закрито.");

            BtnTick.IsEnabled = false;
            BtnClose.IsEnabled = false;

            string report =
                _oil.GetReport() + "\n" +
                _ins.GetReport() + "\n" +
                _bot.GetReport();

            MessageBox.Show(report, "Фінальний звіт");
        }

        // -------------------------
        //     ПРОМІЖНИЙ ЗВІТ
        // -------------------------
        private void BtnReport_Click(object sender, RoutedEventArgs e)
        {
            string report =
                _oil.GetReport() + "\n" +
                _ins.GetReport() + "\n" +
                _bot.GetReport();

            MessageBox.Show(report, "Проміжний звіт");
        }
    }
}
