using System;
namespace NoteTakingAPI.Entities
{
    public class NoteImages
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string StoredFileName { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; } = DateTime.Now;

        public int NoteId { get; set; }
        public Note Note { get; set; }
    }
}