using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ITransactionManager
    {
        Task<T> ExecuteAsync<T>(Func<Task<T>> action);
    }
}
