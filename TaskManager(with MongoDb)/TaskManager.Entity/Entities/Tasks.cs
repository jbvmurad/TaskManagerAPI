using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace TaskManager.Entity.Entities
{
    public class Tasks
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

        [BsonElement("taskId")]
        public int TaskId { get; set; }

        [Required]
        [MaxLength(200)]
        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        [BsonElement("description")]
        public string Description { get; set; } = string.Empty;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("dueDate")]
        public DateTime? DueDate { get; set; }

        [BsonElement("isCompleted")]
        public bool IsCompleted { get; set; }

        [BsonElement("userId")]
        public int UserId { get; set; }

        [BsonIgnore] 
        public User User { get; set; }
    }
}