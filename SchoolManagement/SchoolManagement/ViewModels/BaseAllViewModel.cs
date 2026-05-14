using SchoolManagement.DTO;
using SchoolManagement.Helpers;
using SchoolManagement.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SchoolManagement.ViewModels;

public abstract class BaseAllViewModel<ListDtoType, CreateDtoType, EditDtoType> : WorkspaceViewModel
    where ListDtoType : BaseListDto
    where CreateDtoType : class 
    where EditDtoType : class
{
    protected BaseService<ListDtoType, CreateDtoType, EditDtoType> _service;
    public ObservableCollection<ListDtoType> Models { get; }

    private ListDtoType? _SelectedModel;
    public ListDtoType? SelectedModel
    {
        get => _SelectedModel;
        set
        {
            _SelectedModel = value; HandleClick();
        }
    }

    public ICommand HandleSelectionCommand { get; set; }
    public ICommand AddCommand { get; set; }
    public ICommand DeleteCommand { get; set; }
    public ICommand RefreshCommand { get; set; }
    
    protected BaseAllViewModel() 
    {
        _service = GetService();
        Models = new ObservableCollection<ListDtoType>();
        HandleRefresh();

        HandleSelectionCommand = new BaseCommand(() => HandleClick());
        AddCommand = new BaseCommand(() => HandleAdd());
        DeleteCommand = new BaseCommand(() => HandleDelete());
        RefreshCommand = new BaseCommand(() => HandleRefresh());
    }
    
    protected abstract void HandleClick();
    protected abstract void HandleAdd();
    protected virtual void HandleDelete()
    {
        if (SelectedModel is not null)
            _service.Delete(SelectedModel.Id);
    }
    protected abstract void HandleRefresh();
    protected abstract BaseService<ListDtoType, CreateDtoType, EditDtoType> GetService();

    private string? _SearchText;
    public string? SearchText
    {
        get => _SearchText;
        set
        {
            if (_SearchText != value)
            {
                _SearchText = value;
                OnPropertyChanged(() => SearchText);
                HandleRefresh();
            }
        }
    }
}
