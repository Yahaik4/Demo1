using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMSBase.IOC
{
    public interface IEntity
    {
    }
    public interface IDependency
    {

    }
    public interface IFreeDependency
    {

    }

    public interface ISingleInstance
    {

    }

    public interface IPerRequestInstance
    {

    }

    public interface IAuthorizer
    {
        bool Authorize(string permission);
        bool Authorize(string permission, IUser user);
    }

}