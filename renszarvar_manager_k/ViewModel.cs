using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.Input;

namespace renszarvar_manager_k
{
    internal class ViewModel : ViewModelBase
    {
        private readonly Model _model;
        private ObservableCollection<string> _reindeerList;
        public ObservableCollection<string> ReindeerList
        {
            get { return _reindeerList; }
            set { _reindeerList = value; OnPropertyChanged(nameof(ReindeerList));ClearCommad.NotifyCanExecuteChanged(); }
        }
        public ViewModel(Model model)
        {
            _model = model;
            _reindeerList = new ObservableCollection<string>(_model.LoadReindeer());
            AddCommand = new RelayCommand(Add);
            DeleteCommand = new RelayCommand(Delete, CanDelete);
            ClearCommad = new RelayCommand(Clear, CanClear);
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
            if(!string.IsNullOrWhiteSpace(NewItem) && !_reindeerList.Any(x =>x.ToLower() == _newItem.ToLower())) 
            {
                _reindeerList.Add(_newItem.Trim());
                NewItem = "";
                _model.SaveReindeer(_reindeerList.ToList());
                ClearCommad.NotifyCanExecuteChanged();
            }
        }

        private string _selectedItem;
        public string SelectedItem
        {
            get { return _selectedItem; }
            set
            {
                _selectedItem = value; OnPropertyChanged(nameof(SelectedItem));
                DeleteCommand?.NotifyCanExecuteChanged();
            }
        }
        public RelayCommand DeleteCommand { get; private set; }
        public void Delete()
        {
            if(_selectedItem is not null)
            {
                _reindeerList.Remove(_selectedItem);
                ClearCommad.NotifyCanExecuteChanged();
                _model.SaveReindeer(_reindeerList.ToList());
            }
        }
        private bool CanDelete()
        {
            return _selectedItem is not null;
        }
        public RelayCommand ClearCommad {  get; private set; }
        public void Clear()
        {
            MessageBoxResult messageBox = MessageBox.Show("biztos törlöd", "minden törlése", MessageBoxButton.OK);
            if (messageBox == MessageBoxResult.OK)
            {
                if (_reindeerList.Count() != 0)
                {
                    _reindeerList.Clear();
                    _selectedItem = null;
                    _newItem = "";
                    _model.SaveReindeer(_reindeerList.ToList());
                    ClearCommad.NotifyCanExecuteChanged();
                }
            }
        }
        private bool CanClear()
        {
            return _reindeerList.Count() > 0;
        }
    }
}
