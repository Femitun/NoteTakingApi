using System;
namespace NoteTakingAPI.Entities
{
    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public bool IsPinned { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public User User { get; set; }
        public int UserId { get; set; }
        public Category? Category { get; set; }
        public int CategoryId { get; set; }
        public List<NoteImages> NoteImages { get; set; } = new List<NoteImages>();
        public int NoteImagesId { get; set; }
        public List<NoteAttachments> NoteAttachments { get; set; } = new List<NoteAttachments>();
        public int NoteAttachmentsId { get; set; }
    }
}