using Microsoft.Extensions.DependencyInjection;
using Mmu.Mlh.BexioIntegration.TestConsole.Infrastructure;
using Spectre.Console;

namespace Mmu.Mlh.BexioIntegration.TestConsole;

public static class Program
{
    public static async Task Main()
    {
        try
        {
            using var host = HostFactory.Create();
            // Ask the user a couple of simple questions
            var projectId = AnsiConsole.Prompt(
                new TextPrompt<int>("ProjektID?").DefaultValue(362));
            var from = AnsiConsole.Prompt(
                new TextPrompt<DateOnly>("Von?").DefaultValue(DateOnly.FromDateTime(DateTime.Now.AddDays(-31))));
            var to = AnsiConsole.Prompt(
                new TextPrompt<DateOnly>("Bis?").DefaultValue(DateOnly.FromDateTime(DateTime.Now)));

            var confirmation = AnsiConsole.Prompt(
                new TextPrompt<bool>("Rechnung erstellen?")
                    .AddChoice(true)
                    .AddChoice(false)
                    .DefaultValue(true)
                    .WithConverter(choice => choice ? "y" : "n"));

            if (confirmation)
            {
                await AnsiConsole.Status()
                    .StartAsync("Working...", async ctx =>
                    {
                        ctx.Status("Starting...");
                        ctx.Spinner(Spinner.Known.Star);
                        ctx.SpinnerStyle(Style.Parse("green"));

                        //var service = host.Services.GetRequiredService<IInvoiceCreator>();
                        //await service.CreateAsync(projectId, from, to);
                    });
            }
        }
        catch (Exception ex)
        {
            AnsiConsole.WriteException(ex, ExceptionFormats.ShortenPaths | ExceptionFormats.ShowLinks);
        }
    }
}