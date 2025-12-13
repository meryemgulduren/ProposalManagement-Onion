using MediatR;
using SO.Application.Abstractions.Services.AccountModule;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SO.Application.Features.Queries.AccountModule.ContactPerson.GetAllContactPerson
{
    public class GetAllContactPersonQueryHandler : IRequestHandler<GetAllContactPersonQueryRequest, GetAllContactPersonQueryResponse>
    {
        private readonly IContactPersonService _contactPersonService;

        public GetAllContactPersonQueryHandler(IContactPersonService contactPersonService)
        {
            _contactPersonService = contactPersonService;
        }

        public async Task<GetAllContactPersonQueryResponse> Handle(GetAllContactPersonQueryRequest request, CancellationToken cancellationToken)
        {
            var allContactPersons = await _contactPersonService.GetAllContactPersonsAsync();

            // Admin ise tüm kontakt kişileri göster
            if (request.IsAdmin)
            {
                return new() { Result = allContactPersons };
            }

            // User ise sadece kendi oluşturduğu kontakt kişileri göster
            if (!string.IsNullOrEmpty(request.CurrentUserId))
            {
                var filteredContactPersons = allContactPersons?.Where(cp =>
                    cp.CreatedById == request.CurrentUserId).ToList();
                return new() { Result = filteredContactPersons ?? new List<SO.Application.DTOs.AccountModule.ContactPerson.ListContactPerson>() };
            }

            // Kullanıcı ID yoksa boş liste döndür
            return new() { Result = new List<SO.Application.DTOs.AccountModule.ContactPerson.ListContactPerson>() };
        }
    }
}

