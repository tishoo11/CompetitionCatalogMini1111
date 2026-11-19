using CompetitionCatalogMini1111.Data.Entities;

namespace CompetitionCatalogMini1111.Data
{
    public static class DemoData
    {
        public static void Seed(CompetitionDbContext db)
        {
            SeedSubjects(db);

            // Ако вече има състезания или участници, не добавяме нищо повторно
            if (db.Competitions.Any() || db.Participants.Any())
            {
                return;
            }

            var math = db.Subjects.First(s => s.Name == "Математика");
            var informatics = db.Subjects.First(s => s.Name == "Информатика");
            var physics = db.Subjects.First(s => s.Name == "Физика");
            var bulgarian = db.Subjects.First(s => s.Name == "Български език и литература");

            var mathOlympiad = new Competition
            {
                CompetitionId = Guid.NewGuid(),
                Name = "Олимпиада по математика – общински кръг",
                Date = new DateTime(2026, 12, 12),
                Location = "Математическа гимназия – Бургас",
                Description = "Общински кръг за ученици от 8. до 12. клас.",
                SubjectId = math.SubjectId
            };

            var itOlympiad = new Competition
            {
                CompetitionId = Guid.NewGuid(),
                Name = "Олимпиада по информационни технологии – областен кръг",
                Date = new DateTime(2027, 1, 23),
                Location = "Професионална гимназия по електроника – Пловдив",
                Description = "Защита на собствен проект пред жури.",
                SubjectId = informatics.SubjectId
            };

            var codingContest = new Competition
            {
                CompetitionId = Guid.NewGuid(),
                Name = "Състезание по програмиране „Код 2027“",
                Date = new DateTime(2027, 2, 20),
                Location = "Технически университет – София",
                Description = "Отборно състезание по алгоритми, отбори до 3 ученици.",
                SubjectId = informatics.SubjectId
            };

            var bulgarianOlympiad = new Competition
            {
                CompetitionId = Guid.NewGuid(),
                Name = "Олимпиада по български език и литература",
                Date = new DateTime(2027, 1, 10),
                Location = "Средно училище – Варна",
                SubjectId = bulgarian.SubjectId
            };

            var physicsContest = new Competition
            {
                CompetitionId = Guid.NewGuid(),
                Name = "Състезание по физика „Млад изследовател“",
                Date = new DateTime(2027, 3, 14),
                Location = "Природо-математическа гимназия – Русе",
                Description = "Експериментални задачи и кратък теоретичен тест.",
                SubjectId = physics.SubjectId
            };

            db.Competitions.AddRange(mathOlympiad, itOlympiad, codingContest, bulgarianOlympiad, physicsContest);

            var maria = new Participant
            {
                ParticipantId = Guid.NewGuid(),
                FullName = "Мария Петрова",
                Email = "maria.petrova@example.com",
                School = "Математическа гимназия – Бургас"
            };

            var georgi = new Participant
            {
                ParticipantId = Guid.NewGuid(),
                FullName = "Георги Иванов",
                Email = "georgi.ivanov@example.com",
                School = "Професионална гимназия по електроника – Пловдив"
            };

            var elena = new Participant
            {
                ParticipantId = Guid.NewGuid(),
                FullName = "Елена Димитрова",
                Email = "elena.dimitrova@example.com"
            };

            db.Participants.AddRange(maria, georgi, elena);

            db.Registrations.AddRange(
                new Registration
                {
                    CompetitionId = mathOlympiad.CompetitionId,
                    ParticipantId = maria.ParticipantId,
                    RegistrationDate = DateTime.Now
                },
                new Registration
                {
                    CompetitionId = itOlympiad.CompetitionId,
                    ParticipantId = georgi.ParticipantId,
                    RegistrationDate = DateTime.Now
                },
                new Registration
                {
                    CompetitionId = codingContest.CompetitionId,
                    ParticipantId = georgi.ParticipantId,
                    RegistrationDate = DateTime.Now
                },
                new Registration
                {
                    CompetitionId = codingContest.CompetitionId,
                    ParticipantId = elena.ParticipantId,
                    RegistrationDate = DateTime.Now
                });

            db.SaveChanges();
        }

        private static void SeedSubjects(CompetitionDbContext db)
        {
            if (db.Subjects.Any())
            {
                return;
            }

            var names = new[]
            {
                "Математика",
                "Информатика",
                "Физика",
                "Химия",
                "Биология",
                "Български език и литература",
                "История",
                "Английски език"
            };

            foreach (var name in names)
            {
                db.Subjects.Add(new Subject
                {
                    SubjectId = Guid.NewGuid(),
                    Name = name
                });
            }

            db.SaveChanges();
        }
    }
}
