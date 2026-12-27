using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UNO.Shared.Enums;

namespace UNO.Shared.Models
{
    public class Card
    {
        public int Id { get; set; }

        public CardColor Color { get; set; }

        public CardValue Value { get; set; }
    }
}