using System.Collections.Generic;
using EventEase.Models;

namespace EventEase.Services
{
    public class EventStateService
    {
        public List<EventModel> Events { get; set; } = new();
    }
}