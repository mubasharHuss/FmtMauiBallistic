using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FmtMauiBallistic.Models
{
    public class MainResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Error { get; set; }
        public object Content { get; set; }
    }
}
