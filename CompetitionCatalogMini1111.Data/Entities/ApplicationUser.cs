using Microsoft.AspNetCore.Identity;

namespace CompetitionCatalogMini1111.Data.Entities
{
    // Потребител на сайта (ASP.NET Core Identity) с добавено поле за трите имена
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
