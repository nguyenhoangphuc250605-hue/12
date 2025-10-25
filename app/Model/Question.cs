namespace app.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Question")]
    public partial class Question
    {
        public int Id { get; set; }

        [StringLength(50)] // Tăng độ dài để chứa "Trung bình" và các giá trị khác
        public string Mode { get; set; }

        [StringLength(50)]
        public string Subject { get; set; }

        [StringLength(255)]
        public string QuestionText { get; set; }

        [StringLength(50)]
        public string Answer { get; set; }
    }
}