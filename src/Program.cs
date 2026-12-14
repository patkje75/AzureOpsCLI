using AzureOpsCLI.Commands.aci;
using AzureOpsCLI.Commands.apim;
using AzureOpsCLI.Commands.disk;
using AzureOpsCLI.Commands.imagegallery;
using AzureOpsCLI.Commands.Info;
using AzureOpsCLI.Commands.resourcelock;
using AzureOpsCLI.Commands.cost;
using AzureOpsCLI.Commands.role;
using AzureOpsCLI.Commands.keyvault;
using AzureOpsCLI.Commands.metrics;
using AzureOpsCLI.Commands.mg;
using AzureOpsCLI.Commands.nsg;
using AzureOpsCLI.Commands.publicip;
using AzureOpsCLI.Commands.rg;
using AzureOpsCLI.Commands.storage;
using AzureOpsCLI.Commands.vm;
using AzureOpsCLI.Commands.vmss;
using AzureOpsCLI.Commands.vmss.instance;
using AzureOpsCLI.Commands.tags;
using AzureOpsCLI.DependencyInjection;
using AzureOpsCLI.Interfaces;
using AzureOpsCLI.Services;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console.Cli;

class Program
{
    static async Task<int> Main(string[] args)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IVMService, VMService>();
        services.AddSingleton<IVMSSService, VMSSService>();
        services.AddSingleton<IVMSSVMService, VMSSVMService>();
        services.AddSingleton<ISubscritionService, SubscriptionService>();
        services.AddSingleton<IACIService, ACIService>();
        services.AddSingleton<IImageGalleryService, ImageGalleryService>();
        services.AddSingleton<IMGService, MGService>();
        services.AddSingleton<IAPIManagementService, APIManagementService>();
        services.AddSingleton<IStorageService, StorageService>();
        services.AddSingleton<IRGService, RGService>();
        services.AddSingleton<ITagService, TagService>();
        services.AddSingleton<IMetricsService, MetricsService>();
        services.AddSingleton<IDiskService, DiskService>();
        services.AddSingleton<ILockService, LockService>();
        services.AddSingleton<IPublicIPService, PublicIPService>();
        services.AddSingleton<INSGService, NSGService>();
        services.AddSingleton<IKeyVaultService, KeyVaultService>();
        services.AddSingleton<ICostService, CostService>();
        services.AddSingleton<IRoleService, RoleService>();
        var registrar = new TypeRegistrar(services);
        var app = new CommandApp(registrar);

        app.Configure(config =>
        {
            config.AddBranch("rg", rg =>
            {
                //Description
                rg.SetDescription("Resource group commands");
                rg.AddBranch("list", list =>
                {
                    //Description
                    list.SetDescription("List commands associated with resource groups");
                    //Commands
                    list.AddCommand<RGListAllCommand>("all")
                        .WithDescription("Get all resource groups in all subscriptions.");
                    list.AddCommand<RGListSubscriptionCommand>("subscription")
                        .WithDescription("Get all resource groups in a specific subscription.");
                });
                rg.AddBranch("create", create =>
                {
                    //Description
                    create.SetDescription("Create commands associated with resource groups");
                    //Commands
                    create.AddCommand<RGCreateSubscriptionCommand>("subscription")
                        .WithDescription("Create a resource group in a specific subscription.");
                });
            });

            config.AddBranch("vm", vm =>
            {
                //Description
                vm.SetDescription("Virtual Machine commands");
                vm.AddBranch("list", list =>
                {
                    //Description
                    list.SetDescription("List commands associated with virtual machine resources");
                    //Commands
                    list.AddCommand<VMListAllCommand>("all")
                        .WithDescription("Get all virtual machines in all subscriptions.");
                    list.AddCommand<VMListSubscriptionCommand>("subscription")
                        .WithDescription("Get all virtual machines in a specific subscriptions.");
                });

                vm.AddBranch("start", start =>
                {
                    //Description
                    start.SetDescription("Start commands associated with virtual machine resources");
                    //Commands
                    start.AddCommand<VMStartAllCommand>("all")
                        .WithDescription("Get all deallocated virtual machines in all subscriptions and start the selected resources from a list.");
                    start.AddCommand<VMStartSubscriptionCommand>("subscription")
                        .WithDescription("Get all deallocated virtual machines for a specific subscriptions and start the selected resources from a list.");

                });

                vm.AddBranch("stop", stop =>
                {
                    //Description
                    stop.SetDescription("Stop commands associated with virtual machine resources");
                    //Commands
                    stop.AddCommand<VMStopAllCommand>("all")
                        .WithDescription("Get all running virtual machines in all subscriptions and stop the selected resources from a list.");
                    stop.AddCommand<VMStopSubscriptionCommand>("subscription")
                        .WithDescription("Get all running virtual machines for a specific subscriptions and stop the selected resources from a list.");
                });

                vm.AddBranch("restart", restart =>
                {
                    //Description
                    restart.SetDescription("Restart commands associated with virtual machine resources");
                    //Commands
                    restart.AddCommand<VMRestartAllCommand>("all")
                        .WithDescription("Get all running virtual machines in all subscriptions and restart the selected resources from a list.");
                    restart.AddCommand<VMRestartSubscriptionCommand>("subscription")
                        .WithDescription("Get all running virtual machines for a specific subscriptions and restart the selected resources from a list.");
                });
                vm.AddBranch("delete", delete =>
                {
                    //Description
                    delete.SetDescription("Delete commands associated with virtual machine resources");
                    //Commands
                    delete.AddCommand<VMDeleteAllCommand>("all")
                        .WithDescription("Get all virtual machines in all subscriptions and delete the selected resources from a list.");
                    delete.AddCommand<VMDeleteSubscriptionCommand>("subscription")
                        .WithDescription("Get all virtual machines for a specific subscriptions and delete the selected resources from a list.");
                });

            });

            config.AddBranch("vmss", vmss =>
            {
                //Description
                vmss.SetDescription("Virtual Machine Scale Set commands");
                vmss.AddBranch("list", list =>
                {
                    //Description
                    list.SetDescription("List commands associated with virtual machine scale sets");
                    //Commands
                    list.AddCommand<VMSSListAllCommand>("all")
                        .WithDescription("Get all virtual machine scale sets in all subscriptions.");
                    list.AddCommand<VMSSListSubscriptionCommand>("subscription")
                        .WithDescription("Get all virtual machine scale sets in a specific subscriptions.");
                });
                vmss.AddBranch("start", start =>
                {
                    //Description
                    start.SetDescription("Start commands associated with virtual machine scale sets");
                    //Commands
                    start.AddCommand<VMSSStartAllCommand>("all")
                        .WithDescription("Get all stopped virtual machine scale sets in all subscriptions and start selected resources from a list.");
                    start.AddCommand<VMSSStartSubscriptionCommand>("subscription")
                        .WithDescription("Get all stopped virtual machine scale sets in a specific subscriptions and start selected resources from a list.");
                });
                vmss.AddBranch("stop", stop =>
                {
                    //Description
                    stop.SetDescription("Stop commands associated with virtual machine scale sets");
                    //Commands
                    stop.AddCommand<VMSSStopAllCommand>("all")
                        .WithDescription("Get all running virtual machine scale sets in all subscriptions and stop selected resources from a list.");
                    stop.AddCommand<VMSSStopSubscriptionCommand>("subscription")
                        .WithDescription("Get all running virtual machine scale sets in a specific subscriptions and stop selected resources from a list.");
                });
                vmss.AddBranch("restart", restart =>
                {
                    //Description
                    restart.SetDescription("Restart commands associated with virtual machine scale sets");
                    //Commands
                    restart.AddCommand<VMSSRestartAllCommand>("all")
                        .WithDescription("Get all running virtual machine scale sets in all subscriptions and restart selected resources from a list.");
                    restart.AddCommand<VMSSRestartSubscriptionCommand>("subscription")
                        .WithDescription("Get all running virtual machine scale sets in a specific subscriptions and restart selected resources from a list.");
                });
                vmss.AddBranch("reimage", reimage =>
                {
                    //Description
                    reimage.SetDescription("Reimage commands associated with virtual machine scale sets");
                    //Commands
                    reimage.AddCommand<VMSSReimageAllCommand>("all")
                        .WithDescription("Get all virtual machine scale sets in all subscriptions and reimage selected resources from a list.");
                    reimage.AddCommand<VMSSReimageSubscriptionCommand>("subscription")
                        .WithDescription("Get all virtual machine scale sets in a specific subscriptions and reimage selected resources from a list.");
                });
                vmss.AddBranch("upgrade", upgrade =>
                {
                    //Description
                    upgrade.SetDescription("Upgrade commands associated with virtual machine scale sets");
                    //Commands
                    upgrade.AddCommand<VMSSUpgradeAllCommand>("all")
                        .WithDescription("Get all virtual machine scale sets in all subscriptions and upgrade selected resources from a list to the latest model.");
                    upgrade.AddCommand<VMSSUpgradeSubscriptionCommand>("subscription")
                        .WithDescription("Get all virtual machine scale sets in a specific subscriptions and upgrade selected resources from a list.");

                });
                vmss.AddBranch("changeimage", changeimage =>
                {
                    //Description
                    changeimage.SetDescription("Change the image referenced with a virtual machine scale set from an image gallery.");
                    //Commands
                    changeimage.AddCommand<VMSSChangeImageAllCommand>("all")
                        .WithDescription("Get all virtual machine scale sets in all subscriptions and update the image reference from the selected image gallery, to one or more virtual machine scale sets.");
                    changeimage.AddCommand<VMSSChangeImageSubscriptionCommand>("subscription")
                        .WithDescription("Get all virtual machine scale sets in a specific subscriptions and update the image reference from selected image gallery, to one or more virtual machine scale sets.");

                });
                vmss.AddBranch("delete", delete =>
                {
                    //Description
                    delete.SetDescription("Delete commands associated with virtual machine scale sets");
                    //Commands
                    delete.AddCommand<VMSSDeleteAllCommand>("all")
                        .WithDescription("Get all virtual machine scale sets in all subscriptions and delete the selected resources from a list.");
                    delete.AddCommand<VMSSDeleteSubscriptionCommand>("subscription")
                        .WithDescription("Get all virtual machine scale sets in a specific subscriptions and delete the selected resources from a list.");

                });

                // VMSS Instances
                vmss.AddBranch("instance", instance =>
                {
                    //Description
                    instance.SetDescription("Virtual Machine Scale Set instances commands");
                    instance.AddBranch("list", list =>
                    {
                        //Description
                        list.SetDescription("List commands associated with virtual machine scale set instances");
                        //Commands
                        list.AddCommand<VMSSInstanceListAllCommand>("all")
                            .WithDescription("Get all virtual machine scale set instances in all subscriptions.");
                        list.AddCommand<VMSSInstanceListSubscriptionCommand>("subscription")
                        .WithDescription("Get all virtual machine scale set instances in a specific subscriptions.");

                    });
                    instance.AddBranch("start", start =>
                    {
                        //Description
                        start.SetDescription("Start commands associated with virtual machine scale set instances");
                        //Commands
                        start.AddCommand<VMSSInstanceStartAllCommand>("all")
                            .WithDescription("Get all stopped virtual machine scale set instances in all subscriptions and start selected resources from a list.");
                        start.AddCommand<VMSSInstanceStartSubscriptionCommand>("subscription")
                            .WithDescription("Get all stopped virtual machine scale set instances in a specific subscriptions and start selected resources from a list.");
                    });
                    instance.AddBranch("stop", stop =>
                    {
                        //Description
                        stop.SetDescription("Start commands associated with virtual machine scale set instances");
                        //Commands
                        stop.AddCommand<VMSSInstanceStopAllCommand>("all")
                            .WithDescription("Get all running virtual machine scale set instances in all subscriptions and stop selected resources from a list.");
                        stop.AddCommand<VMSSInstanceStopSubscriptionCommand>("subscription")
                            .WithDescription("Get all running virtual machine scale set instances in a specific subscriptions and stop selected resources from a list.");
                    });
                    instance.AddBranch("restart", restart =>
                    {
                        //Description
                        restart.SetDescription("Restart commands associated with virtual machine scale set instances");
                        //Commands
                        restart.AddCommand<VMSSInstanceRestartAllCommand>("all")
                            .WithDescription("Get all running virtual machine scale set instances in all subscriptions and restart selected resources from a list.");
                        restart.AddCommand<VMSSInstanceRestartSubscriptionCommand>("subscription")
                            .WithDescription("Get all running virtual machine scale set instances in a specific subscriptions and restart selected resources from a list.");
                    });
                    instance.AddBranch("reimage", reimage =>
                    {
                        //Description
                        reimage.SetDescription("Reimage commands associated with virtual machine scale set instances");
                        //Commands
                        reimage.AddCommand<VMSSInstanceReimageAllCommand>("all")
                            .WithDescription("Get all virtual machine scale set instances in all subscriptions and reimage selected resources from a list.");
                        reimage.AddCommand<VMSSInstanceReimageSubscriptionCommand>("subscription")
                            .WithDescription("Get all virtual machine scale set instances in a specific subscriptions and reimage selected resources from a list.");
                    });
                    instance.AddBranch("upgrade", upgrade =>
                    {
                        //Description
                        upgrade.SetDescription("Upgrade commands associated with virtual machine scale set instances.");
                        //Commands
                        upgrade.AddCommand<VMSSInstanceUpgradeAllCommand>("all")
                            .WithDescription("Get all virtual machine scale set instances in all subscriptions and upgrade selected resources from a list to the latest model.");
                        upgrade.AddCommand<VMSSInstanceUpgradeSubscriptionCommand>("subscription")
                            .WithDescription("Get all virtual machine scale sets in a specific subscriptions and upgrade selected resources from a list to the latest model..");

                    });
                });
            });

            config.AddBranch("aci", aci =>
            {
                //Description
                aci.SetDescription("Container Instance commands");
                aci.AddBranch("list", list =>
                {
                    //Description
                    list.SetDescription("List commands associated with container instances");
                    //Commands
                    list.AddCommand<ACIListAllCommand>("all")
                        .WithDescription("Get all container instances in all subscriptions.");
                    list.AddCommand<ACIListSubscriptionCommand>("subscription")
                        .WithDescription("Get all container instances in a specific subscriptions.");
                });
                aci.AddBranch("start", start =>
                {
                    //Description
                    start.SetDescription("Start commands associated with container instances");
                    //Commands
                    start.AddCommand<ACIStartAllCommand>("all")
                        .WithDescription("Get all stopped container instances in all subscriptions and start selected resources from a list.");
                    start.AddCommand<ACIStartSubscriptionCommand>("subscription")
                        .WithDescription("Get all stopped container instances in a specific subscriptions and start selected resources from a list.");
                });
                aci.AddBranch("stop", stop =>
                {
                    //Description
                    stop.SetDescription("Stop commands associated with container instances");
                    //Commands
                    stop.AddCommand<ACIStopAllCommand>("all")
                        .WithDescription("Get all running container instances in all subscriptions and stop selected resources from a list.");
                    stop.AddCommand<ACIStopSubscriptionCommand>("subscription")
                        .WithDescription("Get all running container instances in a specific subscriptions and stop selected resources from a list.");
                });
                aci.AddBranch("restart", restart =>
                {
                    //Description
                    restart.SetDescription("Restart commands associated with container instances");
                    //Commands
                    restart.AddCommand<ACIRestartAllCommand>("all")
                        .WithDescription("Get all running container instances in all subscriptions and restart selected resources from a list.");
                    restart.AddCommand<ACIRestartSubscriptionCommand>("subscription")
                        .WithDescription("Get all running container instances in a specific subscriptions and restart selected resources from a list.");
                });
                aci.AddBranch("delete", delete =>
                {
                    //Description
                    delete.SetDescription("Delete commands associated with container instances");
                    //Commands
                    delete.AddCommand<ACIDeleteAllCommand>("all")
                        .WithDescription("Get all container instances in all subscriptions and delete selected resources from a list.");
                    delete.AddCommand<ACIDeleteSubscriptionCommand>("subscription")
                        .WithDescription("Get all container instances in a specific subscriptions and delete selected resources from a list.");
                });
                aci.AddBranch("getlogs", getlogs =>
                {
                    //Description
                    getlogs.SetDescription("Get logs commands for container instances");
                    //Commands
                    getlogs.AddCommand<ACIGetLogsAllCommand>("all")
                        .WithDescription("Get all container instances in all subscriptions and fetches logs for selected resources from a list.");
                    getlogs.AddCommand<ACIGetLogsSubscriptionCommand>("subscription")
                        .WithDescription("Get all container instances in a specific subscriptions and fetches logs for selected resources from a list.");
                });

            });

            config.AddBranch("imagegallery", imagegallery =>
            {
                //Description
                imagegallery.SetDescription("Image Gallery commands");
                imagegallery.AddBranch("list", list =>
                {
                    //Description
                    list.SetDescription("List commands associated with container instances");
                    //Commands
                    list.AddCommand<IGListAllCommand>("all")
                        .WithDescription("Get all image galleies in all subscriptions.");
                });
                imagegallery.AddBranch("images", images =>
                {
                    //Description
                    images.SetDescription("Image Gallery images commands");
                    images.AddBranch("list", list =>
                    {
                        //Description
                        list.SetDescription("List commands associated with image gallery images");
                        //Commands
                        list.AddCommand<IGImagesListAllCommand>("all")
                            .WithDescription("Get all images from a selected image gallery.");

                    });
                });
            });

            config.AddBranch("mg", mg =>
            {
                //Description
                mg.SetDescription("Management Group commands");
                mg.AddCommand<MGShowCommand>("show")
                    .WithDescription("Shows the Management Group hierarchy.");
            });

            config.AddBranch("apim", apim =>
            {
                //Description
                apim.SetDescription("API Management Service commands");
                apim.AddBranch("list", list =>
                {
                    //Description
                    list.SetDescription("List commands associated with API Management Services");
                    //Commands
                    list.AddCommand<APIManagementListCommand>("all")
                        .WithDescription("Get all API Management Services in all subscriptions.");
                    list.AddCommand<APIManagementListSubscriptionCommand>("subscription")
                        .WithDescription("Get all container instances in a specific subscriptions.");
                });
                apim.AddBranch("backup", backup =>
                {
                    //Description
                    backup.SetDescription("Backup commands associated with API Management Services");
                    //Commands
                    backup.AddCommand<APIMBackupAllCommand>("all")
                        .WithDescription("Get all API Management Services in all subscriptions and backup the selected one to a storage account.\n\n" +
                        "[red]NOTE[/]\n" +
                        "The API Managment resource needs a Managed Identity or a User Assigned identity with at least [yellow]Storage Blob Data Contributor[/] on the target storage account.\n" +
                        "The logged in user performig the backup must have at least [yellow]'Microsoft.ApiManagement/service/backup/action'[/] on the API Managment resource.\n\n" +
                        "[blue]INFO[/]\n" +
                        "A blob container with the name [green]apim-backup[/] will be created under the storage account and the backup file will have the name [green]'<APIM Resource Name> Backup yyyy-MM-dd HH:mm>'[/]\n\n\n");
                    backup.AddCommand<APIMBackupSubscriptionCommand>("subscription")
                        .WithDescription("Get all API Management Services in a specific subscriptions and backup the selected one to a storage account.\n\n" +
                        "[red]NOTE[/]\n" +
                        "The API Managment resource needs a Managed Identity or a User Assigned identity with at least [yellow]Storage Blob Data Contributor[/] on the target storage account.\n" +
                        "The logged in user performig the backup must have at least [yellow]'Microsoft.ApiManagement/service/backup/action'[/] on the API Managment resource.\n\n" +
                        "[blue]INFO[/]\n" +
                        "A blob container with the name [green]apim-backup[/] will be created under the storage account and the backup file will have the name [green]'<APIM Resource Name> Backup yyyy-MM-dd HH:mm>'[/]");
                });
            });

            config.AddBranch("tags", tags =>
            {
                //Description
                tags.SetDescription("Resource tagging commands");
                tags.AddBranch("list", list =>
                {
                    //Description
                    list.SetDescription("List commands for resource tags");
                    //Commands
                    list.AddCommand<TagListAllCommand>("all")
                        .WithDescription("List all resources with their tags across all subscriptions.");
                    list.AddCommand<TagListSubscriptionCommand>("subscription")
                        .WithDescription("List all resources with their tags in a specific subscription.");
                });
                tags.AddBranch("apply", apply =>
                {
                    //Description
                    apply.SetDescription("Apply tags to selected resources");
                    //Commands
                    apply.AddCommand<TagApplyAllCommand>("all")
                        .WithDescription("Apply tags to selected resources across all subscriptions.");
                    apply.AddCommand<TagApplySubscriptionCommand>("subscription")
                        .WithDescription("Apply tags to selected resources in a specific subscription.");
                });
                tags.AddBranch("remove", remove =>
                {
                    //Description
                    remove.SetDescription("Remove tags from selected resources");
                    //Commands
                    remove.AddCommand<TagRemoveAllCommand>("all")
                        .WithDescription("Remove tags from selected resources across all subscriptions.");
                    remove.AddCommand<TagRemoveSubscriptionCommand>("subscription")
                        .WithDescription("Remove tags from selected resources in a specific subscription.");
                });
                tags.AddBranch("export", export =>
                {
                    //Description
                    export.SetDescription("Export resource tag information");
                    //Commands
                    export.AddCommand<TagExportAllCommand>("all")
                        .WithDescription("Export resource tag information from all subscriptions to JSON or CSV.");
                    export.AddCommand<TagExportSubscriptionCommand>("subscription")
                        .WithDescription("Export resource tag information from a specific subscription to JSON or CSV.");
                });
            });

            config.AddBranch("metrics", metrics =>
            {
                metrics.SetDescription("Azure Monitor metrics commands");
                metrics.AddBranch("vm", vm =>
                {
                    vm.SetDescription("VM metrics commands");
                    vm.AddCommand<MetricsVMAllCommand>("all")
                        .WithDescription("Show CPU/memory metrics for VMs across all subscriptions.");
                    vm.AddCommand<MetricsVMSubscriptionCommand>("subscription")
                        .WithDescription("Show CPU/memory metrics for VMs in a specific subscription.");
                });
            });

            config.AddBranch("disk", disk =>
            {
                disk.SetDescription("Managed disk commands");
                disk.AddBranch("list", list =>
                {
                    list.SetDescription("List managed disks");
                    list.AddCommand<DiskListAllCommand>("all")
                        .WithDescription("List all managed disks across all subscriptions.");
                    list.AddCommand<DiskListSubscriptionCommand>("subscription")
                        .WithDescription("List all managed disks in a specific subscription.");
                });
                disk.AddBranch("list-unattached", listUnattached =>
                {
                    listUnattached.SetDescription("List only unattached managed disks");
                    listUnattached.AddCommand<DiskListUnattachedAllCommand>("all")
                        .WithDescription("List unattached managed disks across all subscriptions.");
                    listUnattached.AddCommand<DiskListUnattachedSubscriptionCommand>("subscription")
                        .WithDescription("List unattached managed disks in a specific subscription.");
                });
                disk.AddBranch("snapshot", snapshot =>
                {
                    snapshot.SetDescription("Create disk snapshots");
                    snapshot.AddCommand<DiskSnapshotAllCommand>("all")
                        .WithDescription("Create snapshots of selected disks across all subscriptions.");
                    snapshot.AddCommand<DiskSnapshotSubscriptionCommand>("subscription")
                        .WithDescription("Create snapshots of selected disks in a specific subscription.");
                });
                disk.AddBranch("delete", delete =>
                {
                    delete.SetDescription("Delete unattached/orphaned disks");
                    delete.AddCommand<DiskDeleteAllCommand>("all")
                        .WithDescription("Delete selected unattached disks across all subscriptions.");
                    delete.AddCommand<DiskDeleteSubscriptionCommand>("subscription")
                        .WithDescription("Delete selected unattached disks in a specific subscription.");
                });
            });

            config.AddBranch("storage", storage =>
            {
                storage.SetDescription("Storage account commands");
                storage.AddBranch("list", list =>
                {
                    list.SetDescription("List storage accounts");
                    list.AddCommand<StorageListAllCommand>("all")
                        .WithDescription("List all storage accounts across all subscriptions.");
                    list.AddCommand<StorageListSubscriptionCommand>("subscription")
                        .WithDescription("List all storage accounts in a specific subscription.");
                });
            });

            config.AddBranch("publicip", publicip =>
            {
                publicip.SetDescription("Public IP address commands");
                publicip.AddBranch("list", list =>
                {
                    list.SetDescription("List public IP addresses");
                    list.AddCommand<PublicIPListAllCommand>("all")
                        .WithDescription("List all public IP addresses across all subscriptions.");
                    list.AddCommand<PublicIPListSubscriptionCommand>("subscription")
                        .WithDescription("List all public IP addresses in a specific subscription.");
                });
                publicip.AddBranch("list-unattached", listUnattached =>
                {
                    listUnattached.SetDescription("List only unattached (orphaned) public IP addresses");
                    listUnattached.AddCommand<PublicIPListUnattachedAllCommand>("all")
                        .WithDescription("List unattached public IP addresses across all subscriptions.");
                    listUnattached.AddCommand<PublicIPListUnattachedSubscriptionCommand>("subscription")
                        .WithDescription("List unattached public IP addresses in a specific subscription.");
                });
            });

            config.AddBranch("cost", cost =>
            {
                cost.SetDescription("Cost analysis commands");
                cost.AddBranch("list", list =>
                {
                    list.SetDescription("List cost broken down by subscription or resource group, with a bar chart");
                    list.AddCommand<CostListAllCommand>("all")
                        .WithDescription("List total cost per subscription across all subscriptions for the last N days (default 30).");
                    list.AddCommand<CostListSubscriptionCommand>("subscription")
                        .WithDescription("List cost broken down by resource group in a specific subscription for the last N days (default 30).");
                });
            });

            config.AddBranch("role", role =>
            {
                role.SetDescription("RBAC role assignment audit commands");
                role.AddBranch("list", list =>
                {
                    list.SetDescription("List role assignments (scope, role, principal), privileged roles highlighted in red");
                    list.AddCommand<RoleListAllCommand>("all")
                        .WithDescription("List all role assignments visible across all subscriptions (deduplicated).");
                    list.AddCommand<RoleListSubscriptionCommand>("subscription")
                        .WithDescription("List role assignments visible in a specific subscription.");
                });
                role.AddBranch("list-privileged", listPrivileged =>
                {
                    listPrivileged.SetDescription("List only privileged role assignments (Owner, Contributor, User Access Administrator)");
                    listPrivileged.AddCommand<RoleListPrivilegedAllCommand>("all")
                        .WithDescription("List privileged role assignments across all subscriptions (deduplicated).");
                    listPrivileged.AddCommand<RoleListPrivilegedSubscriptionCommand>("subscription")
                        .WithDescription("List privileged role assignments in a specific subscription.");
                });
            });

            config.AddBranch("nsg", nsg =>
            {
                nsg.SetDescription("Network security group commands");
                nsg.AddBranch("list", list =>
                {
                    list.SetDescription("List network security groups");
                    list.AddCommand<NSGListAllCommand>("all")
                        .WithDescription("List all network security groups across all subscriptions.");
                    list.AddCommand<NSGListSubscriptionCommand>("subscription")
                        .WithDescription("List all network security groups in a specific subscription.");
                });
                nsg.AddBranch("list-risky", listRisky =>
                {
                    listRisky.SetDescription("List inbound rules that allow internet access to all or sensitive ports");
                    listRisky.AddCommand<NSGListRiskyAllCommand>("all")
                        .WithDescription("List risky inbound rules across all subscriptions.");
                    listRisky.AddCommand<NSGListRiskySubscriptionCommand>("subscription")
                        .WithDescription("List risky inbound rules in a specific subscription.");
                });
            });

            config.AddBranch("keyvault", keyvault =>
            {
                keyvault.SetDescription("Key Vault commands");
                keyvault.AddBranch("list", list =>
                {
                    list.SetDescription("List key vaults");
                    list.AddCommand<KeyVaultListAllCommand>("all")
                        .WithDescription("List all key vaults across all subscriptions.");
                    list.AddCommand<KeyVaultListSubscriptionCommand>("subscription")
                        .WithDescription("List all key vaults in a specific subscription.");
                });
                keyvault.AddBranch("list-expiring", listExpiring =>
                {
                    listExpiring.SetDescription("List secrets and certificates nearing expiration\n\n" +
                        "[blue]INFO[/]\n" +
                        "Requires at least [yellow]Key Vault Secrets User[/] and/or [yellow]Key Vault Certificate User[/] (or equivalent access policy) on each vault. Vaults without access are skipped.");
                    listExpiring.AddCommand<KeyVaultListExpiringAllCommand>("all")
                        .WithDescription("List secrets/certificates expiring within N days (default 30) across all subscriptions.");
                    listExpiring.AddCommand<KeyVaultListExpiringSubscriptionCommand>("subscription")
                        .WithDescription("List secrets/certificates expiring within N days (default 30) in a specific subscription.");
                });
            });

            config.AddBranch("lock", lockBranch =>
            {
                lockBranch.SetDescription("Resource lock commands for governance");
                lockBranch.AddBranch("list", list =>
                {
                    list.SetDescription("List resource locks");
                    list.AddCommand<LockListAllCommand>("all")
                        .WithDescription("List all resource locks across all subscriptions.");
                    list.AddCommand<LockListSubscriptionCommand>("subscription")
                        .WithDescription("List all resource locks in a specific subscription.");
                });
                lockBranch.AddBranch("apply", apply =>
                {
                    apply.SetDescription("Apply locks to resources");
                    apply.AddCommand<LockApplyAllCommand>("all")
                        .WithDescription("Apply CanNotDelete or ReadOnly lock to selected resources across all subscriptions.");
                    apply.AddCommand<LockApplySubscriptionCommand>("subscription")
                        .WithDescription("Apply CanNotDelete or ReadOnly lock to selected resources in a specific subscription.");
                });
                lockBranch.AddBranch("remove", remove =>
                {
                    remove.SetDescription("Remove locks from resources");
                    remove.AddCommand<LockRemoveAllCommand>("all")
                        .WithDescription("Remove locks from selected resources across all subscriptions.");
                    remove.AddCommand<LockRemoveSubscriptionCommand>("subscription")
                        .WithDescription("Remove locks from selected resources in a specific subscription.");
                });
            });

            ///Command
            config.AddCommand<InfoCommand>("info")
            .WithDescription("Show info about this neat little tool.");
        });

        return await app.RunAsync(args);
    }
}
