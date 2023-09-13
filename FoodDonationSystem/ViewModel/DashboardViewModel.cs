using FoodDonationSystem.Model;
using FoodDonationSystem.Model.SubModels;
using FoodDonationSystem.Repositories;
using FoodDonationSystem.ViewModel;
using System;
using System.Windows.Controls;
using LiveCharts;
using LiveCharts.Wpf;
using System.Collections.ObjectModel;

namespace FoodDonationSystem.ViewModel
{
    public class DashboardViewModel: BaseViewModel
    {
        private GeneralRepository generalRepository;


        // Pie Chart
        private ChartValues<double> _donors;
        public ChartValues<double> Donors
        {
            get => _donors;
            set
            {
                _donors = value;
                OnPropertyChanged(nameof(Donors));
            }
        }

        private ChartValues<double> _needies;
        public ChartValues<double> Needies
        {
            get => _needies;
            set
            {
                _needies = value;
                OnPropertyChanged(nameof(Needies));
            }
        }

        private ChartValues<double> _stores;
        public ChartValues<double> Stores
        {
            get => _stores;
            set
            {
                _stores = value;
                OnPropertyChanged(nameof(Stores));
            }
        }

        public Func<ChartPoint, string> PointLabel { get; set; }

        // Row Chart
        private SeriesCollection _seriesCollection;
        public SeriesCollection SeriesCollection
        {
            get => _seriesCollection;
            set
            {
                _seriesCollection = value;
                OnPropertyChanged(nameof(SeriesCollection));
            }
        }

        private Func<double, string> _formatter;
        public Func<double, string> Formatter
        {
            get => _formatter;
            set
            {
                _formatter = value;
                OnPropertyChanged(nameof(Formatter));
            }
        }

        private ObservableCollection<string> _labels;
        public ObservableCollection<string> Labels
        {
            get => _labels;
            set
            {
                _labels = value;
                OnPropertyChanged(nameof(Labels));
            }
        }

        //Guage Chart
        private int _guageValue;
        public int GaugeValue
        {
            get => _guageValue; 
            set
            {
                _guageValue = value;
                OnPropertyChanged(nameof(GaugeValue));
            }
        }

        // Cards
        private int _cardDonors;
        public int CardDonors
        {
            get => _cardDonors;
            set
            {
                _cardDonors = value;
                OnPropertyChanged(nameof(CardDonors));
            }
        }

        private int _cardNeedies;
        public int CardNeedies
        {
            get => _cardNeedies;
            set
            {
                _cardNeedies = value;
                OnPropertyChanged(nameof(CardNeedies));
            }
        }

        private int _cardStores;
        public int CardStores
        {
            get => _cardStores;
            set
            {
                _cardStores = value;
                OnPropertyChanged(nameof(CardStores));
            }
        }



        public DashboardViewModel() 
        {
            PointLabel = chartPoint => string.Format("{0} ({1:P})", chartPoint.Y, chartPoint.Participation);
            generalRepository = new GeneralRepository();

            // Pie Char
            Donors = new ChartValues<double> { generalRepository.GetDonors() };
            Needies = new ChartValues<double> { generalRepository.GetNeedies() };
            Stores = new ChartValues<double> {generalRepository.GetStores() };

            //Guage Chart
            GaugeValue = (int)generalRepository.GetRemainingCapacityofStoreage();
            
            //Row Chart
            RowChartUpdate();  
            
            //Cards
            CardDonors = generalRepository.GetDonors();
            CardNeedies = generalRepository.GetNeedies();
            CardStores = generalRepository.GetStores(); 
        }

        private void RowChartUpdate()
        {
            SeriesCollection = new SeriesCollection
            {
                new RowSeries
                {
                    Title = "Donors|Needies|Stores",
                    Values = new ChartValues<double> { generalRepository.GetDonors(), generalRepository.GetNeedies(), generalRepository.GetStores() }
                }
            };

            //adding series will update and animate the chart automatically
            SeriesCollection.Add(new RowSeries
            {
                Title = "Donations|Receivers|Storeage",
                Values = new ChartValues<double> { generalRepository.GetDonorsDonations(), generalRepository.GetNeedyReceived(), generalRepository.GetStoreStoreage() }
            });

            Labels = new ObservableCollection<string> { "Donors", "Needies", "Stores" };
            Formatter = value => value.ToString("N");
        }
    }
}
