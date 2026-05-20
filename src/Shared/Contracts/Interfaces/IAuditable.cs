using CMSBase.IOC;
using Shared.Contracts.Enums;
using Shared.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Contracts.Models
{
    public interface IAuditable
    {
        public ActionType ActionType { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string LastUpdateBy { get; set; }
        public DateTime? UpdateDateAt { get; set; }
    }
}
