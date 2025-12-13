using SO.Application.DTOs.AccountModule.ContactPerson;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SO.Application.Abstractions.Services.AccountModule
{
    public interface IContactPersonService
    {
        Task<List<ListContactPerson>> GetAllContactPersonsAsync();
        Task<SingleContactPerson?> GetContactPersonByIdAsync(string id);
        Task<List<ListContactPerson>> GetContactPersonsByAccountIdAsync(string accountId);
        Task CreateContactPersonAsync(CreateContactPerson createContactPerson);
        Task UpdateContactPersonAsync(UpdateContactPerson updateContactPerson);
        Task DeleteContactPersonAsync(string id);
    }
}

