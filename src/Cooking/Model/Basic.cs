using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cooking.Model
{
    public class Basic
    {
        public int BasicId { get; set; }
        public string BasicName { get; set; }
        public Basic(int basicId, string basicName)
        {
            BasicId = basicId;
            BasicName = basicName;
        }
    }
}
