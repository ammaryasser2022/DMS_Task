using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class ErrorResult
    {
        public bool Success { get; set; }
        public string Field { get; set; } 
        public string Message { get; set; }
    }
}
