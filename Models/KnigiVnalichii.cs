using System;
using System.Collections.Generic;

namespace Kursa4API.Models
{

    public partial class KnigiVnalichii
    {
        public int IdKniga { get; set; }

        public bool IsAvailable { get; set; }

        public string Nazvanie { get; set; } = null!;
    }
}
