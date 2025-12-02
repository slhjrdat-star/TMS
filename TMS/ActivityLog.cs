using System.ComponentModel.DataAnnotations.Schema;

namespace TMS
{
    public class ActivityLog
    {
        public int Id { get; set; }
      
        public DateTime DateTime { get; set; }

        public int OldStatusId { get; set; }
        [ForeignKey("OldStatusId")]
        public int NewStatusId { get; set; }
        [ForeignKey("NewStatusId")]
        public int TaskAppId { get; set; }
        [ForeignKey("TaskAppId")]
        public TaskApp Task { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }









    }
}
