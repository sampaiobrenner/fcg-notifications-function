using Fcg.Notifications.Application;
using Fcg.Notifications.Domain;
using Fcg.Notifications.Domain._Shared.Modules;
using Fcg.Notifications.Infrastructure;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.Services
    .AddModule<FcgNotificationsDomainModule>(builder.Configuration)
    .AddModule<FcgNotificationsApplicationModule>(builder.Configuration)
    .AddModule<FcgNotificationsInfrastructureModule>(builder.Configuration);

await builder.Build().RunAsync();
