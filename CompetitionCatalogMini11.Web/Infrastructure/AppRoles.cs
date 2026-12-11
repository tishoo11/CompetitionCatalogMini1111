namespace CompetitionCatalogMini11.Web.Infrastructure
{
    // Роли в приложението
    public static class AppRoles
    {
        // Организаторът добавя, редактира и изтрива състезания
        public const string Organizer = "Organizer";

        // Ученикът само разглежда каталога (роля по подразбиране при регистрация)
        public const string Student = "Student";

        public static readonly string[] All = { Organizer, Student };
    }
}
