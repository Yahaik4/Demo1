using CMSBase.IOC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Infrastructure.Persistence
{
    public abstract class EntityBase : IEntity
    {
        public Guid Id { get; set; }
    }
}
