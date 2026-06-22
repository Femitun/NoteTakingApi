using System;
namespace NoteTakingAPI.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public User User { get; set; }
        public int UserId { get; set; }
    }
}