using ARSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Infrastructure.Data
{
    public class UnitOfWorkFactory : IUnitOfWorkFactory
    {
        private readonly ICoreDbContextFactory _coreDbContextFactory;

        public UnitOfWorkFactory(ICoreDbContextFactory coreDbContextFactory)
        {
            _coreDbContextFactory = coreDbContextFactory;
        }

        public IUnitOfWork Create(ConnectionStringKey connectionStringKey = ConnectionStringKey.TBIGSYSDB01_TBGARSystem)
        {
            return new UnitOfWork(_coreDbContextFactory, connectionStringKey);
        }
    }
}
