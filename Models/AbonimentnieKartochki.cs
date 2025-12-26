using System;
using System.Collections.Generic;

namespace Kursa4API.Models
{

    public partial class AbonimentnieKartochki
    {
        public int ChitatelId { get; set; }
        public string Surname { get; set; }

        public DateOnly DataAbonimenta { get; set; }

        public DateOnly? DataVozvrataAbonimenta { get; set; }

        public virtual Chitateli Chitateli { get; set; } = null!;
    }
}