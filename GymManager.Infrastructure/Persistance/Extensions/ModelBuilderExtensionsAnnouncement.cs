using GymManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManager.Infrastructure.Persistance.Extensions;

static class ModelBuilderExtensionsAnnouncement
{
    public static void SeedAnnouncement(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Announcement>().HasData(
            new Announcement
            {
                Id = 1,
                date = new DateTime(2026, 12, 12),
                Description = "Z kodem GYM12 otrzymasz 12% rabatu na suplementy w sklepie ABC.",
            },
            new Announcement
            {
                Id = 2,
                date = new DateTime(2026, 12, 15),
                Description = "Zapraszamy na bezpłatne zajęcia próbne jogi 19 grudnia o godzinie 10:00.",
            },
            new Announcement
            {
                Id = 3,
                date = new DateTime(2026, 12, 18),
                Description = "Kup karnet miesięczny i odbierz jedną konsultację z trenerem personalnym gratis.",
            },
            new Announcement
            {
                Id = 4,
                date = new DateTime(2026, 12, 21),
                Description = "W Wigilię siłownia będzie czynna od 6:00 do 12:00. W dniach 25–26 grudnia klub będzie zamknięty.",
            },
            new Announcement
            {
                Id = 5,
                date = new DateTime(2026, 12, 28),
                Description = "Ruszyły zapisy na styczniowe zajęcia grupowe. Zarezerwuj miejsce w recepcji.",
            },
            new Announcement
            {
                Id = 6,
                date = new DateTime(2026, 12, 30),
                Description = "W sylwestra klub będzie czynny do godziny 16:00. W Nowy Rok siłownia będzie zamknięta.",
            },
            new Announcement
            {
                Id = 7,
                date = new DateTime(2027, 1, 2),
                Description = "Noworoczna promocja: 15% zniżki na karnet kwartalny przy zakupie do 10 stycznia.",
            },
            new Announcement
            {
                Id = 8,
                date = new DateTime(2027, 1, 5),
                Description = "W strefie cardio pojawiły się nowe bieżnie i rowery treningowe. Zapraszamy do przetestowania.",
            },
            new Announcement
            {
                Id = 9,
                date = new DateTime(2027, 1, 8),
                Description = "Bezpłatne pomiary składu ciała dla klubowiczów odbędą się 20 stycznia w godzinach 16:00–20:00.",
            },
            new Announcement
            {
                Id = 10,
                date = new DateTime(2027, 1, 12),
                Description = "Od 18 stycznia wprowadzamy dodatkowe zajęcia fitness w poniedziałki i środy o godzinie 18:00.",
            },
            new Announcement
            {
                Id = 11,
                date = new DateTime(2027, 1, 16),
                Description = "Przyprowadź znajomego na trening 23 stycznia. Z aktywnym karnetem otrzymasz dla niego bezpłatne wejście.",
            },
            new Announcement
            {
                Id = 12,
                date = new DateTime(2027, 1, 22),
                Description = "Z powodu przeglądu technicznego sauna będzie nieczynna 25 stycznia. Pozostałe strefy działają bez zmian.",
            });
    }
}
