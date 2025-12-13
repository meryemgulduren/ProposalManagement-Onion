using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using SO.Application.Abstractions.Services;
using SO.Domain.Entities.Identity;
using SO.Application.Features.Commands.AccountModule.ContactPerson.CreateContactPerson;
using SO.Application.Features.Commands.AccountModule.ContactPerson.UpdateContactPerson;
using SO.Application.Features.Commands.AccountModule.ContactPerson.DeleteContactPerson;
using SO.Application.Features.Queries.AccountModule.ContactPerson.GetAllContactPerson;
using SO.Application.Features.Queries.AccountModule.ContactPerson.GetByAccountIdContactPerson;
using SO.Application.Features.Queries.AccountModule.ContactPerson.GetByIdContactPerson;
using System;
using System.Linq;
using System.Threading.Tasks;
using SO.Web.Authorization;

namespace SO.Web.Controllers
{
    public class ContactPersonsController : Controller
    {
        private readonly IMediator _mediator;
        private readonly UserManager<AppUser> _userManager;
        private readonly IAuthorizationService _authorizationService;

        public ContactPersonsController(
            IMediator mediator,
            UserManager<AppUser> userManager,
            IAuthorizationService authorizationService)
        {
            _mediator = mediator;
            _userManager = userManager;
            _authorizationService = authorizationService;
        }

        // AJAX GetByAccountId endpoint
        [HttpGet]
        [RequirePermission(Permission.Accounts_Manage)]
        public async Task<IActionResult> GetByAccountId(string accountId)
        {
            if (string.IsNullOrEmpty(accountId))
                return BadRequest("AccountId is required");

            var response = await _mediator.Send(new GetByAccountIdContactPersonQueryRequest 
            { 
                AccountId = Guid.Parse(accountId) 
            });
            
            var contactPersons = response.Result as System.Collections.Generic.List<SO.Application.DTOs.AccountModule.ContactPerson.ListContactPerson>;
            
            if (contactPersons == null)
                return Json(new System.Collections.Generic.List<object>());

            var result = contactPersons.Select(cp => new
            {
                id = cp.Id,
                accountId = cp.AccountId,
                accountName = cp.AccountName,
                addressId = cp.AddressId,
                addressName = cp.AddressName,
                name = cp.Name,
                phone = cp.Phone,
                email = cp.Email,
                title = cp.Title,
                isActive = cp.IsActive
            }).ToList();

            return Json(result);
        }

        // AJAX GetById endpoint
        [HttpGet]
        [RequirePermission(Permission.Accounts_Manage)]
        public async Task<IActionResult> GetById(string id)
        {
            var response = await _mediator.Send(new GetByIdContactPersonQueryRequest { Id = id });
            if (response.Result == null)
                return NotFound();

            var contactPerson = response.Result as SO.Application.DTOs.AccountModule.ContactPerson.SingleContactPerson;
            var result = new
            {
                id = contactPerson.Id,
                accountId = contactPerson.AccountId,
                accountName = contactPerson.AccountName,
                addressId = contactPerson.AddressId,
                addressName = contactPerson.AddressName,
                addressLine1 = contactPerson.AddressLine1,
                name = contactPerson.Name,
                phone = contactPerson.Phone,
                email = contactPerson.Email,
                title = contactPerson.Title,
                isActive = contactPerson.IsActive,
                createdDate = contactPerson.CreatedDate
            };

            return Json(result);
        }

        // AJAX Create endpoint
        [HttpPost]
        [RequirePermission(Permission.Accounts_Create)]
        public async Task<IActionResult> Create([FromBody] CreateContactPersonCommandRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = "Invalid data", errors = errors });
            }
            
            await _mediator.Send(request);
            return Json(new { success = true, message = "Contact person created successfully" });
        }

        // AJAX Update endpoint
        [HttpPost]
        [RequirePermission(Permission.Accounts_Edit)]
        public async Task<IActionResult> Update([FromBody] UpdateContactPersonCommandRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = "Invalid data", errors = errors });
            }
            
            await _mediator.Send(request);
            return Json(new { success = true, message = "Contact person updated successfully" });
        }

        // AJAX Delete endpoint
        [HttpPost]
        [RequirePermission(Permission.Accounts_Delete)]
        public async Task<IActionResult> Delete([FromForm] string id)
        {
            await _mediator.Send(new DeleteContactPersonCommandRequest { Id = id });
            return Json(new { success = true, message = "Contact person deleted successfully" });
        }
    }
}

