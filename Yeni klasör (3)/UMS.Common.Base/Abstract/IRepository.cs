namespace UMS.Common.Base.Abstract
{
    public interface IRepository<T> : IInitializable
        where T : class
    {
        //private readonly IFinrixContext context; // { get; set; }
        //Task<IEnumerable<T>> GetAll();

        //Task<bool> AddOrUpdate(T Entity);
    }

}
