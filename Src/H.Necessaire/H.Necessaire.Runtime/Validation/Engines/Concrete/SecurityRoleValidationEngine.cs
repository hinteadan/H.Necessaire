using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime.Validation.Engines.Concrete
{
    class SecurityRoleValidationEngine : ImAValidationEngine<Role>
    {
        public Task<OperationResult<Role>> ValidateEntity(Role entity, string globalReasonIfNecesarry = null)
        {
            throw new NotImplementedException();
        }
    }
}
