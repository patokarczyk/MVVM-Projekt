using SchoolManagement.DTO;
using SchoolManagement.Helpers;
using SchoolManagement.Services;
using System.ComponentModel;
using System.Windows.Input;

namespace SchoolManagement.ViewModels
{
    public abstract class BaseAddViewModel<ListDtoType, CreateDtoType, EditDtoType> : WorkspaceViewModel, IDataErrorInfo
        where ListDtoType : BaseListDto
        where CreateDtoType : class
        where EditDtoType : class
    {
        protected BaseService<ListDtoType, CreateDtoType, EditDtoType> _service;
        public CreateDtoType Model { get; }
        public ICommand AddCommand { get; set; }

        public string Error => string.Empty;

        public string this[string columnName] => ValidateProperty(columnName);

        abstract public string ValidateProperty(string propertyName);

        public BaseAddViewModel()
        {
            _service = GetService();
            AddCommand = new BaseCommand(() => HandleAdd());
            Model = _service.InitializeModel();
        }
        protected abstract BaseService<ListDtoType, CreateDtoType, EditDtoType> GetService();
        protected virtual void HandleAdd() 
        {
            _service.Add(Model);
            OnRequestClose();
        }
    }
}
