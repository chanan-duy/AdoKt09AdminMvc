namespace AdoKt09AdminMvc;

public abstract class Program
{
	public static async Task Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		builder.Services.AddControllersWithViews();

		var app = builder.Build();

		if (!app.Environment.IsDevelopment())
		{
			app.UseExceptionHandler("/Home/Error");
			app.UseHsts();
		}

		app.UseHttpsRedirection();
		app.UseRouting();

		app.UseAuthorization();

		app.MapStaticAssets();
		app.MapControllerRoute(
				"default",
				"{controller=Home}/{action=Index}/{id?}")
			.WithStaticAssets();

		await app.RunAsync();
	}
}
