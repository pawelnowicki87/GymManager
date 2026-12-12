using GymManager.Application.Dictionaries;
using GymManager.Domain.Entities;
using GymManager.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManager.Infrastructure.Persistance.Extensions;

static class ModelBuilderExtensionsTicketTypeTranslatione
{
    public static void SeedTicketTypeTranslation(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TicketTypeTranslation>().HasData(
            new TicketTypeTranslation
            {
                Id = 1,
                LanguageId = 1,
                Name = "Jednorazowy",
                TicketTypeId = 1,
            },
            new TicketTypeTranslation
            {
                Id = 2,
                LanguageId = 2,
                Name = "Single",
                TicketTypeId = 1,
            },
            new TicketTypeTranslation
            {
                Id = 3,
                LanguageId = 1,
                Name = "Tygodniowy",
                TicketTypeId = 2,
            },
            new TicketTypeTranslation
            {
                Id = 4,
                LanguageId = 2,
                Name = "Weekly",
                TicketTypeId = 2,
            },
            new TicketTypeTranslation
            {
                Id = 5,
                LanguageId = 1,
                Name = "Mięsięczny",
                TicketTypeId = 3,
            },
            new TicketTypeTranslation
            {
                Id = 6,
                LanguageId = 2,
                Name = "Monthly",
                TicketTypeId = 3,
            },
            new TicketTypeTranslation
            {
                Id = 7,
                LanguageId = 1,
                Name = "Roczny",
                TicketTypeId = 4,
            },
            new TicketTypeTranslation
            {
                Id = 8,
                LanguageId = 2,
                Name = "Annual",
                TicketTypeId = 4,
            });
    }
}