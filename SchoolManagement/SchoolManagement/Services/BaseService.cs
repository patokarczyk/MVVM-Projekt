using SchoolManagement.DTO;
using SchoolManagement.Models.Contexts;

namespace SchoolManagement.Services
{
    public abstract class BaseService<ListDtoType, 
        CreateDtoType, EditDtoType>
        where ListDtoType : BaseListDto
        where CreateDtoType : class
        where EditDtoType : class
    {
        protected DatabaseContext Context { get; set; }
        public BaseService()
        {
            Context = new DatabaseContext();
        }
        public abstract ICollection<ListDtoType> GetAll();
        
        /// <summary>
        /// Zwraca id
        /// </summary>
        public abstract int Add(CreateDtoType dto);
        public abstract void Update(EditDtoType dto);
        public abstract void Delete(int id);
        public abstract CreateDtoType InitializeModel();
    }
}
