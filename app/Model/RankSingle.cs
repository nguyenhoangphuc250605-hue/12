namespace app.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RankSingle")]
    public partial class RankSingle
    {
        public int Id { get; set; }

        [StringLength(50)]
        public string Username { get; set; }

        [StringLength(10)]
        public string Mode { get; set; }

        public int? Score { get; set; }

        public int? TimeUsed { get; set; }
    }
}
