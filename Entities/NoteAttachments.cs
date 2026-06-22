using System;
namespace NoteTakingAPI.Entities
{
	public class NoteAttachments
	{
		public int Id { get; set; }
		public string FileName { get; set; } = string.Empty;
		public string StoredFileName { get; set; } = string.Empty;
		public string FileType { get; set; } = string.Empty;
		public long FileSizeByte { get; set; }
		public DateTime UploadedAt { get; set; } = DateTime.Now;

		public int NoteId { get; set; }
		public Note Note { get; set; }
	}
}