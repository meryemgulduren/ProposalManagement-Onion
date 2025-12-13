using MediatR;
using SO.Application.DTOs.ProposalModule.TechnicalSection;
using SO.Domain.Entities.ProposalModule;
using SO.Application.Repositories;
using Microsoft.Extensions.Logging;
using TechnicalSectionEntity = SO.Domain.Entities.ProposalModule.TechnicalSection;

namespace SO.Application.Features.Commands.ProposalModule.TechnicalSection.CreateTechnicalSection
{
    public class CreateTechnicalSectionCommandHandler : IRequestHandler<CreateTechnicalSectionCommandRequest, CreateTechnicalSectionCommandResponse>
    {
        private readonly IReadRepository<TechnicalSectionEntity> _readRepository;
        private readonly IWriteRepository<TechnicalSectionEntity> _writeRepository;
        private readonly ILogger<CreateTechnicalSectionCommandHandler> _logger;

        public CreateTechnicalSectionCommandHandler(
            IReadRepository<TechnicalSectionEntity> readRepository,
            IWriteRepository<TechnicalSectionEntity> writeRepository,
            ILogger<CreateTechnicalSectionCommandHandler> logger)
        {
            _readRepository = readRepository;
            _writeRepository = writeRepository;
            _logger = logger;
        }

        public async Task<CreateTechnicalSectionCommandResponse> Handle(CreateTechnicalSectionCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                // Önce aynı proposal için aynı main title ve sub title kombinasyonu var mı kontrol et
                var existingSection = await _readRepository.GetSingleAsync(
                    ts => ts.ProposalId == request.ProposalId && 
                          ts.MainTitle == request.MainTitle && 
                          ts.SubTitle == request.SubTitle);

                if (existingSection != null)
                {
                    // Güncelle
                    existingSection.Description = request.Description;
                    existingSection.ModifiedDate = DateTime.UtcNow;
                    _writeRepository.Update(existingSection);
                    await _writeRepository.SaveAsync();
                    _logger.LogInformation("Technical section updated. ProposalId: {ProposalId}, MainTitle: {MainTitle}, SubTitle: {SubTitle}",
                        request.ProposalId, request.MainTitle, request.SubTitle);
                }
                else
                {
                    // Yeni oluştur
                    var technicalSection = new TechnicalSectionEntity
                    {
                        Id = Guid.NewGuid(),
                        ProposalId = request.ProposalId,
                        MainTitle = request.MainTitle,
                        SubTitle = request.SubTitle,
                        Description = request.Description,
                        CreatedDate = DateTime.UtcNow,
                        ModifiedDate = DateTime.UtcNow
                    };

                    await _writeRepository.AddAsync(technicalSection);
                    await _writeRepository.SaveAsync();
                    _logger.LogInformation("Technical section created. ProposalId: {ProposalId}, MainTitle: {MainTitle}, SubTitle: {SubTitle}",
                        request.ProposalId, request.MainTitle, request.SubTitle);
                }

                return new CreateTechnicalSectionCommandResponse
                {
                    IsSuccess = true,
                    Message = "Teknik bölüm verileri başarıyla kaydedildi."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Teknik bölüm kaydedilirken hata oluştu. ProposalId: {ProposalId}, MainTitle: {MainTitle}, SubTitle: {SubTitle}",
                    request.ProposalId, request.MainTitle, request.SubTitle);
                return new CreateTechnicalSectionCommandResponse
                {
                    IsSuccess = false,
                    Message = $"Teknik bölüm kaydedilirken hata oluştu: {ex.Message}"
                };
            }
        }
    }
}
