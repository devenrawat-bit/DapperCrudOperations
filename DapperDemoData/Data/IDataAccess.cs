namespace DapperDemoData.Data
{
    public interface IDataAccess
    {
       public Task<IEnumerable<T>> GetData<T, P>(string query, P parameters, string connectionId = "DevenDB");
        //this is done so that the getdata that is returning a collection of type t can take any type of parameters

        public Task SaveData<P>(string query, P parameters, string connectionId = "DevenDB");
        //this is not returning anything so the return type is task only
    }
}