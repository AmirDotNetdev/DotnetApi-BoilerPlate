using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Model.Base
{
    public class BaseModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedDate { get; set; } = null;
        public DateTime? UpdatedDate { get; set; } = null;
        public bool isDeleted { get; set; } = false;
        public bool isActive { get; set; } = true;
    }
}
