namespace OCLive.Web.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseOCLivePipeline(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseWebAssemblyDebugging();
        }
        else
        {
            app.UseExceptionHandler("/error", createScopeForErrors: true);
            app.UseHsts();
            app.UseHttpsRedirection();
        }

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseAntiforgery();

        return app;
    }

    public static WebApplication MapOCLiveEndpoints(this WebApplication app)
    {
        app.MapControllers();
        app.MapStaticAssets();
        app.MapRazorComponents<WebHost.App>()
            .AddInteractiveServerRenderMode()
            .AddInteractiveWebAssemblyRenderMode()
            .AddAdditionalAssemblies(typeof(UI._Imports).Assembly);

        return app;
    }
}
