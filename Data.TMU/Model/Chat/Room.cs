using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.TMU.Model.Chat
{
    public class Room
    {
        [Key]
        public int id { get; set; }
        public string conectionid { get; set; }
        public string? Name { get; set; }
        public string? codeid { get; set; }
        public Guid Guid { get; set; }
        public DateTime Deta { get; set; }
        public bool Active { get; set; }

    }
}
