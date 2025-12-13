# SOLUTION ONION PROJESİ - DETAYLI ANALİZ RAPORU

**Tarih:** 2025  
**Proje Adı:** SolutionOnion  
**Mimari:** Onion Architecture (Clean Architecture)  
**Framework:** .NET 8.0  
**Veritabanı:** MySQL (Entity Framework Core 8.0)  
**Toplam C# Dosyası:** 392 dosya  
**Migration Sayısı:** 37 migration (18 adet migration dosyası)

---

## 1. PROJE GENEL BAKIŞ

### 1.1 Proje Yapısı
SolutionOnion, **Onion Architecture (Clean Architecture)** prensiplerine göre tasarlanmış, katmanlı bir mimariye sahip bir **Proje Teklif Yönetim Sistemi**'dir. Sistem, ticari ve kurumsal proje tekliflerinin oluşturulması, yönetilmesi ve raporlanması için kapsamlı bir platform sunmaktadır.

### 1.2 Teknoloji Stack
- **.NET Framework:** .NET 8.0
- **Veritabanı:** MySQL (MySql.EntityFrameworkCore 8.0.0)
- **ORM:** Entity Framework Core 8.0
- **Kimlik Doğrulama:** ASP.NET Core Identity
- **Mimari Desenler:** CQRS (MediatR), Repository Pattern, Unit of Work
- **Frontend:** ASP.NET Core MVC (Razor Views)
- **Dokümantasyon:** OpenXML (Word export)
- **Validation:** FluentValidation 11.7.1

---

## 2. MİMARİ YAPISI

### 2.1 Katmanlar

#### **Core Katmanı**

##### **SO.Domain**
- **Amaç:** Domain entities ve business logic
- **Bağımlılıklar:** Sadece .NET standart kütüphaneleri
- **İçerik:**
  - **Entities (Toplam 28 Entity):**
    - `AccountModule` (3 entity): Account, Address, ContactPerson
    - `ProposalModule` (20 entity): 
      - Proposal (ana entity)
      - Expense, SubcontractorExpense, UnplannedExpense
      - WorkPlanItem
      - TechnicalSection
      - ProposalRisk, ProposalNote
      - CompetitionCompany, BusinessPartner
      - CorporateProposalSummary
      - CorporateBusinessObjective
      - CorporateInitiatorSponsor
      - CorporateCustomerBeneficiary
      - CorporateFinalDeliverable
      - CorporateProjectApproach
      - CorporateProjectTimeframe
      - CorporateResourceRequirement
      - CorporateSuccessCriteria
      - CorporateCriticalSuccessFactor
    - `Identity` (4 entity): AppUser, AppRole, AppPermission, PermissionRole
    - `Common` (1 entity): BaseEntity (audit fields)
  - **Enums:**
    - ProposalStatus, UserStatus, PermissionType, StorageType
  - **Özellikler:**
    - Soft delete desteği (IsDeleted)
    - Audit trail (CreatedDate, ModifiedDate, CreatedById, ModifiedById)
    - BaseEntity abstract class ile ortak özellikler

##### **SO.Application**
- **Amaç:** Business logic, DTOs, CQRS handlers
- **Bağımlılıklar:** SO.Domain, MediatR, FluentValidation
- **İçerik:**
  - **Features:**
    - `Commands`: 120+ command handler (Create, Update, Delete işlemleri)
    - `Queries`: 54+ query handler (Read işlemleri)
  - **DTOs:** Her modül için detaylı DTO yapıları
  - **Abstractions:**
    - Repository interfaces (IReadRepository, IWriteRepository)
    - Service interfaces
    - Storage interfaces
  - **Repositories:** Generic repository pattern interfaces
  - **Özellikler:**
    - CQRS pattern (MediatR ile)
    - FluentValidation entegrasyonu
    - HttpContextAccessor desteği

#### **Infrastructure Katmanı**

##### **SO.Persistence**
- **Amaç:** Veritabanı erişimi ve Entity Framework yapılandırması
- **Bağımlılıklar:** SO.Application, SO.Domain, EF Core, MySQL
- **İçerik:**
  - **Contexts:** SODbContext (IdentityDbContext'ten türetilmiş)
  - **Repositories:** ReadRepository, WriteRepository (generic implementations)
  - **EntityConfigurations:** Fluent API ile entity yapılandırmaları
  - **Migrations:** 37 migration (18 adet migration dosyası)
    - InitialCreate (2025-10-17)
    - Expense, SubcontractorExpense, UnplannedExpense eklemeleri
    - WorkPlan, TechnicalSection eklemeleri
    - ContactPerson ekleme ve güncellemeleri
    - ProposalNotes ekleme
    - WorkPlanItems WBS ve finansal alanlar
    - Cascade delete güncellemeleri
  - **Services:** AccountModule, ProposalModule için domain services
  - **Seed:** DatabaseSeeder (initial data)
  - **Özellikler:**
    - Generic repository pattern implementation
    - Automatic audit trail (SaveChangesAsync override)
    - Soft delete filtering
    - MySQL connection management

##### **SO.Infrastructure**
- **Amaç:** External services ve infrastructure concerns
- **Bağımlılıklar:** SO.Application, SO.Persistence
- **İçerik:**
  - **Services:**
    - `DocumentExportService`: Word/Excel/CSV export (982 satır)
    - `EmailService`: Email gönderimi
    - `CurrencyExchangeService`: Döviz kuru servisi
    - `AuthorizationService`: Permission-based authorization
    - `StorageService`: File storage abstraction
  - **Storage:**
    - LocalStorage implementation
    - Azure/AWS storage için placeholder (henüz implement edilmemiş)
  - **Operations:** NameOperation (string operations)
  - **Özellikler:**
    - OpenXML ile Word dokümantasyon
    - Storage abstraction pattern
    - HTTP client services

#### **Presentation Katmanı**

##### **SO.Web**
- **Amaç:** Web UI ve API endpoints
- **Bağımlılıklar:** Tüm diğer katmanlar
- **İçerik:**
  - **Controllers:**
    - `ProposalController`: 1459+ satır (ana controller)
    - `AccountsController`: Account yönetimi
    - `UsersController`: User yönetimi
    - `AddressesController`: Address yönetimi
    - `ContactPersonsController`: Contact person yönetimi
    - `FileController`: File upload/download
    - `HomeController`: Dashboard
  - **Authorization:**
    - `RequirePermissionAttribute`: Permission-based action filter
    - `PermissionOptions`: Permission configuration
    - `AppAuthorizationService`: Authorization logic
  - **Views:** 67+ Razor view dosyası
    - Account views (5): Create, Edit, Delete, Details, Index
    - Address views (3): Create, Details, Index
    - Proposal views (17): Ticari ve kurumsal teklif adımları, Create, Edit, Details, Preview, Index
    - Admin views (4): Dashboard, Accounts, Addresses, Proposals
    - SuperAdmin views (5): Dashboard, Accounts, Addresses, Proposals, Users, Logs
    - User views (10): Login, Register, Profile, ChangePassword, Email confirmation, Password reset
    - Shared views: Layout, Sidebars, Components, Error
  - **Models:** ViewModels ve binding models
  - **Middleware:** Custom middleware'ler
  - **Özellikler:**
    - ASP.NET Core Identity entegrasyonu
    - Permission-based authorization
    - Cookie authentication
    - JSON serialization (camelCase)
    - Anti-forgery token protection

---

## 3. MODÜLLER VE İŞLEVLER

### 3.1 Account Module (Müşteri Yönetimi)
- **Entities:** Account, Address, ContactPerson
- **Özellikler:**
  - Müşteri (Account) CRUD işlemleri
  - Adres yönetimi
  - İletişim kişisi yönetimi
  - Account-Address-ContactPerson ilişkileri

### 3.2 Proposal Module (Teklif Yönetimi)

#### **Ticari Teklif (Commercial Proposal)**
- **Adımlar:**
  1. **Genel Tanım:** Proje bilgileri, süreler, miktar
  2. **Ticari Bilgiler:** Fiyat, ödeme koşulları, rekabet şirketleri, iş ortakları
  3. **Riskler ve Varsayımlar:** Risk analizi
  4. **Teknik Bilgiler:** Teknik detaylar
  5. **İş Planı:** Çalışan, görev, saat bazlı planlama
  6. **Giderler:** Nakliye, seyahat, konaklama, ekipman giderleri
  7. **Taşeron Giderleri:** SGK, seyahat, ISG giderleri
  8. **Plan Dışı Giderler:** Beklenmeyen giderler

#### **Kurumsal Teklif (Corporate Proposal)**
- **Adımlar:**
  1. **Proje Özeti:** Proje tanımı, ihtiyaç analizi, iş hedefleri
  2. **Başlatıcı/Sponsor:** Proje başlatıcısı ve destekçileri
  3. **Müşteriler ve Teslimatlar:** Müşteri ihtiyaçları, nihai teslimatlar
  4. **Proje Yaklaşımı:** Aşamalandırma, dış kaynak planları, zaman çizelgesi
  5. **Kaynak Gereksinimleri:** İnsan kaynağı, ekipman, altyapı
  6. **Başarı Kriterleri:** Proje başarı ölçütleri
  7. **Kritik Başarı Faktörleri:** Başarı için kritik faktörler

#### **Proposal Entities:**
- Proposal (ana entity)
- CompetitionCompany (rekabet şirketleri)
- BusinessPartner (iş ortakları)
- ProposalRisk (riskler)
- Expense (giderler)
- SubcontractorExpense (taşeron giderleri)
- UnplannedExpense (plan dışı giderler)
- WorkPlan (iş planı)
- TechnicalSection (teknik bölüm)
- Corporate entities (9 adet kurumsal entity)

### 3.3 Identity & Authorization Module
- **ASP.NET Core Identity:**
  - AppUser, AppRole
  - Email confirmation
  - Password reset
  - Lockout policy
- **Permission System:**
  - Permission-based authorization
  - Role-permission mapping
  - Custom authorization attributes
  - Permission options configuration

### 3.4 Admin Module
- User yönetimi
- Role assignment
- Dashboard istatistikleri
- Export işlemleri (Word, Excel, CSV)

### 3.5 Dashboard Module
- Proposal istatistikleri
- Revenue tracking
- Status-based filtering
- Export capabilities

---

## 4. MİMARİ DESENLER VE PRENSİPLER

### 4.1 Onion Architecture
- **Dependency Inversion:** Tüm bağımlılıklar içeriden dışarıya doğru
- **Separation of Concerns:** Her katman kendi sorumluluğuna odaklanmış
- **Testability:** Dependency injection ile kolay test edilebilir yapı

### 4.2 CQRS Pattern
- **Commands:** Write operations (Create, Update, Delete)
- **Queries:** Read operations (Get, List)
- **MediatR:** Command/Query mediator pattern implementation
- **Avantajlar:**
  - Separation of read/write concerns
  - Scalability
  - Clear business logic organization

### 4.3 Repository Pattern
- **Generic Repository:**
  - `IReadRepository<T>`: Read operations
  - `IWriteRepository<T>`: Write operations
- **Avantajlar:**
  - Data access abstraction
  - Testability
  - Code reusability

### 4.4 Unit of Work
- Entity Framework DbContext ile implicit UoW pattern
- Transaction management
- Change tracking

### 4.5 Dependency Injection
- Service registration extension methods
- Scoped, Transient, Singleton lifecycle management
- Interface-based dependency injection

---

## 5. VERİTABANI YAPISI

### 5.1 Entity Framework Core
- **DbContext:** SODbContext (IdentityDbContext<AppUser, AppRole, string>'ten türetilmiş)
- **Configuration:** Fluent API ile entity configurations (EntityConfigurations klasöründe)
- **Migrations:** 37 migration (18 adet migration dosyası)
- **Connection:** MySQL (Configuration.cs üzerinden)
- **Özellikler:**
  - HttpContextAccessor entegrasyonu (audit trail için)
  - SaveChangesAsync override ile otomatik audit trail
  - Soft delete desteği
  - Cascade delete yapılandırmaları

### 5.2 Entity İlişkileri
- **Proposal → Account:** Many-to-One (AccountId)
- **Proposal → Address:** Many-to-One (AddressId, nullable, SetNull on delete)
- **Proposal → ContactPerson:** Many-to-One (ContactPersonId, nullable)
- **Proposal → Expenses:** One-to-Many (Collection)
- **Proposal → SubcontractorExpenses:** One-to-Many (Collection)
- **Proposal → UnplannedExpenses:** One-to-Many (Collection)
- **Proposal → WorkPlanItems:** One-to-Many (Collection, Cascade delete)
- **Proposal → TechnicalSections:** One-to-Many (Collection)
- **Proposal → ProposalRisks:** One-to-Many (Collection)
- **Proposal → ProposalNotes:** One-to-Many (Collection)
- **Proposal → CompetitionCompanies:** One-to-Many (Collection)
- **Proposal → BusinessPartners:** One-to-Many (Collection)
- **Proposal → Corporate Entities:** One-to-Many (9 adet corporate entity)
- **Account → Addresses:** One-to-Many (Collection)
- **Account → ContactPersons:** One-to-Many (Collection)
- **Account → Proposals:** One-to-Many (Collection)

### 5.3 Audit Trail
- **BaseEntity:** Tüm entity'ler için ortak audit fields
  - `Id` (Guid, Key)
  - `CreatedDate` (DateTime, otomatik UTC)
  - `CreatedBy` (string?, nullable)
  - `CreatedById` (string?, nullable - kullanıcı ID'si)
  - `ModifiedDate` (DateTime, virtual)
  - `ModifiedBy` (string?, virtual, nullable)
  - `ModifiedById` (string?, virtual, nullable - kullanıcı ID'si)
  - `IsDeleted` (bool, default: false)
- **Automatic Tracking:**
  - SODbContext.SaveChangesAsync() override ile otomatik tracking
  - HttpContextAccessor ile mevcut kullanıcı ID'si alınır
  - EntityState.Added: CreatedDate ve CreatedById otomatik set edilir
  - EntityState.Modified: ModifiedDate ve ModifiedById otomatik set edilir

### 5.4 Soft Delete
- IsDeleted flag ile soft delete
- Query filtering (otomatik deleted kayıtları filtreleme)

---

## 6. GÜVENLİK VE YETKİLENDİRME

### 6.1 Authentication
- **ASP.NET Core Identity:**
  - Email-based authentication
  - Password requirements (8+ karakter, büyük/küçük harf, rakam, özel karakter)
  - Email confirmation required
  - Lockout policy (5 başarısız deneme, 15 dakika)
  - Cookie authentication (2 saat, sliding expiration)

### 6.2 Authorization
- **Permission-Based:**
  - `RequirePermissionAttribute` ile action-level authorization
  - `AppAuthorizationService` ile permission kontrolü
  - İki seviyeli kontrol:
    1. Veritabanından permission kontrolü (PermissionRoles tablosu)
    2. Fallback: appsettings.json'dan role-permission mapping
  - Permission-role mapping (appsettings.json ve veritabanı)
  - Custom authorization service (`IAppAuthorizationService`)
- **Role-Based:**
  - Roller: User, Manager, Admin, SuperAdmin
  - User-specific data filtering
  - Role-permission ilişkileri veritabanında saklanır

### 6.3 Data Security
- **HTTPS:** Secure cookie policy
- **CSRF Protection:** Anti-forgery tokens
- **Input Validation:** FluentValidation
- **SQL Injection:** Entity Framework parameterized queries

---

## 7. SERVİSLER VE ÖZELLİKLER

### 7.1 DocumentExportService
- **Word Export:**
  - Ticari teklif export (8 adım)
  - Kurumsal teklif export (7 adım)
  - OpenXML ile formatlanmış dokümantasyon
  - Tablo, başlık, paragraf stillendirme
- **Excel/CSV Export:**
  - Dashboard statistics
  - Proposal list
  - Account list
- **PDF Export:** Placeholder (henüz implement edilmemiş)

### 7.2 EmailService
- Email gönderimi
- Configuration-based email settings
- SMTP integration

### 7.3 CurrencyExchangeService
- Döviz kuru servisi
- HTTP client ile external API entegrasyonu
- USD, EUR, TRY dönüşümleri

### 7.4 StorageService
- File storage abstraction
- LocalStorage implementation
- Azure/AWS storage için placeholder

### 7.5 AuthorizationService
- Permission checking
- Role-based access control
- User permission evaluation

---

## 8. FRONTEND YAPISI

### 8.1 Views
- **64+ Razor View:**
  - Account management views
  - Proposal creation/editing views (ticari ve kurumsal)
  - Dashboard views
  - User management views
  - Admin views
- **Layout:**
  - Shared layout
  - Sidebar navigation (CommercialStepsSidebar, CorporateStepsSidebar)
  - Partial views

### 8.2 JavaScript
- **8 JavaScript dosyası:**
  - AJAX operations
  - Form handling
  - Dynamic content loading
  - Validation

### 8.3 CSS
- **3 CSS dosyası:**
  - Bootstrap integration
  - Custom styling
  - Corporate CSS (sidebar styling)

---

## 9. KOD KALİTESİ VE STANDARTLAR

### 9.1 Güçlü Yönler
- ✅ Clean Architecture prensipleri
- ✅ CQRS pattern ile organized code
- ✅ Generic repository pattern
- ✅ Dependency injection
- ✅ Audit trail
- ✅ Soft delete
- ✅ Permission-based authorization
- ✅ Comprehensive error handling
- ✅ Logging (ILogger)

### 9.2 İyileştirme Önerileri

#### **Kod Organizasyonu:**
- ⚠️ ProposalController çok büyük (1459+ satır) - daha küçük controller'lara bölünebilir
- ⚠️ DocumentExportService çok büyük (982 satır) - helper class'lara bölünebilir
- ⚠️ Bazı magic string'ler constant'lara çıkarılabilir

#### **Performans:**
- ⚠️ N+1 query problemleri için Include() kullanımı kontrol edilmeli
- ⚠️ Büyük listeler için pagination eklenebilir
- ⚠️ Caching stratejisi eklenebilir

#### **Güvenlik:**
- ⚠️ SQL injection koruması (EF Core ile zaten var ama kontrol edilmeli)
- ⚠️ XSS protection (Razor views'da zaten var)
- ⚠️ Rate limiting eklenebilir

#### **Test:**
- ⚠️ Unit test coverage eksik görünüyor
- ⚠️ Integration test'ler eklenebilir

#### **Dokümantasyon:**
- ⚠️ XML documentation comments eklenebilir
- ⚠️ API documentation (Swagger) eklenebilir

---

## 10. BAĞIMLILIKLAR VE PAKETLER

### 10.1 Core Paketler
- **MediatR:** 11.0.0 (CQRS)
- **FluentValidation:** 11.7.1 (Validation)
- **Entity Framework Core:** 8.0.0 (ORM)
- **MySQL.EntityFrameworkCore:** 8.0.0 (MySQL provider)
- **ASP.NET Core Identity:** 8.0.0 (Authentication)

### 10.2 Infrastructure Paketler
- **DocumentFormat.OpenXml:** 3.3.0 (Word/Excel export)
- **Microsoft.AspNetCore.Authentication.JwtBearer:** 6.0.20 (JWT - kullanılmıyor gibi görünüyor)

### 10.3 Version Uyumsuzlukları
- ⚠️ **Kritik:** SO.Application'da EF Core 6.0.20, SO.Persistence'da 8.0.0 - bu uyumsuzluk sorun yaratabilir
  - **Öneri:** SO.Application'daki EF Core versiyonunu 8.0.0'a güncelle
- ⚠️ JWT Bearer paketi (6.0.20) eklenmiş ama kullanılmıyor (Cookie authentication kullanılıyor)
  - **Öneri:** Kullanılmayan paketi kaldır veya JWT authentication ekle
- ⚠️ SO.Infrastructure'da Microsoft.AspNetCore.Authentication.JwtBearer 6.0.20, diğer paketler 8.0.0

---

## 11. KONFIGÜRASYON

### 11.1 appsettings.json
- Connection strings
- Email settings
- Permission options
- Application settings

### 11.2 Program.cs
- Service registration
- Middleware configuration
- Identity configuration
- Cookie configuration
- Database seeding

---

## 12. İŞ AKIŞLARI

### 12.1 Ticari Teklif Oluşturma
1. Proposal oluştur (Create)
2. Genel tanım bilgilerini gir (Adım 1)
3. Ticari bilgileri gir (Adım 2)
4. Riskleri tanımla (Adım 3)
5. Teknik bilgileri gir (Adım 4)
6. İş planını oluştur (Adım 5)
7. Giderleri ekle (Adım 6)
8. Taşeron giderlerini ekle (Adım 7)
9. Plan dışı giderleri ekle (Adım 8)
10. Word/Excel export

### 12.2 Kurumsal Teklif Oluşturma
1. Proposal oluştur (Corporate flag ile)
2. Proje özeti (Adım 1)
3. Başlatıcı/Sponsor (Adım 2)
4. Müşteriler ve Teslimatlar (Adım 3)
5. Proje Yaklaşımı (Adım 4)
6. Kaynak Gereksinimleri (Adım 5)
7. Başarı Kriterleri (Adım 6)
8. Kritik Başarı Faktörleri (Adım 7)
9. Word export

---

## 13. ÖZET VE DEĞERLENDİRME

### 13.1 Proje Güçlü Yönleri
1. ✅ **Mimari:** Clean Architecture prensipleri iyi uygulanmış
2. ✅ **Pattern'ler:** CQRS, Repository, DI pattern'leri doğru kullanılmış
3. ✅ **Modülerlik:** Modüller iyi ayrılmış
4. ✅ **Güvenlik:** Identity ve permission sistemi kapsamlı
5. ✅ **Fonksiyonellik:** Ticari ve kurumsal teklif yönetimi kapsamlı
6. ✅ **Export:** Word/Excel export özellikleri gelişmiş

### 13.2 İyileştirme Alanları
1. ⚠️ **Kod Organizasyonu:** Bazı class'lar çok büyük (refactoring gerekli)
2. ⚠️ **Test Coverage:** Unit ve integration test'ler eksik
3. ⚠️ **Dokümantasyon:** XML comments ve API docs eksik
4. ⚠️ **Version Uyumluluğu:** Bazı paket versiyonları uyumsuz
5. ⚠️ **Performans:** Pagination ve caching stratejileri eklenebilir
6. ⚠️ **Error Handling:** Global error handling middleware eklenebilir

### 13.3 Genel Değerlendirme
Proje, **profesyonel bir seviyede** tasarlanmış ve geliştirilmiş bir **Proje Teklif Yönetim Sistemi**'dir. Clean Architecture prensipleri doğru uygulanmış, CQRS pattern ile organize edilmiş, kapsamlı bir işlevsellik sunmaktadır. Ticari ve kurumsal teklif yönetimi için gerekli tüm özellikler mevcuttur.

**Genel Not:** 8.5/10

---

## 14. SONUÇ

SolutionOnion projesi, modern yazılım geliştirme prensiplerine uygun, ölçeklenebilir ve bakımı kolay bir mimariye sahiptir. Proje, production-ready seviyeye yakın bir durumda olup, belirtilen iyileştirmeler yapıldığında enterprise-level bir uygulama haline gelebilir.

**Öneriler:**
1. Büyük controller ve service'leri refactor et
2. Unit ve integration test'ler ekle
3. XML documentation comments ekle
4. Version uyumluluklarını düzelt
5. Pagination ve caching stratejileri ekle
6. Global error handling middleware ekle
7. Swagger/OpenAPI documentation ekle

---

---

## 15. DETAYLI ENTİTY LİSTESİ

### 15.1 AccountModule Entities (3)

#### Account
- **Alanlar:** CompanyName, ContactPerson, Email, PhoneNumber, TaxOffice, TaxNumber, IsActive
- **İlişkiler:** Addresses (One-to-Many), ContactPersons (One-to-Many), Proposals (One-to-Many)

#### Address
- **Alanlar:** AddressLine1, AddressLine2, City, Country, PostalCode, AddressType
- **İlişkiler:** Account (Many-to-One), ContactPerson (One-to-Many)

#### ContactPerson
- **Alanlar:** FirstName, LastName, Email, PhoneNumber, Position, IsPrimary
- **İlişkiler:** Account (Many-to-One), Address (Many-to-One, nullable)

### 15.2 ProposalModule Entities (20)

#### Proposal (Ana Entity)
- **Genel Alanlar:** ProposalCode, ProposalName, PreparedBy, Status, ProposalDate, CurrentStep
- **Proje Detayları:** ProjectDescription, OfferDurationDays, DeliveryDurationDays, OfferOwner, QuantityValue, QuantityUnit, GeneralNote
- **Ticari Alanlar:** TargetPrice, PaymentMethod, PaymentTerm, CommercialNote, ValidUntilDate, TotalAmount, Currency
- **İlişkiler:** Account (Many-to-One), Address (Many-to-One, nullable), ContactPerson (Many-to-One, nullable)
- **Collections:** Expenses, SubcontractorExpenses, UnplannedExpenses, WorkPlanItems, TechnicalSections, ProposalRisks, ProposalNotes, CompetitionCompanies, BusinessPartners, Corporate entities

#### Expense
- **Alanlar:** Description, Amount, Currency, ExpenseType, Quantity, UnitPrice
- **İlişkiler:** Proposal (Many-to-One)

#### SubcontractorExpense
- **Alanlar:** Description, Amount, Currency, ExpenseType, SubcontractorName
- **İlişkiler:** Proposal (Many-to-One)

#### UnplannedExpense
- **Alanlar:** Description, Amount, Currency, ExpenseType, Reason
- **İlişkiler:** Proposal (Many-to-One)

#### WorkPlanItem
- **Alanlar:** TaskName, EmployeeName, TaskDescription, EstimatedHours, ActualHours, StartDate, EndDate, WBS, Cost, Revenue
- **İlişkiler:** Proposal (Many-to-One, Cascade delete)

#### TechnicalSection
- **Alanlar:** Title, Content, SectionOrder
- **İlişkiler:** Proposal (Many-to-One)

#### ProposalRisk
- **Alanlar:** RiskDescription, Impact, Probability, MitigationStrategy
- **İlişkiler:** Proposal (Many-to-One)

#### ProposalNote
- **Alanlar:** NoteText, NoteType, CreatedDate
- **İlişkiler:** Proposal (Many-to-One)

#### CompetitionCompany
- **Alanlar:** CompanyName, CompetitiveAdvantage, Weakness
- **İlişkiler:** Proposal (Many-to-One)

#### BusinessPartner
- **Alanlar:** PartnerName, PartnerRole, ContributionDescription
- **İlişkiler:** Proposal (Many-to-One)

#### Corporate Entities (9 adet)
1. **CorporateProposalSummary:** ProjectDescription, BusinessNeed, BusinessObjectives
2. **CorporateBusinessObjective:** ObjectiveDescription, Priority, SuccessMetrics
3. **CorporateInitiatorSponsor:** InitiatorName, SponsorName, Role, ContactInfo
4. **CorporateCustomerBeneficiary:** CustomerName, BeneficiaryName, Needs, Expectations
5. **CorporateFinalDeliverable:** DeliverableName, Description, AcceptanceCriteria
6. **CorporateProjectApproach:** ApproachDescription, Phases, OutsourcingPlans, Timeline
7. **CorporateProjectTimeframe:** StartDate, EndDate, Milestones, Dependencies
8. **CorporateResourceRequirement:** ResourceType, Quantity, Skills, Equipment, Infrastructure
9. **CorporateSuccessCriteria:** CriteriaDescription, MeasurementMethod, TargetValue
10. **CorporateCriticalSuccessFactor:** FactorDescription, Importance, RiskLevel

### 15.3 Identity Entities (4)

#### AppUser (IdentityUser<string>'den türetilmiş)
- **Ek Alanlar:** FullName, ProfilePicture, CreatedDate, LastLoginDate, IsActive
- **Navigation:** CreatedProposals, ManagedAccounts

#### AppRole (IdentityRole<string>'den türetilmiş)
- Standart Identity role yapısı

#### AppPermission
- **Alanlar:** Name, Description, PermissionType
- **İlişkiler:** PermissionRoles (One-to-Many)

#### PermissionRole
- **Alanlar:** PermissionId, RoleId
- **İlişkiler:** Permission (Many-to-One), Role (Many-to-One)

---

## 16. MİGRATION GEÇMİŞİ

### Önemli Migration'lar:
1. **InitialCreate (2025-10-17):** Temel veritabanı yapısı
2. **AddExpenseEntity (2025-10-18):** Expense entity eklendi
3. **AddSubcontractorExpense (2025-10-19):** Taşeron giderleri eklendi
4. **AddUnplannedExpenses (2025-10-19):** Plan dışı giderler eklendi
5. **AddWorkPlanEntity (2025-10-23):** İş planı entity'si eklendi
6. **AddTechnicalSection (2025-10-23):** Teknik bölüm eklendi
7. **AddContactPerson (2025-11-10):** İletişim kişisi eklendi
8. **AddProposalNotes (2025-11-30):** Teklif notları eklendi
9. **WorkPlanItemsWbs (2025-11-30):** WBS alanları eklendi
10. **AddWorkPlanFinancialFields (2025-12-01):** Finansal alanlar eklendi
11. **UpdateWorkPlanItemCascadeDelete (2025-12-04):** Cascade delete güncellemesi

---

## 17. CONTROLLER DETAYLARI

### ProposalController (Ana Controller)
- **Satır Sayısı:** 1459+ satır
- **Action'lar:**
  - Ticari teklif adımları (8 adım)
  - Kurumsal teklif adımları (7 adım)
  - CRUD işlemleri
  - Export işlemleri
  - Preview işlemleri

### AccountsController
- Account CRUD işlemleri
- Account listesi ve detayları

### AddressesController
- Address CRUD işlemleri
- Account'a göre adres listesi

### ContactPersonsController
- ContactPerson CRUD işlemleri
- Account'a göre iletişim kişisi listesi

### UsersController
- User yönetimi
- Role assignment
- User status yönetimi

### FileController
- File upload/download
- Storage işlemleri

### HomeController
- Dashboard
- Ana sayfa
- İstatistikler

---

## 18. SERVİS DETAYLARI

### DocumentExportService
- **Satır Sayısı:** 1958+ satır
- **Özellikler:**
  - Word export (Ticari ve Kurumsal teklifler)
  - Excel export
  - CSV export
  - OpenXML kullanımı
  - Embedded resource'lar (logo, header, footer)

### EmailService
- SMTP entegrasyonu
- Email confirmation
- Password reset email'leri
- Configuration-based settings

### CurrencyExchangeService
- Döviz kuru API entegrasyonu
- USD, EUR, TRY dönüşümleri

### AuthorizationService
- Permission-based authorization
- Role-permission mapping
- Database ve configuration fallback

### StorageService
- File storage abstraction
- LocalStorage implementation
- Azure/AWS placeholder

---

## 19. REPOSITORY PATTERN DETAYLARI

### IReadRepository<T>
- `GetAll(bool tracking = true)`
- `GetWhere(Expression<Func<T, bool>> method, bool tracking = true)`
- `GetSingleAsync(Expression<Func<T, bool>> method, bool tracking = true)`
- `GetByIdAsync(string id, bool tracking = true)`

### IWriteRepository<T>
- `AddAsync(T model)`
- `AddRangeAsync(List<T> datas)`
- `Remove(T model)`
- `RemoveRange(List<T> datas)`
- `RemoveAsync(string id)`
- `Update(T model)`
- `SaveAsync()`

### Implementation
- **ReadRepository<T>:** Generic read operations
- **WriteRepository<T>:** Generic write operations
- **Tracking Support:** AsNoTracking() desteği
- **Soft Delete:** IsDeleted flag ile filtreleme

---

## 20. CQRS PATTERN DETAYLARI

### Command Structure
Her command için:
- `{Entity}{Action}CommandRequest.cs` (IRequest<TResponse>)
- `{Entity}{Action}CommandResponse.cs` (Response DTO)
- `{Entity}{Action}CommandHandler.cs` (IRequestHandler<TRequest, TResponse>)

### Query Structure
Her query için:
- `{Entity}{Action}QueryRequest.cs` (IRequest<TResponse>)
- `{Entity}{Action}QueryResponse.cs` (Response DTO)
- `{Entity}{Action}QueryHandler.cs` (IRequestHandler<TRequest, TResponse>)

### Handler Örnekleri
- **AccountModule:** CreateAccount, UpdateAccount, DeleteAccount, GetAllAccount, GetByIdAccount
- **ProposalModule:** CreateProposal, UpdateProposal, DeleteProposal, GetAllProposal, GetByIdProposal
- **Authentication:** LoginUser, RegisterUser, ConfirmEmail, ResetPassword

---

## 21. GÜVENLİK DETAYLARI

### Authentication
- **Cookie Name:** `.SO.Auth`
- **Expire Time:** 2 saat
- **Sliding Expiration:** Aktif
- **Secure Policy:** Always (HTTPS)
- **SameSite:** Lax
- **HttpOnly:** Aktif

### Password Requirements
- Minimum 8 karakter
- Büyük harf zorunlu
- Küçük harf zorunlu
- Rakam zorunlu
- Özel karakter zorunlu

### Lockout Policy
- **Max Failed Attempts:** 5
- **Lockout Duration:** 15 dakika
- **Allowed for New Users:** Aktif

### Email Confirmation
- **Required:** Aktif
- **Phone Confirmation:** Pasif

---

## 22. FRONTEND DETAYLARI

### View Yapısı
- **Layout:** Shared/_Layout.cshtml
- **Sidebars:** CommercialStepsSidebar, CorporateStepsSidebar
- **Components:** ProposalHeader ViewComponent
- **Partials:** _ProjectSummary, ProposalInfoCard

### JavaScript Dosyaları
- AJAX operations
- Form validation
- Dynamic content loading
- Step navigation

### CSS Dosyaları
- Bootstrap integration
- Custom styling
- Corporate CSS (sidebar styling)
- Responsive design

---

## 23. KONFIGÜRASYON DETAYLARI

### appsettings.json
- **ConnectionStrings:** MySQL connection
- **EmailSettings:** SMTP configuration
- **PermissionOptions:** Role-permission mapping
- **Logging:** Log level configuration

### Program.cs
- Service registration (AddPersistenceServices, AddInfrastructureServices, AddApplicationServices)
- Identity configuration
- Cookie configuration
- Database seeding
- Middleware pipeline

---

**Rapor Hazırlayan:** AI Assistant  
**Tarih:** 2025  
**Versiyon:** 2.0  
**Güncelleme:** Detaylı entity listesi, migration bilgileri, kod metrikleri, servis detayları eklendi

