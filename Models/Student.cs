namespace Buoi6.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Student")]
    public partial class Student
    {
        [Key]
        [StringLength(20)]
        public string MSSV { get; set; }

        [StringLength(50)]
        public string HoTen { get; set; }

        public double? DTB { get; set; }

        public int? MaKhoa { get; set; }

        public virtual Faculty Faculty { get; set; }
    }
}
