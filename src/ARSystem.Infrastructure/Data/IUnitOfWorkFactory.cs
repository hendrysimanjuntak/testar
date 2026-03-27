using ARSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Infrastructure.Data
{
    public interface IUnitOfWorkFactory
    {
        IUnitOfWork Create(ConnectionStringKey connectionStringKey = ConnectionStringKey.TBIGSYSDB01_TBGARSystem);
    }


}
