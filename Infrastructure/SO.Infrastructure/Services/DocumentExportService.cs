using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using SO.Application.DTOs.ProposalModule;
using SO.Application.DTOs.ProposalModule.Proposal;
using SO.Application.DTOs.Dashboard;
using SO.Application.DTOs.AccountModule;
using SO.Application.DTOs.AccountModule.Account;
using SO.Application.Abstractions.Services;
using SO.Persistence.Contexts;
using SO.Domain.Entities.ProposalModule;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.Text.RegularExpressions;
using DW = DocumentFormat.OpenXml.Drawing.Wordprocessing;
using PIC = DocumentFormat.OpenXml.Drawing.Pictures;
using A = DocumentFormat.OpenXml.Drawing;

namespace SO.Infrastructure.Services
{
    public class DocumentExportService : IDocumentExportService
    {
        private readonly SODbContext _context;
        private static readonly CultureInfo TurkishCulture = new CultureInfo("tr-TR");
        private static readonly TextInfo TurkishTextInfo = TurkishCulture.TextInfo;

        public DocumentExportService(SODbContext context)
        {
            _context = context;
        }
        public async Task<ProposalExportDto> GetProposalExportDataAsync(Guid proposalId)
        {
            var proposal = await _context.Proposals
                .Include(p => p.Account)
                .Include(p => p.Expenses)
                .Include(p => p.SubcontractorExpenses)
                .Include(p => p.UnplannedExpenses)
                .Include(p => p.WorkPlanItems)
                .Include(p => p.TechnicalSections)
                .FirstOrDefaultAsync(p => p.Id == proposalId);

            if (proposal == null)
                throw new ArgumentException("Proposal not found");
            return new ProposalExportDto
            {
                Id = proposal.Id,
                ProposalName = proposal.ProposalName,
                PreparedBy = proposal.PreparedBy,
                Status = proposal.Status.ToString(),
                ProposalDate = proposal.ProposalDate,
                ProjectDescription = proposal.ProjectDescription ?? "",
                ValidUntilDate = proposal.ValidUntilDate,
                TotalAmount = proposal.TotalAmount,
                Currency = proposal.Currency,
                Title = proposal.ProposalName ?? string.Empty,
                CompanyName = proposal.Account?.CompanyName ?? "",
                Expenses = (proposal.Expenses?.Where(e => !e.IsDeleted).ToList()) ?? new List<SO.Domain.Entities.ProposalModule.Expense>(),
                SubcontractorExpenses = (proposal.SubcontractorExpenses?.Where(e => !e.IsDeleted).ToList()) ?? new List<SO.Domain.Entities.ProposalModule.SubcontractorExpense>(),
                UnplannedExpenses = (proposal.UnplannedExpenses?.Where(e => !e.IsDeleted).ToList()) ?? new List<SO.Domain.Entities.ProposalModule.UnplannedExpense>(),
                WorkPlans = (proposal.WorkPlanItems?.Where(w => !w.IsDeleted).ToList()) ?? new List<SO.Domain.Entities.ProposalModule.WorkPlanItem>(),
                TechnicalSections = (proposal.TechnicalSections?.Where(ts => !ts.IsDeleted).ToList()) ?? new List<SO.Domain.Entities.ProposalModule.TechnicalSection>()
            };
        }
        public async Task<byte[]> ExportProposalToWordAsync(Guid proposalId)
        {
            if (await HasCorporateDataAsync(proposalId))
            {
                return await ExportCorporateProposalToWordAsync(proposalId);
            }

            var proposalData = await GetProposalExportDataAsync(proposalId);
            // Yeni alanlar ve ilişkiler için entity'i de çekelim
            var proposalEntity = await _context.Proposals
                .Include(p => p.Account)
                .Include(p => p.CompetitionCompanies)
                .Include(p => p.BusinessPartners)
                .Include(p => p.ProposalRisks)
                .Include(p => p.Expenses)
                .Include(p => p.TechnicalSections)
                .FirstOrDefaultAsync(p => p.Id == proposalId);
            
            var addressLine = "";
            if (proposalEntity != null && proposalEntity.AddressId.HasValue)
            {
                var addr = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == proposalEntity.AddressId.Value);
                addressLine = addr?.AddressLine1 ?? "";
            }

            using (var memoryStream = new MemoryStream())
            {
                using (var wordDocument = WordprocessingDocument.Create(memoryStream, WordprocessingDocumentType.Document))
                {
                    var mainPart = wordDocument.AddMainDocumentPart();
                    mainPart.Document = new Document();
                    var body = mainPart.Document.AppendChild(new Body());

                    // Kapak Sayfası
                    AddCoverPage(mainPart, body, proposalData, proposalEntity);
                    AddCoverSectionBreak(body);

                    // İçindekiler Sayfası
                    AddTableOfContents(body);
                    AddPageBreak(body);

                    // Firma Bilgileri Sayfası (İşveren/Yüklenici)
                    await AddCompanyInformationPage(mainPart, body, proposalData, proposalEntity);
                    AddPageBreak(body);

                    // 1. GENEL TANIM (Sidebar Adım 1)
                    if (proposalEntity != null)
                    {
                        AddSectionTitle(body, "1. GENEL TANIM");
                        
                        // Genel bilgiler tablosu
                        var generalInfoData = new List<string[]>();
                        generalInfoData.Add(new[] { "Şirket Adı", proposalData.CompanyName ?? "" });
                        generalInfoData.Add(new[] { "Hazırlayan", proposalData.PreparedBy ?? "" });
                        if (!string.IsNullOrWhiteSpace(addressLine)) 
                            generalInfoData.Add(new[] { "Müşteri Adresi", addressLine });
                        if (proposalEntity.OfferDurationDays.HasValue) 
                            generalInfoData.Add(new[] { "Teklif Süresi", $"{proposalEntity.OfferDurationDays} gün" });
                        if (proposalEntity.DeliveryDurationDays.HasValue) 
                            generalInfoData.Add(new[] { "Teslimat Süresi", $"{proposalEntity.DeliveryDurationDays} gün" });
                        if (!string.IsNullOrWhiteSpace(proposalEntity.OfferOwner)) 
                            generalInfoData.Add(new[] { "Teklif Sahibi", proposalEntity.OfferOwner });
                        if (!string.IsNullOrWhiteSpace(proposalEntity.QuantityValue) || !string.IsNullOrWhiteSpace(proposalEntity.QuantityUnit))
                            generalInfoData.Add(new[] { "Miktar", $"{proposalEntity.QuantityValue ?? ""} {proposalEntity.QuantityUnit}" });
                        
                        AddTable(body, new[] { "Alan", "Değer" }, generalInfoData);
                        
                        // 1.1. PROJE DETAYLARI (Genel Tanım alt başlığı)
                        if (!string.IsNullOrEmpty(proposalData.ProjectDescription))
                        {
                            AddParagraph(body, "");
                            AddParagraph(body, "1.1. PROJE DETAYLARI");
                            AddParagraph(body, proposalData.ProjectDescription);
                        }

                        if (!string.IsNullOrWhiteSpace(proposalEntity.GeneralNote))
                        {
                            AddParagraph(body, "");
                            AddParagraph(body, "Genel Notlar:");
                            AddParagraph(body, proposalEntity.GeneralNote);
                        }
                    }

                    // 2. TİCARİ BİLGİLER (Sidebar Adım 2)
                    if (proposalEntity != null)
                    {
                        AddSectionTitle(body, "2. TİCARİ BİLGİLER");
                        
                        var commercialData = new List<string[]>();
                        if (!string.IsNullOrWhiteSpace(proposalEntity.TargetPrice))
                            commercialData.Add(new[] { "Hedef Fiyat", $"{proposalEntity.TargetPrice} {proposalData.Currency}" });
                        if (!string.IsNullOrWhiteSpace(proposalEntity.PaymentMethod))
                            commercialData.Add(new[] { "Ödeme Yöntemi", proposalEntity.PaymentMethod });
                        if (!string.IsNullOrWhiteSpace(proposalEntity.PaymentTerm))
                            commercialData.Add(new[] { "Ödeme Koşulları", proposalEntity.PaymentTerm });
                        commercialData.Add(new[] { "Toplam Tutar", $"{proposalData.TotalAmount:N2} {proposalData.Currency}" });
                        
                        if (commercialData.Count > 0)
                        {
                            AddTable(body, new[] { "Alan", "Değer" }, commercialData);
                        }

                        // 2.1. REKABET ŞİRKETLERİ (Ticari Bilgiler alt başlığı)
                        AddParagraph(body, "");
                        AddParagraph(body, "2.1. REKABET ŞİRKETLERİ");
                        
                        var competitionData = new List<string[]>();
                        if (proposalEntity.CompetitionCompanies != null && proposalEntity.CompetitionCompanies.Any())
                        {
                            competitionData = proposalEntity.CompetitionCompanies.Select(cc => new[]
                            {
                                cc.CompanyName ?? "",
                                cc.CompetedPrice.HasValue ? cc.CompetedPrice.Value.ToString("N2") + " " + proposalData.Currency : "",
                                cc.Notes ?? ""
                            }).ToList();
                        }
                        
                        AddTable(body, new[] { "Şirket Adı", "Rekabet Fiyatı", "Notlar" }, competitionData);

                        // 2.2. İŞ ORTAKLARI (Ticari Bilgiler alt başlığı)
                        AddParagraph(body, "");
                        AddParagraph(body, "2.2. İŞ ORTAKLARI");
                        
                        var partnerData = new List<string[]>();
                        if (proposalEntity.BusinessPartners != null && proposalEntity.BusinessPartners.Any())
                        {
                            partnerData = proposalEntity.BusinessPartners.Select(bp => new[]
                            {
                                bp.PartnerName ?? "",
                                bp.Role ?? "",
                                bp.ContactInfo ?? "",
                                bp.Notes ?? ""
                            }).ToList();
                        }
                        
                        AddTable(body, new[] { "Ortak Adı", "Rol", "İletişim Bilgisi", "Notlar" }, partnerData);

                        if (!string.IsNullOrWhiteSpace(proposalEntity.CommercialNote))
                        {
                            AddParagraph(body, "");
                            AddParagraph(body, "Ticari Notlar:");
                            AddParagraph(body, proposalEntity.CommercialNote);
                        }
                    }

                    // 3. RİSKLER VE VARSAYIMLAR (Sidebar Adım 3)
                    if (proposalEntity != null && proposalEntity.ProposalRisks != null && proposalEntity.ProposalRisks.Any())
                    {
                        AddSectionTitle(body, "3. RİSKLER VE VARSAYIMLAR");
                        
                        var riskCounter = 1;
                        foreach (var risk in proposalEntity.ProposalRisks.OrderBy(r => r.Title))
                        {
                            if (risk.IsApplicable == true)
                            {
                                AddParagraph(body, $"3.{riskCounter}. {risk.Title}");
                                if (!string.IsNullOrWhiteSpace(risk.Description))
                                {
                                    AddParagraph(body, $"   {risk.Description}");
                                }
                                riskCounter++;
                            }
                        }
                    }

                    // 4. TEKNİK BİLGİLER (Sidebar Adım 4)
                    AddSectionTitle(body, "4. TEKNİK BİLGİLER");
                    AddTechnicalSections(body, proposalData.TechnicalSections);

                    // 5. İŞ PLANI (Sidebar Adım 5)
                    AddSectionTitle(body, "5. İŞ PLANI");
                    
                    if (proposalData.WorkPlans != null && proposalData.WorkPlans.Any())
                    {
                        var flattenedWorkPlans = new List<(SO.Domain.Entities.ProposalModule.WorkPlanItem node, int depth)>();
                        BuildWorkPlanRows(proposalData.WorkPlans, flattenedWorkPlans, null, 0);

                        var workPlanTable = flattenedWorkPlans.Select(row =>
                        {
                            var indent = row.depth > 0 ? new string(' ', row.depth * 2) + "↳ " : string.Empty;
                            var node = row.node;
                            string FormatHours(decimal? value) => (value ?? 0m).ToString("N2");
                            string FormatCurrency(decimal? value) => (value ?? 0m).ToString("N2");

                            return new[]
                            {
                                node.Code,
                                indent + node.Description,
                                string.IsNullOrWhiteSpace(node.ResponsibleName) ? "-" : node.ResponsibleName,
                                FormatHours(node.WorkingHours),
                                FormatHours(node.OvertimeHours),
                                FormatHours(node.WeekendHours),
                                FormatCurrency(node.PerDiem),
                                FormatCurrency(node.UnitRate),
                                FormatCurrency(node.TotalAmount)
                            };
                        }).ToList();

                        AddTable(
                            body,
                            new[]
                            {
                                "Kod",
                                "İş Paketi",
                                "Sorumlu Kişi",
                                "Çalışma Saati",
                                "Ek Mesai",
                                "Pazar/Tatil Mesaisi",
                                "Harcırah (₺)",
                                "Birim Ücret (₺)",
                                "Toplam Tutar (₺)"
                            },
                            workPlanTable);
                    }
                    else
                    {
                        AddParagraph(body, "Bu teklif için henüz iş planı kaydı bulunmamaktadır.");
                    }

                    // 6. GİDERLER (Sidebar Adım 6)
                    AddSectionTitle(body, "6. GİDERLER");
                    
                    if (proposalData.Expenses != null && proposalData.Expenses.Any())
                    {
                        // Kategoriye göre grupla
                        var categories = new[] { "NAKLİYE", "SEYAHAT/ULAŞIM", "KONAKLAMA/YEMEK", "PARSELEME", "İŞ EKİPMANLARI", "DİĞER" };
                        
                        foreach (var category in categories)
                        {
                            var categoryExpenses = proposalData.Expenses
                                .Where(e => e.Category == category)
                                .ToList();
                            
                            if (categoryExpenses.Any())
                            {
                                AddParagraph(body, $"{category} Giderleri:");
                                
                                var expenseData = categoryExpenses.Select(e => new[]
                                {
                                    e.Type ?? "",
                                    e.Description ?? "",
                                    (e.UnitPrice ?? 0).ToString("N2"),
                                    (e.TotalPrice ?? 0).ToString("N2"),
                                    e.CurrencyType ?? "TRY",
                                    e.Notes ?? ""
                                }).ToList();
                                
                                AddTable(body, new[] { "Türü", "Miktar/Km", "Birim Fiyat", "Toplam Ücret", "Döviz Türü", "Açıklama" }, expenseData);
                            }
                        }
                        
                        // Toplam Giderler
                        AddParagraph(body, "");
                        AddParagraph(body, "TOPLAM GİDERLER:");
                        
                        var totalTL = proposalData.Expenses.Where(e => e.CurrencyType == "TL").Sum(e => e.TotalPrice ?? 0);
                        var totalUSD = proposalData.Expenses.Where(e => e.CurrencyType == "USD").Sum(e => e.TotalPrice ?? 0);
                        var totalEUR = proposalData.Expenses.Where(e => e.CurrencyType == "EUR").Sum(e => e.TotalPrice ?? 0);
                        
                        var summaryData = new List<string[]>
                        {
                            new[] { "Toplam TL", totalTL.ToString("N2") },
                            new[] { "Toplam USD", totalUSD.ToString("N2") },
                            new[] { "Toplam EUR", totalEUR.ToString("N2") }
                        };
                        
                        AddTable(body, new[] { "Para Birimi", "Toplam Tutar" }, summaryData);
                    }
                    else
                    {
                        AddParagraph(body, "Bu teklif için henüz gider kaydı bulunmamaktadır.");
                    }

                    // 7. TAŞERON GİDERLERİ (Sidebar Adım 7)
                    AddSectionTitle(body, "7. TAŞERON GİDERLERİ");
                    
                    if (proposalData.SubcontractorExpenses != null && proposalData.SubcontractorExpenses.Any())
                    {
                        var subcontractorCategories = new[] { "SGK", "SEYAHAT/ULAŞIM", "KONAKLAMA/YEMEK", "İSG GİDERLERİ", "İŞ EKİPMANLARI", "DİĞER GİDERLER", "GENEL GİDERLER" };
                        
                        foreach (var category in subcontractorCategories)
                        {
                            var categoryExpenses = proposalData.SubcontractorExpenses
                                .Where(e => e.Category == category)
                                .ToList();
                                
                            if (categoryExpenses.Any())
                            {
                                AddParagraph(body, $"{category}:");
                                
                                var expenseData = categoryExpenses.Select(e => new[]
                                {
                                    e.Type ?? "",
                                    e.Quantity?.ToString() ?? "",
                                    e.UnitPrice?.ToString("N2") ?? "",
                                    e.TotalPrice?.ToString("N2") ?? "",
                                    e.Description ?? ""
                                }).ToList();
                                
                                AddTable(body, new[] { "Türü", "Miktar", "Birim Fiyat", "Toplam Ücret", "Açıklama" }, expenseData);
                                AddParagraph(body, "");
                            }
                        }
                        
                        // Toplam Taşeron Giderleri
                        AddParagraph(body, "");
                        AddParagraph(body, "TOPLAM TAŞERON GİDERLERİ:");
                        
                        var totalSubcontractorTL = proposalData.SubcontractorExpenses
                            .Sum(e => e.TotalPrice ?? 0);
                        
                        // TCMB kurları (örnek değerler - gerçek uygulamada API'den alınmalı)
                        var usdRate = 34.50m;
                        var eurRate = 37.80m;
                        
                        var totalSubcontractorUSD = totalSubcontractorTL / usdRate;
                        var totalSubcontractorEUR = totalSubcontractorTL / eurRate;
                        
                        var subcontractorSummaryData = new List<string[]>
                        {
                            new[] { "Toplam TL", totalSubcontractorTL.ToString("N2") },
                            new[] { "Toplam USD", totalSubcontractorUSD.ToString("N2") },
                            new[] { "Toplam EUR", totalSubcontractorEUR.ToString("N2") }
                        };
                        
                        AddTable(body, new[] { "Para Birimi", "Toplam Tutar" }, subcontractorSummaryData);
                    }
                    else
                    {
                        AddParagraph(body, "Bu teklif için henüz taşeron gider kaydı bulunmamaktadır.");
                    }

                    // 8. PLAN DIŞI GERÇEKLEŞEN GİDERLER (Sidebar Adım 8)
                    AddSectionTitle(body, "8. PLAN DIŞI GERÇEKLEŞEN GİDERLER");
                    
                    if (proposalData.UnplannedExpenses != null && proposalData.UnplannedExpenses.Any())
                    {
                        var unplannedExpenses = proposalData.UnplannedExpenses;
                            
                        var unplannedData = unplannedExpenses.Select(expense => new[]
                        {
                            expense.ExpenseType ?? "",
                            expense.Description ?? "",
                            expense.PlannedCost?.ToString("N2") ?? "0.00",
                            expense.PlannedCurrency ?? "TL",
                            expense.ActualCost?.ToString("N2") ?? "0.00",
                            expense.ActualCurrency ?? "TL",
                            expense.Reason ?? "",
                            expense.ExpenseDate?.ToString("dd.MM.yyyy") ?? "",
                            expense.RequestedBy ?? ""
                        }).ToList();
                        
                        AddTable(body, new[] { "Gider Çeşiti", "Açıklama", "Planlanan Maliyet", "Plan Döviz", "Gerçekleşen Maliyet", "Gerçek Döviz", "Sebebi", "Tarih", "Talep Eden" }, unplannedData);
                        
                        // Toplam Plan Dışı Giderler
                        AddParagraph(body, "");
                        AddParagraph(body, "TOPLAM PLAN DIŞI GİDERLER:");
                        
                        var totalUnplannedTL = unplannedExpenses
                            .Where(e => e.ActualCurrency == "TL")
                            .Sum(e => e.ActualCost ?? 0);
                            
                        var totalUnplannedUSD = unplannedExpenses
                            .Where(e => e.ActualCurrency == "USD")
                            .Sum(e => e.ActualCost ?? 0);
                            
                        var totalUnplannedEUR = unplannedExpenses
                            .Where(e => e.ActualCurrency == "EUR")
                            .Sum(e => e.ActualCost ?? 0);
                        
                        // TCMB kurları (örnek değerler - gerçek uygulamada API'den alınmalı)
                        var usdRate = 34.50m;
                        var eurRate = 37.80m;
                        
                        // USD ve EUR'u TL'ye çevir
                        totalUnplannedTL += totalUnplannedUSD * usdRate;
                        totalUnplannedTL += totalUnplannedEUR * eurRate;
                        
                        var totalUnplannedUSDConverted = totalUnplannedTL / usdRate;
                        var totalUnplannedEURConverted = totalUnplannedTL / eurRate;
                        
                        var unplannedSummaryData = new List<string[]>
                        {
                            new[] { "Toplam TL", totalUnplannedTL.ToString("N2") },
                            new[] { "Toplam USD", totalUnplannedUSDConverted.ToString("N2") },
                            new[] { "Toplam EUR", totalUnplannedEURConverted.ToString("N2") }
                        };
                        
                        AddTable(body, new[] { "Para Birimi", "Toplam Tutar" }, unplannedSummaryData);
                    }
                    else
                    {
                        AddParagraph(body, "Bu teklif için henüz plan dışı gider kaydı bulunmamaktadır.");
                    }


                    EnsureDefaultSectionProperties(mainPart, body);
                    mainPart.Document.Save();
                }

                return memoryStream.ToArray();
            }
        }

        private string GetStatusTurkish(string status)
        {
            return status switch
            {
                "Draft" => "Taslak",
                "Submitted" => "Gönderildi",
                "Approved" => "Onaylandı",
                "Rejected" => "Reddedildi",
                "InProgress" => "Devam Ediyor",
                "Completed" => "Tamamlandı",
                _ => status
            };
        }

        private void AddTitle(Body body, string title, int level = 1)
        {
            var titleParagraph = new Paragraph();
            var titleRun = new Run();
            var titleText = new Text(title);

            var runProperties = new RunProperties();
            runProperties.Bold = new Bold();
            runProperties.FontSize = new FontSize() { Val = level == 1 ? "36" : "28" }; // Daha büyük font
            runProperties.Color = new Color() { Val = "2F5496" }; // Mavi renk
            // Font family removed for compatibility

            titleRun.RunProperties = runProperties;
            titleRun.Append(titleText);
            titleParagraph.Append(titleRun);

            var paragraphProperties = new ParagraphProperties();
            paragraphProperties.Justification = new Justification() { Val = JustificationValues.Center };
            paragraphProperties.SpacingBetweenLines = new SpacingBetweenLines() { After = "240" }; // Daha fazla boşluk
            titleParagraph.ParagraphProperties = paragraphProperties;

            body.Append(titleParagraph);
            body.Append(new Paragraph()); // Boş satır
        }
        private void AddTableOfContents(Body body)
        {
            // Üstten boşluk (sayfanın ortasına yakın başlamak için)
            var spacerParagraph = new Paragraph
            {
                ParagraphProperties = new ParagraphProperties
                {
                    SpacingBetweenLines = new SpacingBetweenLines { After = "2400" }
                }
            };
            spacerParagraph.Append(new Run(new Text(" ")));
            body.Append(spacerParagraph);

            // Başlık
            var tocTitle = new Paragraph();
            var tocTitleRun = new Run();
            var tocTitleText = new Text("İÇİNDEKİLER");

            var tocTitleRunProps = new RunProperties
            {
                Bold = new Bold(),
                FontSize = new FontSize { Val = "26" },
                Color = new Color { Val = "666666" }
            };
            tocTitleRun.RunProperties = tocTitleRunProps;
            tocTitleRun.Append(tocTitleText);

            var tocTitleParaProps = new ParagraphProperties
            {
                Justification = new Justification { Val = JustificationValues.Left },
                SpacingBetweenLines = new SpacingBetweenLines { After = "360" },
                Indentation = new Indentation { Left = "1440" }
            };
            tocTitleParaProps.Append(new Underline { Val = UnderlineValues.Single });
            tocTitle.ParagraphProperties = tocTitleParaProps;
            tocTitle.Append(tocTitleRun);
            body.Append(tocTitle);

            // İçindekiler girdileri
            var tocItems = new List<(string text, int level)>
            {
                ("1. GENEL TANIM,", 0),
                ("1.1. PROJE DETAYLARI", 1),
                ("2. TİCARİ BİLGİLER,", 0),
                ("2.1. REKABET ŞİRKETLERİ", 1),
                ("2.2. İŞ ORTAKLARI", 1),
                ("3. RİSKLER VE VARSAYIMLAR,", 0),
                ("4. TEKNİK BİLGİLER,", 0),
                ("5. İŞ PLANI,", 0),
                ("6. GİDERLER,", 0),
                ("7. TAŞERON GİDERLERİ,", 0),
                ("8. PLAN DIŞI GERÇEKLEŞEN GİDERLER", 0)
            };

            foreach (var item in tocItems)
            {
                var tocParagraph = new Paragraph();
                var tocRun = new Run();
                tocRun.Append(new Text(item.text));

                var tocRunProps = new RunProperties
                {
                    FontSize = new FontSize { Val = item.level == 0 ? "22" : "20" },
                    Color = new Color { Val = "000000" }
                };
                tocRun.RunProperties = tocRunProps;

                var tocParaProps = new ParagraphProperties
                {
                    Justification = new Justification { Val = JustificationValues.Left },
                    SpacingBetweenLines = new SpacingBetweenLines { After = item.level == 0 ? "360" : "220" },
                    Indentation = new Indentation { Left = item.level == 0 ? "1440" : "2160" }
                };

                tocParagraph.ParagraphProperties = tocParaProps;
                tocParagraph.Append(tocRun);
                body.Append(tocParagraph);
            }
        }

        private async Task AddCompanyInformationPage(MainDocumentPart mainPart, Body body, ProposalExportDto proposalData, Proposal? proposalEntity)
        {
            // Başlık
            AddSectionTitle(body, "FİRMA BİLGİLERİ");

            // İşveren bilgilerini hazırla
            var clientName = proposalData.CompanyName ?? "";
            var clientContact = "";
            var clientPhone = "";
            var clientEmail = "";
            var clientAddress = "";
            var clientFax = "";

            if (proposalEntity != null)
            {
                if (proposalEntity.ContactPersonId.HasValue)
                {
                    var contactPerson = await _context.Set<SO.Domain.Entities.AccountModule.ContactPerson>()
                        .FirstOrDefaultAsync(cp => cp.Id == proposalEntity.ContactPersonId.Value);
                    if (contactPerson != null)
                    {
                        clientContact = contactPerson.Name ?? "";
                        clientPhone = contactPerson.Phone ?? "";
                        clientEmail = contactPerson.Email ?? "";
                    }
                }
                else if (proposalEntity.Account != null)
                {
                    clientContact = proposalEntity.Account.ContactPerson ?? "";
                    clientPhone = proposalEntity.Account.PhoneNumber ?? "";
                    clientEmail = proposalEntity.Account.Email ?? "";
                }

                if (proposalEntity.AddressId.HasValue)
                {
                    var address = await _context.Set<SO.Domain.Entities.AccountModule.Address>()
                        .FirstOrDefaultAsync(a => a.Id == proposalEntity.AddressId.Value);
                    if (address != null)
                    {
                        clientAddress = address.AddressLine1 ?? "";
                        if (!string.IsNullOrEmpty(address.AddressLine2))
                            clientAddress += " " + address.AddressLine2;
                        if (!string.IsNullOrEmpty(address.City))
                            clientAddress += " " + address.City;
                        if (!string.IsNullOrEmpty(address.Country))
                            clientAddress += " / " + address.Country;
                        clientFax = address.Fax ?? "";
                    }
                }
            }

            // Yüklenici bilgileri (sabit - Arlentus)
            var contractorName = "Arlentus Kontrol A.Ş.";
            var contractorContact = "Şahan Tahtalıoğlu";
            var contractorPhone = "0 (312) 394 08 69";
            var contractorFax = "0 (312) 394 08 89";
            var contractorEmail = "stahtalioglu@arlentus.com";
            var contractorAddress = "ODTÜ Teknokent Ostim Merkezi Uzayçağı Cad. 1308.Sok. No:6/ZK 14, 06370 Ankara / TÜRKİYE";

            // İki kolonlu tablo oluştur
            var table = new Table();
            
            // Table properties
            var tableProps = new TableProperties();
            tableProps.Append(new TableBorders(
                new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 8 },
                new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 8 }
            ));
            tableProps.Append(new TableWidth { Type = TableWidthUnitValues.Pct, Width = "5000" });
            table.Append(tableProps);

            // Header row - İşveren ve Yüklenici
            var headerRow = new TableRow();
            
            // İşveren header
            var clientHeaderCell = new TableCell();
            var clientHeaderPara = new Paragraph();
            var clientHeaderRun = new Run();
            var clientHeaderText = new Text("İşveren");
            
            var clientHeaderRunProps = new RunProperties();
            clientHeaderRunProps.Append(new Bold());
            clientHeaderRunProps.Append(new FontSize() { Val = "18" });
            clientHeaderRunProps.Append(new Color() { Val = "FFFFFF" });
            clientHeaderRun.RunProperties = clientHeaderRunProps;
            clientHeaderRun.Append(clientHeaderText);
            clientHeaderPara.Append(clientHeaderRun);
            
            var clientHeaderParaProps = new ParagraphProperties();
            clientHeaderParaProps.Append(new Justification() { Val = JustificationValues.Center });
            clientHeaderParaProps.Append(new SpacingBetweenLines() { After = "80" });
            clientHeaderPara.ParagraphProperties = clientHeaderParaProps;
            
            var clientHeaderCellProps = new TableCellProperties();
            clientHeaderCellProps.Append(new TableCellWidth { Type = TableWidthUnitValues.Pct, Width = "2500" });
            clientHeaderCellProps.Append(new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = "4472C4" });
            clientHeaderCellProps.Append(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center });
            var clientHeaderMargin = new TableCellMargin();
            clientHeaderMargin.TopMargin = new TopMargin() { Width = "80", Type = TableWidthUnitValues.Dxa };
            clientHeaderMargin.BottomMargin = new BottomMargin() { Width = "80", Type = TableWidthUnitValues.Dxa };
            clientHeaderMargin.LeftMargin = new LeftMargin() { Width = "80", Type = TableWidthUnitValues.Dxa };
            clientHeaderMargin.RightMargin = new RightMargin() { Width = "80", Type = TableWidthUnitValues.Dxa };
            clientHeaderCellProps.Append(clientHeaderMargin);
            clientHeaderCell.TableCellProperties = clientHeaderCellProps;
            clientHeaderCell.Append(clientHeaderPara);
            headerRow.Append(clientHeaderCell);

            // Yüklenici header
            var contractorHeaderCell = new TableCell();
            var contractorHeaderPara = new Paragraph();
            var contractorHeaderRun = new Run();
            var contractorHeaderText = new Text("Yüklenici");
            
            var contractorHeaderRunProps = new RunProperties();
            contractorHeaderRunProps.Append(new Bold());
            contractorHeaderRunProps.Append(new FontSize() { Val = "18" });
            contractorHeaderRunProps.Append(new Color() { Val = "FFFFFF" });
            contractorHeaderRun.RunProperties = contractorHeaderRunProps;
            contractorHeaderRun.Append(contractorHeaderText);
            contractorHeaderPara.Append(contractorHeaderRun);
            
            var contractorHeaderParaProps = new ParagraphProperties();
            contractorHeaderParaProps.Append(new Justification() { Val = JustificationValues.Center });
            contractorHeaderParaProps.Append(new SpacingBetweenLines() { After = "80" });
            contractorHeaderPara.ParagraphProperties = contractorHeaderParaProps;
            
            var contractorHeaderCellProps = new TableCellProperties();
            contractorHeaderCellProps.Append(new TableCellWidth { Type = TableWidthUnitValues.Pct, Width = "2500" });
            contractorHeaderCellProps.Append(new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = "4472C4" });
            contractorHeaderCellProps.Append(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center });
            var contractorHeaderMargin = new TableCellMargin();
            contractorHeaderMargin.TopMargin = new TopMargin() { Width = "80", Type = TableWidthUnitValues.Dxa };
            contractorHeaderMargin.BottomMargin = new BottomMargin() { Width = "80", Type = TableWidthUnitValues.Dxa };
            contractorHeaderMargin.LeftMargin = new LeftMargin() { Width = "80", Type = TableWidthUnitValues.Dxa };
            contractorHeaderMargin.RightMargin = new RightMargin() { Width = "80", Type = TableWidthUnitValues.Dxa };
            contractorHeaderCellProps.Append(contractorHeaderMargin);
            contractorHeaderCell.TableCellProperties = contractorHeaderCellProps;
            contractorHeaderCell.Append(contractorHeaderPara);
            headerRow.Append(contractorHeaderCell);
            
            table.Append(headerRow);

            // Data rows
            var dataRows = new List<(string label, string clientValue, string contractorValue)>
            {
                ("Firma", clientName, contractorName),
                ("İlgili", clientContact, contractorContact),
                ("Tel /GSM", clientPhone, contractorPhone),
                ("Faks", clientFax, contractorFax),
                ("E-mail", clientEmail, contractorEmail),
                ("Adres", clientAddress, contractorAddress)
            };

            foreach (var row in dataRows)
            {
                var dataRow = new TableRow();
                
                // İşveren cell
                var clientCell = new TableCell();
                var clientPara = new Paragraph();
                var clientRun = new Run();
                var clientText = new Text($"{row.label}: {row.clientValue}");
                
                var clientRunProps = new RunProperties();
                clientRunProps.Append(new FontSize() { Val = "18" });
                clientRun.RunProperties = clientRunProps;
                clientRun.Append(clientText);
                clientPara.Append(clientRun);
                
                var clientParaProps = new ParagraphProperties();
                clientParaProps.Append(new SpacingBetweenLines() { After = "60" });
                clientPara.ParagraphProperties = clientParaProps;
                
                var clientCellProps = new TableCellProperties();
                clientCellProps.Append(new TableCellWidth { Type = TableWidthUnitValues.Pct, Width = "2500" });
                clientCellProps.Append(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Top });
                var clientMargin = new TableCellMargin();
                clientMargin.TopMargin = new TopMargin() { Width = "60", Type = TableWidthUnitValues.Dxa };
                clientMargin.BottomMargin = new BottomMargin() { Width = "60", Type = TableWidthUnitValues.Dxa };
                clientMargin.LeftMargin = new LeftMargin() { Width = "60", Type = TableWidthUnitValues.Dxa };
                clientMargin.RightMargin = new RightMargin() { Width = "60", Type = TableWidthUnitValues.Dxa };
                clientCellProps.Append(clientMargin);
                clientCell.TableCellProperties = clientCellProps;
                clientCell.Append(clientPara);
                dataRow.Append(clientCell);

                // Yüklenici cell
                var contractorCell = new TableCell();
                var contractorPara = new Paragraph();
                var contractorRun = new Run();
                var contractorText = new Text($"{row.label}: {row.contractorValue}");
                
                var contractorRunProps = new RunProperties();
                contractorRunProps.Append(new FontSize() { Val = "18" });
                contractorRun.RunProperties = contractorRunProps;
                contractorRun.Append(contractorText);
                contractorPara.Append(contractorRun);
                
                var contractorParaProps = new ParagraphProperties();
                contractorParaProps.Append(new SpacingBetweenLines() { After = "60" });
                contractorPara.ParagraphProperties = contractorParaProps;
                
                var contractorCellProps = new TableCellProperties();
                contractorCellProps.Append(new TableCellWidth { Type = TableWidthUnitValues.Pct, Width = "2500" });
                contractorCellProps.Append(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Top });
                var contractorMargin = new TableCellMargin();
                contractorMargin.TopMargin = new TopMargin() { Width = "60", Type = TableWidthUnitValues.Dxa };
                contractorMargin.BottomMargin = new BottomMargin() { Width = "60", Type = TableWidthUnitValues.Dxa };
                contractorMargin.LeftMargin = new LeftMargin() { Width = "60", Type = TableWidthUnitValues.Dxa };
                contractorMargin.RightMargin = new RightMargin() { Width = "60", Type = TableWidthUnitValues.Dxa };
                contractorCellProps.Append(contractorMargin);
                contractorCell.TableCellProperties = contractorCellProps;
                contractorCell.Append(contractorPara);
                dataRow.Append(contractorCell);
                
                table.Append(dataRow);
            }
            
            body.Append(table);
            body.Append(new Paragraph()); // Boş satır
        }

        private void AddSectionTitle(Body body, string title)
        {
            var titleParagraph = new Paragraph();
            var titleRun = new Run();
            var titleText = new Text(title);

            var runProperties = new RunProperties();
            runProperties.Bold = new Bold();
            runProperties.FontSize = new FontSize() { Val = "24" }; // Profesyonel boyut
            runProperties.Color = new Color() { Val = "1F4E79" }; // Koyu mavi renk

            titleRun.RunProperties = runProperties;
            titleRun.Append(titleText);
            titleParagraph.Append(titleRun);

            var paragraphProperties = new ParagraphProperties();
            paragraphProperties.SpacingBetweenLines = new SpacingBetweenLines() { After = "240", Before = "240" }; // Profesyonel spacing
            titleParagraph.ParagraphProperties = paragraphProperties;

            body.Append(titleParagraph);
        }

        private void AddParagraph(Body body, string text)
        {
            var paragraph = new Paragraph();
            var run = new Run();
            var textElement = new Text(text);

            var runProperties = new RunProperties();
            runProperties.FontSize = new FontSize() { Val = "20" }; // Artırıldı
            // Font family removed for compatibility
            run.RunProperties = runProperties;

            run.Append(textElement);
            paragraph.Append(run);

            var paragraphProperties = new ParagraphProperties();
            paragraphProperties.SpacingBetweenLines = new SpacingBetweenLines() { After = "120" }; // Daha fazla boşluk
            paragraph.ParagraphProperties = paragraphProperties;

            body.Append(paragraph);
        }

        private static void BuildWorkPlanRows(IEnumerable<SO.Domain.Entities.ProposalModule.WorkPlanItem> allItems, IList<(SO.Domain.Entities.ProposalModule.WorkPlanItem node, int depth)> target, Guid? parentId, int depth)
        {
            if (allItems == null)
            {
                return;
            }

            var siblings = allItems
                .Where(wp => !wp.IsDeleted && wp.ParentId == parentId)
                .OrderBy(wp => wp.DisplayOrder)
                .ThenBy(wp => wp.Code, StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var sibling in siblings)
            {
                target.Add((sibling, depth));
                BuildWorkPlanRows(allItems, target, sibling.Id, depth + 1);
            }
        }

        private void AddTechnicalSections(Body body, IEnumerable<TechnicalSection>? technicalSections)
        {
            if (technicalSections == null || !technicalSections.Any())
            {
                AddParagraph(body, "Teknik bilgiler henüz girilmemiştir.");
                return;
            }

            var groupedSections = technicalSections
                .Where(ts => !ts.IsDeleted)
                .GroupBy(ts => string.IsNullOrWhiteSpace(ts.MainTitle) ? "Teknik Bilgiler" : ts.MainTitle)
                .OrderBy(g => g.Key);

            var hasContent = false;

            foreach (var group in groupedSections)
            {
                var rows = group
                    .OrderBy(ts => ts.SubTitle)
                    .Select(ts => new[]
                    {
                        FormatTechnicalLabel(ts.SubTitle),
                        string.IsNullOrWhiteSpace(ts.Description) ? "-" : ts.Description
                    })
                    .ToList();

                if (rows.Count == 0)
                {
                    continue;
                }

                hasContent = true;
                AddParagraph(body, group.Key);
                AddTable(body, new[] { "Başlık", "Detay" }, rows);
            }

            if (!hasContent)
            {
                AddParagraph(body, "Teknik bilgiler henüz girilmemiştir.");
            }
        }

        private string FormatTechnicalLabel(string? rawLabel)
        {
            if (string.IsNullOrWhiteSpace(rawLabel))
                return "-";

            var withSpaces = Regex.Replace(rawLabel, "([a-z])([A-Z])", "$1 $2");
            withSpaces = withSpaces.Replace("_", " ");
            withSpaces = Regex.Replace(withSpaces, @"\s+", " ").Trim();

            return TurkishTextInfo.ToTitleCase(withSpaces.ToLower(TurkishCulture));
        }

        private void AddTable(Body body, string[] headers, System.Collections.Generic.List<string[]> rows)
        {
            // Debug: Check if headers are provided
            if (headers == null || headers.Length == 0)
            {
                AddParagraph(body, "HATA: Tablo için başlık sağlanmadı");
                return;
            }

            // If no data, create empty table with headers only
            if (rows == null)
            {
                rows = new List<string[]>();
            }

            var table = new Table();
            
            // Table properties
            var tableProps = new TableProperties();
            tableProps.Append(new TableBorders(
                new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 12 },
                new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 8 },
                new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 8 }
            ));
            tableProps.Append(new TableWidth { Type = TableWidthUnitValues.Pct, Width = "5000" });
            table.Append(tableProps);

            // Header row - MUTLAKA EKLENİR
            var headerRow = new TableRow();
            
            foreach (var header in headers)
            {
                var headerCell = new TableCell();
                var headerParagraph = new Paragraph();
                var headerRun = new Run();
                var headerText = new Text(!string.IsNullOrWhiteSpace(header) ? header : "N/A");

                // Header styling - BEYAZ BOLD YAZI - PROFESYONEL
                var headerRunProps = new RunProperties();
                headerRunProps.Append(new Bold());
                headerRunProps.Append(new FontSize() { Val = "18" }); // Profesyonel boyut
                headerRunProps.Append(new Color() { Val = "FFFFFF" }); // Beyaz
                headerRun.RunProperties = headerRunProps;

                headerRun.Append(headerText);
                headerParagraph.Append(headerRun);
                
                // Center alignment
                var headerParaProps = new ParagraphProperties();
                headerParaProps.Append(new Justification() { Val = JustificationValues.Center });
                headerParaProps.Append(new SpacingBetweenLines() { After = "60" }); // Profesyonel spacing
                headerParagraph.ParagraphProperties = headerParaProps;
                
                headerCell.Append(headerParagraph);

                // Header cell properties - MAVİ ARKA PLAN - PROFESYONEL
                var headerCellProps = new TableCellProperties();
                headerCellProps.Append(new TableCellWidth { Type = TableWidthUnitValues.Pct, Width = (5000 / headers.Length).ToString() });
                headerCellProps.Append(new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = "4472C4" }); // Mavi arka plan
                headerCellProps.Append(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center });
                var cellMargin = new TableCellMargin();
                cellMargin.TopMargin = new TopMargin() { Width = "80", Type = TableWidthUnitValues.Dxa };
                cellMargin.BottomMargin = new BottomMargin() { Width = "80", Type = TableWidthUnitValues.Dxa };
                cellMargin.LeftMargin = new LeftMargin() { Width = "80", Type = TableWidthUnitValues.Dxa };
                cellMargin.RightMargin = new RightMargin() { Width = "80", Type = TableWidthUnitValues.Dxa };
                headerCellProps.Append(cellMargin);
                
                headerCell.TableCellProperties = headerCellProps;
                headerRow.Append(headerCell);
            }
            table.Append(headerRow);

            // Data rows - eğer veri varsa ekle
            if (rows.Count > 0)
            {
                foreach (var row in rows)
                {
                    var dataRow = new TableRow();
                    foreach (var cellValue in row)
                    {
                        var dataCell = new TableCell();
                        var dataParagraph = new Paragraph();
                        var dataRun = new Run();
                        var dataText = new Text(cellValue ?? "");

                        // Data styling - Normal
                        var dataRunProps = new RunProperties();
                        dataRunProps.Append(new FontSize() { Val = "18" }); // Artırıldı
                        dataRun.RunProperties = dataRunProps;

                        dataRun.Append(dataText);
                        dataParagraph.Append(dataRun);

                        // Data paragraph properties - Kompakt
                        var dataParaProps = new ParagraphProperties();
                        dataParaProps.Append(new SpacingBetweenLines() { After = "60" });
                        dataParagraph.ParagraphProperties = dataParaProps;

                        dataCell.Append(dataParagraph);

                        // Data cell properties
                        var dataCellProps = new TableCellProperties();
                        dataCellProps.Append(new TableCellWidth { Type = TableWidthUnitValues.Pct, Width = (5000 / headers.Length).ToString() });
                        dataCellProps.Append(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center });
                        var dataCellMargin = new TableCellMargin();
                        dataCellMargin.TopMargin = new TopMargin() { Width = "50", Type = TableWidthUnitValues.Dxa };
                        dataCellMargin.BottomMargin = new BottomMargin() { Width = "50", Type = TableWidthUnitValues.Dxa };
                        dataCellMargin.LeftMargin = new LeftMargin() { Width = "50", Type = TableWidthUnitValues.Dxa };
                        dataCellMargin.RightMargin = new RightMargin() { Width = "50", Type = TableWidthUnitValues.Dxa };
                        dataCellProps.Append(dataCellMargin);
                        dataCell.TableCellProperties = dataCellProps;

                        dataRow.Append(dataCell);
                    }
                    table.Append(dataRow);
                }
            }
            else
            {
                // Eğer veri yoksa boş bir satır ekle
                var emptyRow = new TableRow();
                for (int i = 0; i < headers.Length; i++)
                {
                    var emptyCell = new TableCell();
                    var emptyParagraph = new Paragraph();
                    var emptyRun = new Run();
                    var emptyText = new Text("");

                    var emptyRunProps = new RunProperties();
                    emptyRunProps.Append(new FontSize() { Val = "18" }); // Artırıldı
                    emptyRun.RunProperties = emptyRunProps;

                    emptyRun.Append(emptyText);
                    emptyParagraph.Append(emptyRun);

                    var emptyParaProps = new ParagraphProperties();
                    emptyParaProps.Append(new SpacingBetweenLines() { After = "60" });
                    emptyParagraph.ParagraphProperties = emptyParaProps;

                    emptyCell.Append(emptyParagraph);

                    var emptyCellProps = new TableCellProperties();
                    emptyCellProps.Append(new TableCellWidth { Type = TableWidthUnitValues.Pct, Width = (5000 / headers.Length).ToString() });
                    emptyCellProps.Append(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center });
                    var emptyCellMargin = new TableCellMargin();
                    emptyCellMargin.TopMargin = new TopMargin() { Width = "50", Type = TableWidthUnitValues.Dxa };
                    emptyCellMargin.BottomMargin = new BottomMargin() { Width = "50", Type = TableWidthUnitValues.Dxa };
                    emptyCellMargin.LeftMargin = new LeftMargin() { Width = "50", Type = TableWidthUnitValues.Dxa };
                    emptyCellMargin.RightMargin = new RightMargin() { Width = "50", Type = TableWidthUnitValues.Dxa };
                    emptyCellProps.Append(emptyCellMargin);
                    emptyCell.TableCellProperties = emptyCellProps;

                    emptyRow.Append(emptyCell);
                }
                table.Append(emptyRow);
            }
            
            body.Append(table);
            body.Append(new Paragraph()); // Add space after table
        }

        private void AddCoverPage(MainDocumentPart mainPart, Body body, ProposalExportDto proposalData, Proposal? proposalEntity)
        {
            AddCoverHeaderImage(mainPart, body);
            AddCoverSpacer(body, 180);
            AddCoverLogo(mainPart, body);
            AddCoverSpacer(body, 2000);
            AddCoverTitle(body, "TEKLİF & SATIŞ SÖZLEŞMESİ");
            AddCoverSpacer(body, 6000); // Footer'ı sayfanın en altına itmek için çok fazla boşluk
            AddCoverFooter(body, proposalData, proposalEntity);
        }

        private void AddCoverText(Body body, string text, int fontSize, string colorHex, bool bold)
        {
            var paragraph = new Paragraph(new ParagraphProperties
            {
                Justification = new Justification() { Val = JustificationValues.Center },
                SpacingBetweenLines = new SpacingBetweenLines() { After = "200" }
            });

            var run = new Run();
            var props = new RunProperties
            {
                FontSize = new FontSize() { Val = (fontSize * 2).ToString() },
                Color = new Color() { Val = colorHex }
            };
            if (bold)
                props.Append(new Bold());

            run.RunProperties = props;
            run.Append(new Text(text));
            paragraph.Append(run);
            body.Append(paragraph);
        }

        private void AddCoverTitle(Body body, string text)
        {
            var paragraph = new Paragraph(new ParagraphProperties
            {
                Justification = new Justification() { Val = JustificationValues.Center },
                SpacingBetweenLines = new SpacingBetweenLines() { After = "0", Before = "0" },
                Indentation = new Indentation() { Left = "200" }
            });

            var run = new Run();
            var props = new RunProperties
            {
                FontSize = new FontSize() { Val = "56" },
                Color = new Color() { Val = "3c5ba9" },
            };
            // Bold kaldırıldı - daha ince görünüm için

            run.RunProperties = props;
            run.Append(new Text(text));
            paragraph.Append(run);
            body.Append(paragraph);
        }

        private void AddCoverSpacer(Body body, int heightTwips)
        {
            var spacer = new Paragraph();
            spacer.ParagraphProperties = new ParagraphProperties
            {
                SpacingBetweenLines = new SpacingBetweenLines() { After = heightTwips.ToString() }
            };
            spacer.Append(new Run(new Text(" ")));
            body.Append(spacer);
        }

        private void AddPageBreak(Body body)
        {
            var breakParagraph = new Paragraph(new Run(new Break() { Type = BreakValues.Page }));
            body.Append(breakParagraph);
        }

        private void AddCoverLogo(MainDocumentPart mainPart, Body body)
        {
            using var logoStream = GetEmbeddedResourceStream("SO.Infrastructure.Assets.arlentus_logo.png");
            if (logoStream == null) return;

            var imagePart = mainPart.AddImagePart(ImagePartType.Png);
            logoStream.Position = 0;
            imagePart.FeedData(logoStream);
            var relationshipId = mainPart.GetIdOfPart(imagePart);

            long width = 2000000L;
            long height = 700000L;

            var drawing = new DocumentFormat.OpenXml.Wordprocessing.Drawing(
                new DW.Inline(
                    new DW.Extent { Cx = width, Cy = height },
                    new DW.EffectExtent { LeftEdge = 0L, TopEdge = 0L, RightEdge = 0L, BottomEdge = 0L },
                    new DW.DocProperties { Id = (UInt32Value)1U, Name = "Cover Logo" },
                    new DW.NonVisualGraphicFrameDrawingProperties(new A.GraphicFrameLocks { NoChangeAspect = true }),
                    new A.Graphic(
                        new A.GraphicData(
                            new PIC.Picture(
                                new PIC.NonVisualPictureProperties(
                                    new PIC.NonVisualDrawingProperties { Id = (UInt32Value)0U, Name = "arlentus_logo.png" },
                                    new PIC.NonVisualPictureDrawingProperties()),
                                new PIC.BlipFill(
                                    new A.Blip { Embed = relationshipId },
                                    new A.Stretch(new A.FillRectangle())),
                                new PIC.ShapeProperties(
                                    new A.Transform2D(
                                        new A.Offset { X = 0L, Y = 0L },
                                        new A.Extents { Cx = width, Cy = height }),
                                    new A.PresetGeometry(new A.AdjustValueList()) { Preset = A.ShapeTypeValues.Rectangle })
                            )
                        )
                        { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" }
                    )
                )
                {
                    DistanceFromTop = (UInt32Value)0U,
                    DistanceFromBottom = (UInt32Value)0U,
                    DistanceFromLeft = (UInt32Value)0U,
                    DistanceFromRight = (UInt32Value)0U
                }
            );

            var paragraph = new Paragraph(new ParagraphProperties
            {
                Justification = new Justification() { Val = JustificationValues.Right },
                SpacingBetweenLines = new SpacingBetweenLines() { After = "0", Before = "600" },
                Indentation = new Indentation() { Left = "0", Right = "600" }
            });
            paragraph.Append(new Run(drawing));
            body.Append(paragraph);
        }

        private Stream? GetEmbeddedResourceStream(string resourceName) =>
            typeof(DocumentExportService).Assembly.GetManifestResourceStream(resourceName);

        private void AddCoverFooter(Body body, ProposalExportDto proposalData, Proposal? proposalEntity)
        {
            
            var footerContainer = new Paragraph(new ParagraphProperties
            {
                Justification = new Justification() { Val = JustificationValues.Right },
                SpacingBetweenLines = new SpacingBetweenLines() { After = "0", Before = "0" },
                Indentation = new Indentation() { Left = "0", Right = "360" }
            });

            // İsim - En büyük ve kalın
            var nameRun = new Run();
            var nameProps = new RunProperties
            {
                FontSize = new FontSize() { Val = "24" },
                Color = new Color() { Val = "808080" } // Gri renk
            };
            nameProps.Append(new Bold());
            nameRun.RunProperties = nameProps;
            nameRun.Append(new Text("Şahan Tahtalıoğlu"));
            footerContainer.Append(nameRun);
            footerContainer.Append(new Break()); // Satır sonu

            // Email - Orta boyut
            var emailRun = new Run();
            var emailProps = new RunProperties
            {
                FontSize = new FontSize() { Val = "18" },
                Color = new Color() { Val = "808080" } // Gri renk
            };
            emailRun.RunProperties = emailProps;
            emailRun.Append(new Text("stahtalioglu@arlentus.com"));
            footerContainer.Append(emailRun);
            footerContainer.Append(new Break()); // Satır sonu

            // Teklif Tarihi - En küçük, aynı paragrafta daha az boşluk için
            var proposalDate = proposalData.ProposalDate != default(DateTime) 
                ? proposalData.ProposalDate.ToString("dd.MM.yyyy") 
                : DateTime.Now.ToString("dd.MM.yyyy");
            var dateRun = new Run();
            var dateProps = new RunProperties
            {
                FontSize = new FontSize() { Val = "16" },
                Color = new Color() { Val = "808080" } // Gri renk
            };
            dateRun.RunProperties = dateProps;
            dateRun.Append(new Text(proposalDate));
            footerContainer.Append(dateRun);

            body.Append(footerContainer);
        }

        private void AddCoverHeaderImage(MainDocumentPart mainPart, Body body)
        {
            using var headerStream = GetEmbeddedResourceStream("SO.Infrastructure.Assets.cover_header.png");
            if (headerStream == null) return;

            var imagePart = mainPart.AddImagePart(ImagePartType.Png);
            headerStream.Position = 0;
            imagePart.FeedData(headerStream);
            var relationshipId = mainPart.GetIdOfPart(imagePart);

            long width = 12000000L;
            long height = 1500000L;

            var drawing = new DocumentFormat.OpenXml.Wordprocessing.Drawing(
                new DW.Inline(
                    new DW.Extent { Cx = width, Cy = height },
                    new DW.EffectExtent { LeftEdge = 0L, TopEdge = 0L, RightEdge = 0L, BottomEdge = 0L },
                    new DW.DocProperties { Id = (UInt32Value)2U, Name = "Cover Header" },
                    new DW.NonVisualGraphicFrameDrawingProperties(new A.GraphicFrameLocks { NoChangeAspect = true }),
                    new A.Graphic(
                        new A.GraphicData(
                            new PIC.Picture(
                                new PIC.NonVisualPictureProperties(
                                    new PIC.NonVisualDrawingProperties { Id = (UInt32Value)1U, Name = "cover_header.png" },
                                    new PIC.NonVisualPictureDrawingProperties()),
                                new PIC.BlipFill(
                                    new A.Blip { Embed = relationshipId },
                                    new A.Stretch(new A.FillRectangle())),
                                new PIC.ShapeProperties(
                                    new A.Transform2D(
                                        new A.Offset { X = 0L, Y = 0L },
                                        new A.Extents { Cx = width, Cy = height }),
                                    new A.PresetGeometry(new A.AdjustValueList()) { Preset = A.ShapeTypeValues.Rectangle })
                            )
                        )
                        { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" }
                    )
                )
                {
                    DistanceFromTop = (UInt32Value)0U,
                    DistanceFromBottom = (UInt32Value)0U,
                    DistanceFromLeft = (UInt32Value)0U,
                    DistanceFromRight = (UInt32Value)0U
                }
            );

            var paragraph = new Paragraph(new ParagraphProperties
            {
                Justification = new Justification() { Val = JustificationValues.Center },
                SpacingBetweenLines = new SpacingBetweenLines() { After = "0", Before = "0" }
            });
            paragraph.Append(new Run(drawing));
            body.Append(paragraph);
        }

        private void AddCoverSectionBreak(Body body)
        {
            var sectionProps = new SectionProperties(
                new SectionType { Val = SectionMarkValues.NextPage },
                new PageMargin
                {
                    Top = 0,
                    Bottom = 720,
                    Left = 0,
                    Right = 0,
                    Header = 0,
                    Footer = 720,
                    Gutter = 0
                });

            var paragraph = new Paragraph(new ParagraphProperties(sectionProps));
            body.Append(paragraph);
        }

        private void EnsureDefaultSectionProperties(MainDocumentPart mainPart, Body body)
        {
            var defaultSectionProps = new SectionProperties(
                new PageMargin
                {
                    Top = 720,
                    Bottom = 720,
                    Left = 720,
                    Right = 720,
                    Header = 720,
                    Footer = 720,
                    Gutter = 0
                },
                new PageNumberType
                {
                    Start = 1
                });

            AttachHeaderLogo(mainPart, defaultSectionProps);
            AttachFooterIcon(mainPart, defaultSectionProps);
            body.Append(defaultSectionProps);
        }

        private void AttachFooterIcon(MainDocumentPart mainPart, SectionProperties sectionProps)
        {
            using var footerStream = GetEmbeddedResourceStream("SO.Infrastructure.Assets.footer_icon.png");
            if (footerStream == null) return;

            var footerPart = mainPart.AddNewPart<FooterPart>();
            var imagePart = footerPart.AddImagePart(ImagePartType.Png);
            footerStream.Position = 0;
            imagePart.FeedData(footerStream);
            var relId = footerPart.GetIdOfPart(imagePart);

            long width = 3000000L;
            long height = 2000000L;

            var paragraph = new Paragraph(new ParagraphProperties
            {
                Justification = new Justification() { Val = JustificationValues.Left },
                SpacingBetweenLines = new SpacingBetweenLines() { After = "0", Before = "0" },
                Indentation = new Indentation() { Left = "0", FirstLine = "0" }
            });

            paragraph.Append(new Run(CreateFooterAnchorDrawing(relId, width, height)));

            var footer = new Footer();
            footer.Append(paragraph);

            // Sağ alt metin bloğu
            var infoParagraph = new Paragraph(new ParagraphProperties
            {
                Justification = new Justification() { Val = JustificationValues.Right },
                SpacingBetweenLines = new SpacingBetweenLines() { After = "0", Before = "0" },
                Indentation = new Indentation() { Left = "0", Right = "200" }
            });

            // Üst satır: arlentus.com
            var websiteRun = new Run(new Text("arlentus.com"));
            websiteRun.RunProperties = new RunProperties
            {
                Color = new Color() { Val = "0085D3" },
                Bold = new Bold(),
                FontSize = new FontSize() { Val = "18" }
            };
            infoParagraph.Append(websiteRun);
            infoParagraph.Append(new Break());

            // Alt satır: adres ve iletişim
            AppendLabeledFooterLine(infoParagraph, "A: ", "ODTÜ Teknokent Ostim Merkezi Uzayçağı Cad.");
            AppendLabeledFooterLine(infoParagraph, "", "1308 Sk. No:6/Z-17 Yenimahalle/ Ankara");
            AppendLabeledFooterLine(infoParagraph, "T: ", "+90 312 394 0869  ", false);
            AppendLabeledFooterLine(infoParagraph, "F: ", "+90 312 394 0889  ", false);

            footer.Append(infoParagraph);

            var pageNumberParagraph = new Paragraph(new ParagraphProperties
            {
                Justification = new Justification() { Val = JustificationValues.Right },
                SpacingBetweenLines = new SpacingBetweenLines() { After = "0", Before = "120" },
                Indentation = new Indentation() { Left = "0", Right = "200" }
            });

            var baseRunProps = new RunProperties
            {
                Color = new Color() { Val = "808080" },
                FontSize = new FontSize() { Val = "18" }
            };

            Run CloneStyledRun(string value)
            {
                var run = new Run(new Text(value));
                run.RunProperties = (RunProperties)baseRunProps.CloneNode(true);
                return run;
            }

            pageNumberParagraph.Append(CloneStyledRun("Page "));

            var currentPageField = new SimpleField() { Instruction = " PAGE " };
            var pageRun = CloneStyledRun("1");
            currentPageField.Append(pageRun);
            pageNumberParagraph.Append(currentPageField);

            pageNumberParagraph.Append(CloneStyledRun(" / "));

            var totalPagesField = new SimpleField() { Instruction = " SECTIONPAGES " };
            var totalRun = CloneStyledRun("1");
            totalPagesField.Append(totalRun);
            pageNumberParagraph.Append(totalPagesField);

            footer.Append(pageNumberParagraph);

            footerPart.Footer = footer;
            footerPart.Footer.Save();

            sectionProps.RemoveAllChildren<FooterReference>();
            sectionProps.Append(new FooterReference { Type = HeaderFooterValues.Default, Id = mainPart.GetIdOfPart(footerPart) });
        }

        private DocumentFormat.OpenXml.Wordprocessing.Drawing CreateFooterAnchorDrawing(string relationshipId, long width, long height)
        {
            return new DocumentFormat.OpenXml.Wordprocessing.Drawing(
                new DW.Anchor(
                    new DW.SimplePosition { X = 0L, Y = 0L },
                    new DW.HorizontalPosition(
                        new DW.HorizontalAlignment("left"))
                    { RelativeFrom = DW.HorizontalRelativePositionValues.Page },
                    new DW.VerticalPosition(
                        new DW.VerticalAlignment("bottom"))
                    { RelativeFrom = DW.VerticalRelativePositionValues.Page },
                    new DW.Extent { Cx = width, Cy = height },
                    new DW.EffectExtent { LeftEdge = 0L, TopEdge = 0L, RightEdge = 0L, BottomEdge = 0L },
                    new DW.WrapNone(),
                    new DW.DocProperties { Id = (UInt32Value)5U, Name = "Footer Icon" },
                    new DW.NonVisualGraphicFrameDrawingProperties(new A.GraphicFrameLocks { NoChangeAspect = true }),
                    new A.Graphic(
                        new A.GraphicData(
                            new PIC.Picture(
                                new PIC.NonVisualPictureProperties(
                                    new PIC.NonVisualDrawingProperties { Id = (UInt32Value)2U, Name = "footer_icon.png" },
                                    new PIC.NonVisualPictureDrawingProperties()),
                                new PIC.BlipFill(
                                    new A.Blip { Embed = relationshipId },
                                    new A.Stretch(new A.FillRectangle())),
                                new PIC.ShapeProperties(
                                    new A.Transform2D(
                                        new A.Offset { X = 0L, Y = 0L },
                                        new A.Extents { Cx = width, Cy = height }),
                                    new A.PresetGeometry(new A.AdjustValueList()) { Preset = A.ShapeTypeValues.Rectangle })
                            )
                        )
                        { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" }
                    )
                )
                {
                    DistanceFromTop = 0U,
                    DistanceFromBottom = 0U,
                    DistanceFromLeft = 0U,
                    DistanceFromRight = 0U,
                    SimplePos = false,
                    RelativeHeight = (UInt32Value)1U,
                    BehindDoc = false,
                    Locked = false,
                    LayoutInCell = false,
                    AllowOverlap = false
                });
        }

        private void AttachHeaderLogo(MainDocumentPart mainPart, SectionProperties sectionProps)
        {
            using var headerStream = TryGetCustomHeaderLogoStream() ?? GetEmbeddedResourceStream("SO.Infrastructure.Assets.arlentus_logo.png");
            if (headerStream == null) return;

            var headerPart = mainPart.AddNewPart<HeaderPart>();
            var imagePart = headerPart.AddImagePart(ImagePartType.Png);
            headerStream.Position = 0;
            imagePart.FeedData(headerStream);
            var relId = headerPart.GetIdOfPart(imagePart);

            long width = 1500000L; // Yaklaşık 4cm genişlik
            long height = 500000L; // Orantılı yükseklik

            var paragraph = new Paragraph(new ParagraphProperties
            {
                Justification = new Justification() { Val = JustificationValues.Right },
                SpacingBetweenLines = new SpacingBetweenLines() { After = "0", Before = "0" },
                Indentation = new Indentation() { Left = "0", Right = "1800" } // Biraz daha içeriden hizalama
            });

            paragraph.Append(new Run(CreateHeaderAnchorDrawing(relId, width, height)));

            var header = new Header();
            header.Append(paragraph);
            headerPart.Header = header;
            headerPart.Header.Save();

            sectionProps.RemoveAllChildren<HeaderReference>();
            sectionProps.Append(new HeaderReference { Type = HeaderFooterValues.Default, Id = mainPart.GetIdOfPart(headerPart) });
        }

        private DocumentFormat.OpenXml.Wordprocessing.Drawing CreateHeaderAnchorDrawing(string relationshipId, long width, long height)
        {
            return new DocumentFormat.OpenXml.Wordprocessing.Drawing(
                new DW.Anchor(
                    new DW.SimplePosition { X = 0L, Y = 0L },
                    new DW.HorizontalPosition(
                        new DW.HorizontalAlignment("right"))
                    { RelativeFrom = DW.HorizontalRelativePositionValues.Page },
                    new DW.VerticalPosition(
                        new DW.VerticalAlignment("top"))
                    { RelativeFrom = DW.VerticalRelativePositionValues.Page },
                    new DW.Extent { Cx = width, Cy = height },
                    new DW.EffectExtent { LeftEdge = 0L, TopEdge = 0L, RightEdge = 0L, BottomEdge = 0L },
                    new DW.WrapNone(),
                    new DW.DocProperties { Id = (UInt32Value)6U, Name = "Header Logo" },
                    new DW.NonVisualGraphicFrameDrawingProperties(new A.GraphicFrameLocks { NoChangeAspect = true }),
                    new A.Graphic(
                        new A.GraphicData(
                            new PIC.Picture(
                                new PIC.NonVisualPictureProperties(
                                    new PIC.NonVisualDrawingProperties { Id = (UInt32Value)3U, Name = "header_logo.png" },
                                    new PIC.NonVisualPictureDrawingProperties()),
                                new PIC.BlipFill(
                                    new A.Blip { Embed = relationshipId },
                                    new A.Stretch(new A.FillRectangle())),
                                new PIC.ShapeProperties(
                                    new A.Transform2D(
                                        new A.Offset { X = 0L, Y = 0L },
                                        new A.Extents { Cx = width, Cy = height }),
                                    new A.PresetGeometry(new A.AdjustValueList()) { Preset = A.ShapeTypeValues.Rectangle })
                            )
                        )
                        { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" }
                    )
                )
                {
                    DistanceFromTop = 1000000U, // Biraz daha aşağıda
                    DistanceFromBottom = 0U,
                    DistanceFromLeft = 0U,
                    DistanceFromRight = 900000U, // Biraz daha sola kaydır
                    SimplePos = false,
                    RelativeHeight = (UInt32Value)1U,
                    BehindDoc = false,
                    Locked = false,
                    LayoutInCell = false,
                    AllowOverlap = false
                });
        }

        private Stream? TryGetCustomHeaderLogoStream()
        {
            var fileName = "Ekran görüntüsü 2025-11-26 025945-Photoroom.png";
            var baseDirectory = AppContext.BaseDirectory;
            var possiblePaths = new List<string>
            {
                Path.Combine(baseDirectory, "wwwroot", "images", fileName),
                Path.Combine(baseDirectory, "images", fileName),
                Path.Combine(baseDirectory, fileName)
            };

            foreach (var path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    return File.OpenRead(path);
                }
            }

            return null;
        }

        private void AppendLabeledFooterLine(Paragraph paragraph, string label, string value, bool appendBreakAfter = true)
        {
            if (!string.IsNullOrEmpty(label))
            {
                var labelRun = new Run(new Text(label));
                labelRun.RunProperties = new RunProperties
                {
                    Color = new Color() { Val = "0085D3" },
                    Bold = new Bold(),
                    FontSize = new FontSize() { Val = "16" }
                };
                paragraph.Append(labelRun);
            }

            var valueRun = new Run(new Text(value));
            valueRun.RunProperties = new RunProperties
            {
                Color = new Color() { Val = "6E6E6E" },
                FontSize = new FontSize() { Val = "16" }
            };

            paragraph.Append(valueRun);
            if (appendBreakAfter)
            {
                paragraph.Append(new Break());
            }
        }

        // New Export All methods
        public async Task<byte[]> ExportDashboardToExcelAsync(DashboardStatisticsDto dashboardData)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Dashboard Statistics");
            csv.AppendLine("Metric,Value");
            csv.AppendLine($"Draft Proposals,{dashboardData.DraftProposalsCount}");
            csv.AppendLine($"Sent Proposals,{dashboardData.SentProposalsCount}");
            csv.AppendLine($"Approved Proposals,{dashboardData.ApprovedProposalsCount}");
            csv.AppendLine($"Rejected Proposals,{dashboardData.RejectedProposalsCount}");
            csv.AppendLine($"Cancelled Proposals,{dashboardData.CancelledProposalsCount}");
            csv.AppendLine($"Total Proposals,{dashboardData.DraftProposalsCount + dashboardData.SentProposalsCount + dashboardData.ApprovedProposalsCount + dashboardData.RejectedProposalsCount + dashboardData.CancelledProposalsCount}");
            csv.AppendLine($"Total Revenue,{dashboardData.TotalRevenue:C}");
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportProposalsToExcelAsync(List<ListProposal> proposals)
        {
            var csv = new StringBuilder();
            csv.AppendLine("ID,Proposal Name,Status,Created Date,Prepared By");
            
            foreach (var proposal in proposals)
            {
                csv.AppendLine($"{proposal.Id},{proposal.ProposalName},{proposal.Status},{proposal.CreatedDate:yyyy-MM-dd},{proposal.PreparedBy ?? ""}");
            }
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportAccountsToExcelAsync(List<ListAccount> accounts)
        {
            var csv = new StringBuilder();
            csv.AppendLine("ID,Company Name,Contact Person,Email,Phone,Is Active,Created Date");
            
            foreach (var account in accounts)
            {
                csv.AppendLine($"{account.Id},{account.CompanyName},{account.ContactPerson},{account.Email},{account.PhoneNumber ?? ""},{account.IsActive},{account.CreatedDate:yyyy-MM-dd}");
            }
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportAllDataToExcelAsync(DashboardStatisticsDto dashboardData, List<ListProposal> proposals, List<ListAccount> accounts)
        {
            var csv = new StringBuilder();
            
            // Dashboard Statistics
            csv.AppendLine("=== DASHBOARD STATISTICS ===");
            csv.AppendLine("Metric,Value");
            csv.AppendLine($"Draft Proposals,{dashboardData.DraftProposalsCount}");
            csv.AppendLine($"Sent Proposals,{dashboardData.SentProposalsCount}");
            csv.AppendLine($"Approved Proposals,{dashboardData.ApprovedProposalsCount}");
            csv.AppendLine($"Rejected Proposals,{dashboardData.RejectedProposalsCount}");
            csv.AppendLine($"Cancelled Proposals,{dashboardData.CancelledProposalsCount}");
            csv.AppendLine($"Total Proposals,{dashboardData.DraftProposalsCount + dashboardData.SentProposalsCount + dashboardData.ApprovedProposalsCount + dashboardData.RejectedProposalsCount + dashboardData.CancelledProposalsCount}");
            csv.AppendLine($"Total Revenue,{dashboardData.TotalRevenue:C}");
            csv.AppendLine();
            
            // Proposals
            csv.AppendLine("=== PROPOSALS ===");
            csv.AppendLine("ID,Proposal Name,Status,Created Date,Prepared By");
            foreach (var proposal in proposals)
            {
                csv.AppendLine($"{proposal.Id},{proposal.ProposalName},{proposal.Status},{proposal.CreatedDate:yyyy-MM-dd},{proposal.PreparedBy ?? ""}");
            }
            csv.AppendLine();
            
            // Accounts
            csv.AppendLine("=== ACCOUNTS ===");
            csv.AppendLine("ID,Company Name,Contact Person,Email,Phone,Is Active,Created Date");
            foreach (var account in accounts)
            {
                csv.AppendLine($"{account.Id},{account.CompanyName},{account.ContactPerson},{account.Email},{account.PhoneNumber ?? ""},{account.IsActive},{account.CreatedDate:yyyy-MM-dd}");
            }
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        // PDF Export methods (placeholder implementations)
        public async Task<byte[]> ExportProposalToPdfAsync(Guid proposalId)
        {
            // TODO: Implement PDF export using iTextSharp or similar library
            throw new NotImplementedException("PDF export will be implemented in the next phase");
        }

        public async Task<byte[]> ExportDashboardToPdfAsync(DashboardStatisticsDto dashboardData)
        {
            // TODO: Implement PDF export using iTextSharp or similar library
            throw new NotImplementedException("PDF export will be implemented in the next phase");
        }

        public async Task<byte[]> ExportProposalsToPdfAsync(List<ListProposal> queries)
        {
            // TODO: Implement PDF export using iTextSharp or similar library
            throw new NotImplementedException("PDF export will be implemented in the next phase");
        }

        // CSV Export methods
        public async Task<byte[]> ExportProposalsToCsvAsync(List<ListProposal> proposals)
        {
            var csv = new StringBuilder();
            csv.AppendLine("ID,Proposal Name,Status,Created Date,Prepared By");
            
            foreach (var proposal in proposals)
            {
                csv.AppendLine($"{proposal.Id},{proposal.ProposalName},{proposal.Status},{proposal.CreatedDate:yyyy-MM-dd},{proposal.PreparedBy ?? ""}");
            }
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportAccountsToCsvAsync(List<ListAccount> accounts)
        {
            var csv = new StringBuilder();
            csv.AppendLine("ID,Company Name,Contact Person,Email,Phone,Is Active,Created Date");
            
            foreach (var account in accounts)
            {
                csv.AppendLine($"{account.Id},{account.CompanyName},{account.ContactPerson},{account.Email},{account.PhoneNumber ?? ""},{account.IsActive},{account.CreatedDate:yyyy-MM-dd}");
            }
            
            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        public async Task<byte[]> ExportAllProposalsToWordAsync(List<Guid> proposalIds)
        {
            using var memoryStream = new MemoryStream();
            using var wordDocument = WordprocessingDocument.Create(memoryStream, WordprocessingDocumentType.Document);
            
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = new Document();
            var body = mainPart.Document.AppendChild(new Body());

            // Title with improved styling
            AddTitle(body, "ALL PROPOSALS REPORT");

            // Get proposals data
            var proposals = await _context.Proposals
                .Include(p => p.Account)
                .Where(p => proposalIds.Contains(p.Id))
                .ToListAsync();

            // Create table data
            var headers = new[] { "Proposal Name", "Company", "Prepared By", "Date", "Status", "Amount" };
            var rows = proposals.Select(p => new[]
            {
                p.ProposalName ?? "",
                p.Account?.CompanyName ?? "",
                p.PreparedBy ?? "",
                p.ProposalDate.ToString("dd.MM.yyyy"),
                p.Status.ToString(),
                p.TotalAmount.ToString("N2") + " " + (p.Currency ?? "USD")
            }).ToList();

            // Use improved table method
            AddTable(body, headers, rows);

            wordDocument.Save();
            return memoryStream.ToArray();
        }

        public async Task<byte[]> ExportAllProposalsToExcelAsync(List<Guid> proposalIds)
        {
            // Get proposals data
            var proposals = await _context.Proposals
                .Include(p => p.Account)
                .Where(p => proposalIds.Contains(p.Id))
                .Select(p => new ListProposal
                {
                    Id = p.Id,
                    ProposalName = p.ProposalName,
                    CompanyName = p.Account != null ? p.Account.CompanyName : "",
                    PreparedBy = p.PreparedBy,
                    ProposalDate = p.ProposalDate,
                    Status = p.Status.ToString(),
                    TotalAmount = p.TotalAmount,
                    CreatedDate = p.CreatedDate
                })
                .ToListAsync();

            return await ExportProposalsToExcelAsync(proposals);
        }

        // Corporate full export (steps 1-7)
        public async Task<byte[]> ExportCorporateProposalToWordAsync(Guid proposalId)
        {
            // Load all corporate data
            var proposal = await _context.Proposals.Include(p => p.Account).FirstOrDefaultAsync(p => p.Id == proposalId);
            var summary = await _context.CorporateProposalSummaries
                .Include(s => s.BusinessObjectives)
                .FirstOrDefaultAsync(s => s.ProposalId == proposalId);
            var initiatorSponsors = await _context.CorporateInitiatorSponsors.Where(x => x.ProposalId == proposalId).ToListAsync();
            var customers = await _context.CorporateCustomerBeneficiaries.Where(x => x.ProposalId == proposalId).ToListAsync();
            var deliverables = await _context.CorporateFinalDeliverables.Where(x => x.ProposalId == proposalId).ToListAsync();
            var approach = await _context.CorporateProjectApproaches.FirstOrDefaultAsync(x => x.ProposalId == proposalId);
            var timeframes = await _context.CorporateProjectTimeframes.Where(x => x.ProposalId == proposalId).ToListAsync();
            var resources = await _context.CorporateResourceRequirements.Where(x => x.ProposalId == proposalId).ToListAsync();
            var successCriteria = await _context.CorporateSuccessCriterias.FirstOrDefaultAsync(x => x.ProposalId == proposalId);
            var csf = await _context.CorporateCriticalSuccessFactors.Where(x => x.ProposalId == proposalId).ToListAsync();

            using var memoryStream = new MemoryStream();
            using var wordDocument = WordprocessingDocument.Create(memoryStream, WordprocessingDocumentType.Document);
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = new Document();
            var body = mainPart.Document.AppendChild(new Body());

            // Cover
            AddTitle(body, "KURUMSAL PROJE TEKLİFİ");
            AddParagraph(body, $"Teklif Adı: {proposal?.ProposalName ?? "-"}");
            AddParagraph(body, $"Müşteri: {proposal?.Account?.CompanyName ?? "-"}");
            AddParagraph(body, $"Tarih: {proposal?.ProposalDate:dd.MM.yyyy}");

            // 1. Proje Özeti
            AddSectionTitle(body, "1. Proje Özeti");
            if (!string.IsNullOrWhiteSpace(summary?.ProjectDescription))
                AddParagraph(body, summary.ProjectDescription);
            if (!string.IsNullOrWhiteSpace(summary?.StatementOfNeedOrOpportunity))
            {
                AddParagraph(body, "İhtiyaç / Fırsat:");
                AddParagraph(body, summary.StatementOfNeedOrOpportunity);
            }
            if (summary?.BusinessObjectives?.Any() == true)
            {
                var rows = summary.BusinessObjectives.Select(o => new[] { o.Objective ?? "", o.AlignmentWithStrategicInitiatives ?? "" }).ToList();
                AddTable(body, new[] { "Hedef", "Stratejik Uyum" }, rows);
            }

            // 2. Başlatıcı / Sponsor
            AddSectionTitle(body, "2. Proje Başlatıcısı / Sponsor");
            if (initiatorSponsors.Any())
            {
                var rows = initiatorSponsors.Select(i => new[] { i.Role ?? "", i.Name ?? "", i.Responsibilities ?? "" }).ToList();
                AddTable(body, new[] { "Rol", "İsim", "Sorumluluklar" }, rows);
            }

            // 3. Müşteriler ve Nihai Teslimatlar
            AddSectionTitle(body, "3. Müşteriler ve Faydalanıcılar");
            if (customers.Any())
            {
                var rows = customers.Select(c => new[] { c.CustomerOrBeneficiary ?? "", c.NeedsAndConcern ?? "" }).ToList();
                AddTable(body, new[] { "Müşteri / Faydalanıcı", "İhtiyaç & Endişeler" }, rows);
            }
            AddSectionTitle(body, "Nihai Teslimatlar");
            if (deliverables.Any())
            {
                var rows = deliverables.Select(d => new[] { d.Deliverable ?? "", d.Description ?? "", d.PlannedCompletionDate?.ToString("dd.MM.yyyy") ?? "" }).ToList();
                AddTable(body, new[] { "Teslimat", "Açıklama", "Planlanan Tarih" }, rows);
            }

            // 4. Proje Yaklaşımı
            AddSectionTitle(body, "4. Proje Yaklaşımı");
            if (!string.IsNullOrWhiteSpace(approach?.Phasing)) { AddParagraph(body, "Aşamalandırma:"); AddParagraph(body, approach.Phasing); }
            if (!string.IsNullOrWhiteSpace(approach?.OutsourcingPlans)) { AddParagraph(body, "Dış Kaynak Planları:"); AddParagraph(body, approach.OutsourcingPlans); }
            if (!string.IsNullOrWhiteSpace(approach?.Interoperability)) { AddParagraph(body, "Birlikte Çalışabilirlik:"); AddParagraph(body, approach.Interoperability); }
            if (timeframes.Any())
            {
                var rows = timeframes.Select(t => new[] { t.Activity ?? "", t.Date?.ToString("dd.MM.yyyy") ?? "", t.Rationale ?? "" }).ToList();
                AddTable(body, new[] { "Aktivite", "Tarih", "Gerekçe" }, rows);
            }

            // 5. Kaynak Gereksinimleri
            AddSectionTitle(body, "5. Kaynak Gereksinimleri");
            if (resources.Any())
            {
                var rows = resources.Select(r => new[] { r.Resource ?? "", r.Description ?? "" }).ToList();
                AddTable(body, new[] { "Kaynak", "Açıklama" }, rows);
            }

            // 6. Başarı Kriterleri
            AddSectionTitle(body, "6. Başarı Kriterleri");
            if (!string.IsNullOrWhiteSpace(successCriteria?.Criteria))
                AddParagraph(body, successCriteria.Criteria);

            // 7. Kritik Başarı Faktörleri
            AddSectionTitle(body, "7. Kritik Başarı Faktörleri");
            if (csf.Any())
            {
                var rows = csf.Select(x => new[] { x.Factor ?? "", x.Description ?? "" }).ToList();
                AddTable(body, new[] { "Faktör", "Açıklama" }, rows);
            }

            wordDocument.Save();
            return memoryStream.ToArray();
        }

        private async Task<bool> HasCorporateDataAsync(Guid proposalId)
        {
            return await _context.CorporateProposalSummaries.AnyAsync(x => x.ProposalId == proposalId)
                || await _context.CorporateInitiatorSponsors.AnyAsync(x => x.ProposalId == proposalId)
                || await _context.CorporateCustomerBeneficiaries.AnyAsync(x => x.ProposalId == proposalId)
                || await _context.CorporateFinalDeliverables.AnyAsync(x => x.ProposalId == proposalId)
                || await _context.CorporateProjectApproaches.AnyAsync(x => x.ProposalId == proposalId)
                || await _context.CorporateProjectTimeframes.AnyAsync(x => x.ProposalId == proposalId)
                || await _context.CorporateResourceRequirements.AnyAsync(x => x.ProposalId == proposalId)
                || await _context.CorporateSuccessCriterias.AnyAsync(x => x.ProposalId == proposalId)
                || await _context.CorporateCriticalSuccessFactors.AnyAsync(x => x.ProposalId == proposalId);
        }
    }
}

