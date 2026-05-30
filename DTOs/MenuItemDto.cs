using System;
using System.Collections.Generic;
using System.Text;

namespace POS_Cafe.DTOs
{
    public class MenuItemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public int PreparationTime { get; set; }
        public bool IsAvailable { get; set; }
        public string AvailableFrom { get; set; }
        public string AvailableUntil { get; set; }
    }
}
