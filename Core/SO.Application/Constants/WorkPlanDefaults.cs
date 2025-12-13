using System.Collections.Generic;

namespace SO.Application.Constants
{
    public static class WorkPlanDefaults
    {
        public static readonly IReadOnlyList<WorkPlanRootDefinition> RootDefinitions =
            new List<WorkPlanRootDefinition>
            {
                new("ELEC_AUTOMATION", "Elektrik ve Otomasyon"),
                new("MECH_DESIGN", "Mekanik Tasarım"),
                new("ELECTRONIC_PCB", "Elektronik Kart Tasarım"),
                new("SOFTWARE_DEV", "Bilgisayar Yazılımı"),
                new("SYSTEM_INTEGRATION", "Sistem Entegrasyonu")
            };

        public static readonly IReadOnlyList<WorkPlanRoleDefinition> RoleDefinitions =
            new List<WorkPlanRoleDefinition>
            {
                new("PROJECT_MANAGER", "Proje Yöneticisi", 1850m),
                new("ELEC_ENGINEER", "Elektrik ve Otomasyon Mühendisi", 1650m),
                new("MECH_ENGINEER", "Mekanik Tasarım Uzmanı", 1600m),
                new("PCB_DEVELOPER", "Elektronik Kart Geliştiricisi", 1550m),
                new("SOFTWARE_ENGINEER", "Yazılım Mühendisi", 1700m),
                new("SYSTEM_INTEGRATOR", "Sistem Entegrasyon Lideri", 1750m),
                new("FIELD_ENGINEER", "Saha Mühendisi", 1400m),
                new("TECHNICAL_WRITER", "Teknik Dokümantasyon Uzmanı", 1300m)
            };
    }

    public record WorkPlanRootDefinition(string Key, string Title);

    public record WorkPlanRoleDefinition(string Key, string Label, decimal DefaultRate);
}

