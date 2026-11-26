using MvcMonolithic.ApplicationServices.Dtos.PersonDtos;
using MvcMonolithic.ApplicationServices.Services.Contracts;
using MvcMonolithic.Models.DomainModels.PersonAggregate;
using MvcMonolithic.Models.Services.Contracts;

namespace MvcMonolithic.ApplicationServices.Services
{
    public class PersonApplicationService : IPersonApplicationService
    {
        #region Private Feilds
        private readonly IPersonRepository _personRepository;
        #endregion

        #region Constructor
        public PersonApplicationService(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }
        #endregion

        #region Implemention of IPersonApplicationService

        #region Create()
        public async Task Create(CreatePersonDto postPersonDto)
        {
            var person = new Person(postPersonDto.FirstName, postPersonDto.LastName);

            await _personRepository.Insert(person);
        }
        #endregion
               
        #region GetAll()
        public async Task<IEnumerable<GetPersonDto>> GetAll()
        {
            var personList = await _personRepository.SelectAll();

            var PersonDtoList = new List<GetPersonDto>();

            foreach(var person in personList)
            {
                var PersonDto = new GetPersonDto()
                {
                    Id = person.Id,
                    FirstName = person.FirstName,
                    LastName = person.LastName
                };
                PersonDtoList.Add(PersonDto);
            }

            return PersonDtoList;
        }
        #endregion

        #region GetById()
        public async Task<GetPersonByIdDto> GetById(Guid id)
        {
            var person = await _personRepository.SelectById(id);

            if (person is null)
                throw new KeyNotFoundException("Person not found.");

            var personDto = new GetPersonByIdDto()
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName
            };
                        
            return personDto;
        }
        #endregion

        #region Delete()
        public async Task Delete(DeletePersonDto deletePersonDto)
        {
            var person = await _personRepository.SelectById(deletePersonDto.Id);

            if (person == null)
                throw new KeyNotFoundException("Person not found.");

            await _personRepository.Delete(person);
        }
        #endregion

        #region Update()
        public async Task Update(UpdatePersonDto personDto)
        {
            var person = await _personRepository.SelectById(personDto.Id);

            if (person is null)
                throw new KeyNotFoundException("Person not found.");

            person.UpdatePerson(personDto.FirstName, personDto.LastName);

            await _personRepository.Update(person);
        }
        #endregion

        #endregion
    }
}   