using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;


namespace DL.Model
{
    public class UserDetail
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }
        [StringLength(50)]
        [Unicode(false)]
        [Column("UserID")]
        public string UserID { get; set; }
        [StringLength(50)]
        [Unicode(false)]
        public string Password { get; set; }
    }
}
