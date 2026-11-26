using Microsoft.EntityFrameworkCore;
using MvcMonolithic.Models.DomainModels.PersonAggregate;
using MvcMonolithic.Models.Services.Contracts;

namespace MvcMonolithic.Models.Services.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        #region Private Fields
        private readonly ApplicationDbContext _context;
        #endregion

        #region Constructor
        public PersonRepository(ApplicationDbContext applicationDbContext)
        {
            _context = applicationDbContext;
        }
        #endregion

        #region implementation of IPersonRepository

        #region Insert()
        public async Task Insert(Person person)
        {
            _context.Add(person);
            await _context.SaveChangesAsync();
        }
        #endregion

        #region SelectAll()
        public async Task<IEnumerable<Person>> SelectAll()
        {
            return await _context.Persons.ToListAsync();
        }
        #endregion

        #region SelectById()
        public async Task<Person?> SelectById(Guid id)
        {
            return await _context.Persons.FindAsync(id);
        }
        #endregion

        #region Delete()
        public async Task Delete(Person person)
        {
            _context.Remove(person);
            await _context.SaveChangesAsync();
        }
        #endregion

        #region Update()
        public async Task Update(Person person)
        {
            _context.Update(person);
            await _context.SaveChangesAsync();
        }
        #endregion
        
        #endregion
    }
}

