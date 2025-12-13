using SO.Application.Abstractions.Services.AccountModule;
using SO.Application.DTOs.AccountModule.ContactPerson;
using SO.Application.Repositories;
using SO.Domain.Entities.AccountModule;
using SO.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SO.Persistence.Services.AccountModule
{
    public class ContactPersonService : IContactPersonService
    {
        private readonly IReadRepository<ContactPerson> _contactPersonReadRepository;
        private readonly IWriteRepository<ContactPerson> _contactPersonWriteRepository;
        private readonly IReadRepository<Account> _accountReadRepository;
        private readonly IReadRepository<Address> _addressReadRepository;
        private readonly UserManager<AppUser> _userManager;

        public ContactPersonService(
            IReadRepository<ContactPerson> contactPersonReadRepository,
            IWriteRepository<ContactPerson> contactPersonWriteRepository,
            IReadRepository<Account> accountReadRepository,
            IReadRepository<Address> addressReadRepository,
            UserManager<AppUser> userManager)
        {
            _contactPersonReadRepository = contactPersonReadRepository;
            _contactPersonWriteRepository = contactPersonWriteRepository;
            _accountReadRepository = accountReadRepository;
            _addressReadRepository = addressReadRepository;
            _userManager = userManager;
        }

        public async Task CreateContactPersonAsync(CreateContactPerson createContactPerson)
        {
            // AddressId zorunlu ve seçilen adres gerçekten o account'a ait olmalı
            if (createContactPerson.AddressId == Guid.Empty)
            {
                throw new System.ArgumentException("AddressId zorunludur ve boş olamaz.");
            }

            // Seçilen adresin gerçekten o account'a ait olduğunu doğrula
            var address = await _addressReadRepository.GetWhere(a => a.Id == createContactPerson.AddressId && a.AccountId == createContactPerson.AccountId)
                .FirstOrDefaultAsync();
            
            if (address == null)
            {
                throw new System.ArgumentException("Seçilen adres bu müşteriye ait değil veya bulunamadı.");
            }

            await _contactPersonWriteRepository.AddAsync(new()
            {
                AccountId = createContactPerson.AccountId,
                AddressId = createContactPerson.AddressId,
                Name = createContactPerson.Name,
                Phone = createContactPerson.Phone,
                Email = createContactPerson.Email,
                Title = createContactPerson.Title,
                IsActive = createContactPerson.IsActive
            });
            await _contactPersonWriteRepository.SaveAsync();
        }

        public async Task DeleteContactPersonAsync(string id)
        {
            await _contactPersonWriteRepository.RemoveAsync(id);
            await _contactPersonWriteRepository.SaveAsync();
        }

        public async Task<SingleContactPerson?> GetContactPersonByIdAsync(string id)
        {
            var contactPerson = await _contactPersonReadRepository.Table
                .Include(cp => cp.Account)
                .Include(cp => cp.Address)
                .AsNoTracking()
                .FirstOrDefaultAsync(cp => cp.Id.ToString() == id);
            if (contactPerson == null)
                return null;

            return new SingleContactPerson
            {
                Id = contactPerson.Id.ToString(),
                AccountId = contactPerson.AccountId,
                AccountName = contactPerson.Account?.CompanyName ?? string.Empty,
                AddressId = contactPerson.AddressId,
                AddressName = contactPerson.Address?.AddressName ?? contactPerson.Address?.AddressLine1 ?? string.Empty,
                AddressLine1 = contactPerson.Address?.AddressLine1 ?? string.Empty,
                Name = contactPerson.Name,
                Phone = contactPerson.Phone,
                Email = contactPerson.Email,
                Title = contactPerson.Title,
                IsActive = contactPerson.IsActive,
                CreatedDate = contactPerson.CreatedDate
            };
        }

        public async Task<List<ListContactPerson>> GetAllContactPersonsAsync()
        {
            var contactPersons = await _contactPersonReadRepository.Table
                .Include(cp => cp.Account)
                .Include(cp => cp.Address)
                .AsNoTracking()
                .ToListAsync();
            
            var result = new List<ListContactPerson>();
            
            foreach (var contactPerson in contactPersons)
            {
                var createdBy = "Unknown";
                if (!string.IsNullOrEmpty(contactPerson.CreatedById))
                {
                    var user = await _userManager.FindByIdAsync(contactPerson.CreatedById);
                    if (user != null)
                    {
                        createdBy = user.UserName ?? user.Email ?? "Unknown";
                    }
                }
                
                result.Add(new ListContactPerson
                {
                    Id = contactPerson.Id,
                    AccountId = contactPerson.AccountId,
                    AccountName = contactPerson.Account?.CompanyName ?? string.Empty,
                    AddressId = contactPerson.AddressId,
                    AddressName = contactPerson.Address?.AddressName ?? contactPerson.Address?.AddressLine1 ?? string.Empty,
                    Name = contactPerson.Name,
                    Phone = contactPerson.Phone,
                    Email = contactPerson.Email,
                    Title = contactPerson.Title,
                    IsActive = contactPerson.IsActive,
                    CreatedDate = contactPerson.CreatedDate,
                    CreatedById = contactPerson.CreatedById,
                    CreatedBy = createdBy
                });
            }
            
            return result;
        }

        public async Task<List<ListContactPerson>> GetContactPersonsByAccountIdAsync(string accountId)
        {
            var allContactPersons = await GetAllContactPersonsAsync();
            return allContactPersons.Where(cp => cp.AccountId.ToString() == accountId || cp.AccountId.ToString().ToLower() == accountId.ToLower()).ToList();
        }

        public async Task UpdateContactPersonAsync(UpdateContactPerson updateContactPerson)
        {
            // AddressId zorunlu ve seçilen adres gerçekten o account'a ait olmalı
            if (updateContactPerson.AddressId == Guid.Empty)
            {
                throw new System.ArgumentException("AddressId zorunludur ve boş olamaz.");
            }

            // Seçilen adresin gerçekten o account'a ait olduğunu doğrula
            var address = await _addressReadRepository.GetWhere(a => a.Id == updateContactPerson.AddressId && a.AccountId == updateContactPerson.AccountId)
                .FirstOrDefaultAsync();
            
            if (address == null)
            {
                throw new System.ArgumentException("Seçilen adres bu müşteriye ait değil veya bulunamadı.");
            }

            var contactPerson = await _contactPersonReadRepository.GetByIdAsync(updateContactPerson.Id);
            if (contactPerson != null)
            {
                contactPerson.AccountId = updateContactPerson.AccountId;
                contactPerson.AddressId = updateContactPerson.AddressId;
                contactPerson.Name = updateContactPerson.Name;
                contactPerson.Phone = updateContactPerson.Phone;
                contactPerson.Email = updateContactPerson.Email;
                contactPerson.Title = updateContactPerson.Title;
                contactPerson.IsActive = updateContactPerson.IsActive;
                _contactPersonWriteRepository.Update(contactPerson);
                await _contactPersonWriteRepository.SaveAsync();
            }
        }
    }
}

