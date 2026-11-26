using Microsoft.AspNetCore.Mvc;
using MvcMonolithic.ApplicationServices.Dtos.PersonDtos;
using MvcMonolithic.ApplicationServices.Services.Contracts;

namespace MvcMonolithic.Controllers
{
    public class PersonController : Controller
    {
        #region Private Feilds
        private readonly IPersonApplicationService _personApplicationService;
        #endregion

        #region Constructor
        public PersonController(IPersonApplicationService personApplicationService)
        {
            _personApplicationService = personApplicationService;
        }
        #endregion

        #region [-Create-]

        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePersonDto personDto)
        {
            if (!ModelState.IsValid)
                return View(personDto);

            await _personApplicationService.Create(personDto);

            return RedirectToAction("Index");
        }
        #endregion

        #region Get
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        #endregion

        #endregion

        #region [-Get-]

        #region Detail
        [HttpGet]
        public async Task<IActionResult> Details(PersonIdDto personIdDto)
        {
            try
            {
                var result = await _personApplicationService.GetById(personIdDto.Id);
                return View(result);
            }
            catch (KeyNotFoundException) { return NotFound(); }
        }
        #endregion

        #region Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var result = await _personApplicationService.GetAll();
            return View(result);
        }
        #endregion

        #endregion

        #region [-Update-] 

        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdatePersonDto personDto)
        {
            if (!ModelState.IsValid)
                return View(personDto);

            try
            {
                await _personApplicationService.Update(personDto);
                return RedirectToAction("Index");
            }
            catch (KeyNotFoundException) { return NotFound(); }
        }
        #endregion

        #region Get
        [HttpGet]
        public async Task<IActionResult> Edit(PersonIdDto personIdDto)
        {
            try
            {
                var person = await _personApplicationService.GetById(personIdDto.Id);
                return View(new UpdatePersonDto
                {
                    Id = person.Id,
                    FirstName = person.FirstName,
                    LastName = person.LastName
                });
            }
            catch (KeyNotFoundException) { return NotFound(); }
        }
        #endregion

        #endregion

        #region [-Delete-]

        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(DeletePersonDto deletePersonDto)
        {
            try
            {
                await _personApplicationService.Delete(deletePersonDto);
                return RedirectToAction("Index");
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
        #endregion

        #region Get
        [HttpGet]
        public async Task<IActionResult> Delete(PersonIdDto personIdDto)
        {
            try
            {
                var result = await _personApplicationService.GetById(personIdDto.Id);
                return View(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
        #endregion

        #endregion
    }
}