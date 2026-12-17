using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace mikulas_pimp_simulator
{
    internal class ViewModel : ViewModelBase
    {
        private readonly Model _model;
        private ObservableCollection<string> _reindeerList;
        public ObservableCollection<string> Reindeerlist
        {
            get { return _reindeerList; }
            set { _reindeerList = value; OnPropertyChanged(nameof(Reindeerlist));  ClearCommand.NotifyCanExecuteChanged(); }
        }

        public ViewModel(Model model)
        {
            _model = model;
            _reindeerList = new ObservableCollection<string>(_model.LoadReindeers());
            AddCommand = new RelayCommand(Add);
            DeleteCommand = new RelayCommand(Delet, CanDelet);
            ClearCommand = new RelayCommand(Clear, CanClear);
            
        }
        private string _newItem;
        public string NewItem
        {
            get { return _newItem; }
            set { _newItem = value; OnPropertyChanged(nameof(NewItem)); }
        }
        public RelayCommand AddCommand { get; private set; }
        private void Add()
        {
            if (!string.IsNullOrWhiteSpace(_newItem) && !_reindeerList.Any(x => x.ToLower() == _newItem.ToLower()))
            {
                _reindeerList.Add(_newItem.Trim());
                NewItem = string.Empty;
                _model.SaveReindeeers(_reindeerList.ToList());
                ClearCommand.NotifyCanExecuteChanged();
            }
        }
        private string _selectedItem;
        public string SelectedItem
        {
            get { return _selectedItem; }
            set
            {
                _selectedItem = value;
                OnPropertyChanged(nameof(SelectedItem));
                DeleteCommand?.NotifyCanExecuteChanged();
            }
        }

        public  RelayCommand DeleteCommand { get; private set; }
        public void Delet()
        {
            if(SelectedItem is not null)
            {
                _reindeerList.Remove(_selectedItem);
                SelectedItem = null;
                _model.SaveReindeeers(_reindeerList.ToList());
            }
        }
        private bool CanDelet()
        {
            return _selectedItem is not null;
        }
        public RelayCommand ClearCommand { get; private set; }
        public void Clear()
        {
            MessageBoxResult messageBox = MessageBox.Show("Biztod Törlöd?", "minden Törlés!", MessageBoxButton.OK);
            if (messageBox == MessageBoxResult.OK)
            {


                if (_reindeerList.Count() != 0)
                {
                    _reindeerList.Clear();
                    _selectedItem = null;
                    _newItem = "";
                    _model.SaveReindeeers(_reindeerList.ToList());
                }
            }
            
        }
        public bool CanClear()
        {
            return _reindeerList.Count() > 0;
        }


    }
}
