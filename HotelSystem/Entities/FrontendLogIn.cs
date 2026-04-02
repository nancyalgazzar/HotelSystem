using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelSystem.Entities
{
    public class FrontendLogIn
    {
        [Key]
        [StringLength(50)]
        [Required]
        public  string UserName { get; set; }
        [StringLength(50)]
        [Required]
        public string Password { get; set; }
    }
}
