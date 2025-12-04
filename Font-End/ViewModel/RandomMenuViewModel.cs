using Font_End.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Font_End.ViewModel
{
    public class RandomMenuViewModel:BaseViewModel
    {
        private readonly ApiService _api = new ApiService();

        private ObservableCollection<MenuItem> _Items;
        public ObservableCollection<MenuItem> Items { get=>_Items; set { _Items = value;OnPropertyChanged(); } }

        private int _Count;
        public int Count
        {
            get => _Count;
            set { _Count = value; OnPropertyChanged(); }
        }

        public ICommand LoadRandomCommand { get; set; }

        public RandomMenuViewModel()
        {
            Items=new ObservableCollection<MenuItem>();
            LoadRandomCommand = new RelayCommand<Window>((p)=>true,async(p)=>await LoadRandom());
        }

        private async Task LoadRandom()
        {
            try
            {
                var list = await _api.GetRandomMenuItems(Count);
                Items.Clear();
                foreach (var it in list)
                {
                    Items.Add(it);
                }
            }
            catch (Exception ex)
            {
                // log or show message (Dispatcher if needed)
            }
        }
    }
}
