using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace NetworkAnalyzer
{
    public partial class MainWindow : Window
    {
        private List<NetworkInterface> interfaces = new List<NetworkInterface>();
        private List<string> history = new List<string>();

        public MainWindow()
        {
            InitializeComponent();
            LoadInterfaces();
        }

        private void LoadInterfaces()
        {
            interfaces.Clear();
            InterfacesList.Items.Clear();

            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                interfaces.Add(ni);
                InterfacesList.Items.Add(ni.Name);
            }
        }

        private void InterfacesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InterfacesList.SelectedIndex < 0) return;

            var ni = interfaces[InterfacesList.SelectedIndex];
            var ipProps = ni.GetIPProperties();

            string info = $"Имя: {ni.Name}\n" +
                          $"Описание: {ni.Description}\n" +
                          $"Тип: {ni.NetworkInterfaceType}\n" +
                          $"Скорость: {ni.Speed}\n" +
                          $"MAC: {ni.GetPhysicalAddress()}\n" +
                          $"Статус: {ni.OperationalStatus}\n\n";

            foreach (var addr in ipProps.UnicastAddresses)
            {
                if (addr.Address.AddressFamily == AddressFamily.InterNetwork)
                {
                    info += $"IP: {addr.Address}\n";
                    info += $"Маска: {addr.IPv4Mask}\n\n";
                }
            }

            InfoBox.Text = info;
        }

        private async void AnalyzeUrl_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Uri uri = new Uri(UrlInput.Text);
                history.Add(uri.ToString());

                HistoryList.Items.Add(uri.ToString());

                string result = $"Схема: {uri.Scheme}\n" +
                                $"Хост: {uri.Host}\n" +
                                $"Порт: {uri.Port}\n" +
                                $"Путь: {uri.AbsolutePath}\n" +
                                $"Параметры: {uri.Query}\n" +
                                $"Фрагмент: {uri.Fragment}\n\n";

                var host = Dns.GetHostEntry(uri.Host);
                result += "DNS:\n";

                foreach (var ip in host.AddressList)
                {
                    result += $"{ip}\n";
                }

                InfoBox.Text = result;
            }
            catch
            {
                InfoBox.Text = "❌ Неверный URL";
            }
        }

        private async void Ping_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Uri uri = new Uri(UrlInput.Text);

                Ping ping = new Ping();
                var reply = await ping.SendPingAsync(uri.Host);

                if (reply.Status == IPStatus.Success)
                {
                    InfoBox.Text += $"\n\nPing: {reply.RoundtripTime} ms";
                }
                else
                {
                    InfoBox.Text += "\n\nPing failed";
                }
            }
            catch
            {
                InfoBox.Text = "Ошибка Ping";
            }
        }

        private void SaveToFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string path = "result.txt";

                File.WriteAllText(path, InfoBox.Text);

                MessageBox.Show("Сохранено в result.txt");
            }
            catch
            {
                MessageBox.Show("Ошибка сохранения");
            }
        }
    }
}