using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ViewTypeEntity
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public List<ConsoleEntity> Console { get; set; }
    }
}
