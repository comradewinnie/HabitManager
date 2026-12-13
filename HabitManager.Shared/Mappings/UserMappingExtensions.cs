using HabitManager.Domain;
using HabitManager.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HabitManager.Shared.Mappings
{
    public static class UserMappingExtensions
    {
        public static User ToDomain(this RegisterDto dto)
        {
            return new User(
                username: dto.Username,
                registeredAt: DateTime.Now
            );
        }
    }
}
