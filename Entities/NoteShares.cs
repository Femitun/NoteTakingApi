using System;
namespace NoteTakingAPI.Entities
{
    public class NoteShares
    {
        public int Id { get; set; }
        public DateTime SharedAt { get; set; } = DateTime.Now;

        public int NoteId { get; set; }
        public Note Note { get; set; }
        public int TargetUserId { get; set; }
        public User TargetUser { get; set; }
    }
}