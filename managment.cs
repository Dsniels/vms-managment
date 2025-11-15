#: package Azure.ResourceManager@1.14.0-beta.1
#: package Azure.ResourceManager.Compute@1.12.0
#: package Azure.ResourceManager.DevTestLabs@1.1.1
#: package Azure.Identity@1.18-beta.1

using Azure.Core;
using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.DevTestLabs;
using Azure.ResourceManager.Resources;


ArmClient client = new(new DefaultAzureCredential());
string resourceGroupName = "projecto_group";
SubscriptionResource subscription = await client.GetDefaultSubscriptionAsync();
ResourceGroupCollection resourceGroups = subscription.GetResourceGroups();
ResourceGroupResource resourceGroup = await resourceGroups.GetAsync(resourceGroupName);
var labId = new ResourceIdentifier($"{resourceGroup.Id}/providers/Microsoft.DevTestLab/labs/testdanidan");

var devResource = client.GetDevTestLabResource(labId);
foreach (DevTestLabVmResource virtualMachine in devResource.GetDevTestLabVms())
{
    
    virtualMachine.Stop(Azure.WaitUntil.Completed);
    Console.WriteLine(virtualMachine.Data.Name);
}

Console.WriteLine("Done");