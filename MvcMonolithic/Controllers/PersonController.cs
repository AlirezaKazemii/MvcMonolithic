using Microsoft.AspNetCore.Mvc;
using MvcMonolithic.ApplicationServices.Dtos.PersonDtos;
using MvcMonolithic.ApplicationServices.Services.Contracts;

namespace MvcMonolithic.Controllers
{
    public class PersonController : Controller
    {
        #region Private Fields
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

        #region Details
        [HttpGet]
        public async Task<IActionResult> Details(PersonIdDto personIdDto)
        {
            var result = await _personApplicationService.GetById(personIdDto.Id);
            return View(result);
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

            await _personApplicationService.Update(personDto);
            return RedirectToAction("Index");
        }
        #endregion

        #region Get
        [HttpGet]
        public async Task<IActionResult> Edit(PersonIdDto personIdDto)
        {
            var result = await _personApplicationService.GetById(personIdDto.Id);

            var model = new UpdatePersonDto
            {
                Id = result.Id,
                FirstName = result.FirstName,
                LastName = result.LastName
            };

            return View(model);
        }
        #endregion

        #endregion

        #region [-Delete-]

        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(DeletePersonDto deletePersonDto)
        {
            await _personApplicationService.Delete(deletePersonDto);
            return RedirectToAction("Index");
        }
        #endregion

        #region Get
        [HttpGet]
        public async Task<IActionResult> Delete(PersonIdDto personIdDto)
        {
            var result = await _personApplicationService.GetById(personIdDto.Id);
            return View(result);
        }
        #endregion

        #endregion
    }
}
