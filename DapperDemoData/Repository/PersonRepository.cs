using DapperDemoData.Data;
using DapperDemoData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperDemoData.Repository
{
    public class PersonRepository : IPersonRepository
    {
        private readonly IDataAccess _db;
        public PersonRepository(IDataAccess db)
        {
            _db = db;
        }
        /// <summary>
        /// add new person
        /// </summary>
        /// <param name="person"></param>
        /// <returns></returns>
        public async Task<bool> AddPerson(Person person)
        {
            try
            {
                string query = "INSERT INTO dbo.Person (Name,Email) VALUES (@Name,@Email)";
                 await _db.SaveData(query, new { Name = person.Name, Email = person.Email });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// Delete person by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DeletePerson(int id)
        {
            try
            {
                string query = "DELETE FROM dbo.Person WHERE Id=@Id";
                await _db.SaveData(query, new { Id = id });
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// get all people
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<IEnumerable<Person>> GetPeople()
        {
            try
            {
                string query="select * from dbo.Person";
               var persons= await _db.GetData<Person,dynamic>(query,new { });
                return persons;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Get People by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Person> GetPersonById(int id)
        {
                string query = "SELECT Id, Name, Email FROM dbo.Person WHERE Id=@Id";
                IEnumerable<Person> result = await _db.GetData<Person, dynamic>(query, new { Id = id });
                return result.FirstOrDefault();
        }

        /// <summary>
        /// Update person details
        /// </summary>
        /// <param name="person"></param>
        /// <returns></returns>
        public async Task<bool> UpdatePerson(Person person)
        {
            try
            {
                string query = "UPDATE dbo.Person SET Name=@Name, Email=@Email WHERE Id=@Id";
                await _db.SaveData(query, person);
                return true;
            }
            catch (Exception ex)
            {
                return false;
                
            }
        }
    }
}
