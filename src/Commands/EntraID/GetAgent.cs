using PnP.PowerShell.Commands.Attributes;
using PnP.PowerShell.Commands.Base;
using PnP.PowerShell.Commands.Model.EntraID;
using System.Collections.Generic;
using System.Management.Automation;

namespace PnP.PowerShell.Commands.EntraID
{
    [Cmdlet(VerbsCommon.Get, "PnPAgent")]
    [RequiredApiDelegatedOrApplicationPermissions("graph/Directory.Read.All")]
    [RequiredApiDelegatedOrApplicationPermissions("graph/Directory.ReadWrite.All")]
    [RequiredApiDelegatedOrApplicationPermissions("graph/User.Read.All")]
    [RequiredApiDelegatedOrApplicationPermissions("graph/User.ReadWrite.All")]
    [OutputType(typeof(List<AgentUser>))]
    public class GetAgent : PnPGraphCmdlet
    {
        protected override void ExecuteCmdlet()
        {
            var agents = GraphRequestHelper.GetResultCollection<AgentUser>("/v1.0/users/microsoft.graph.agentUser");
            WriteObject(agents, true);
        }
    }
}