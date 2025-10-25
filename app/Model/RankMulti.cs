namespace app.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RankMulti")]
    public partial class RankMulti
    {
        public int Id { get; set; }

        [StringLength(50)]
        public string PlayerA { get; set; }

        [StringLength(50)]
        public string PlayerB { get; set; }

        public int? ScoreA { get; set; }

        public int? ScoreB { get; set; }

        [StringLength(50)]
        public string Winner { get; set; }

        public DateTime? DatePlayed { get; set; }
    }
}
