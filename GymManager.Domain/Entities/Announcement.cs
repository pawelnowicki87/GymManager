using System;
using System.Collections.Generic;
using System.Text;

namespace GymManager.Domain.Entities
{
    public   class Announcement
    {
        public int Id { get; set; }
        public DateTime date { get; set; }
        public string Description { get; set; }
    }
}
