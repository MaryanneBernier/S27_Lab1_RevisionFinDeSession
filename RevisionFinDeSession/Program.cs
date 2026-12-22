using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Services;
using System.Globalization;
var builder = WebApplication.CreateBuilder(args);


// ===== RÉFÉRENCES POUR L'EXAMEN =====
//
// PRIORITAIRES
// 10.1 : jQuery (sélecteurs, surlignage, filtres)
// 10.2 : AJAX partie 1
// 11.1 : AJAX partie 2
//
// AUTRES NOTIONS
// 9.2  : JavaScript
// 12.1 : Internationalisation des modèles
// 12.2 : Internationalisation des vues
// 8.1  : Upload d'images
// 8.2  : Injection de dépendances (DI)
// 9.1  : Services
// 4.2  : PartialView et ViewModels

// RAPPEL TRADUCTION I18N
//
// AddLocalization : indique le dossier Resources.
// AddViewLocalization : traduction des vues.
// AddDataAnnotationsLocalization : traduction du modèle
// et des messages de validation.
//
// Fichiers de ressources pour un modèle :
// Models.MyTask.en.resx
// Models.MyTask.fr.resx
//
// Fichiers de ressources pour une vue :
// Views.MyTasks.Index.en.resx
// Views.MyTasks.Index.fr.resx
//
// Dans une vue : Locals["Cle"]
// Dans le modèle : ErrorMessage = "Cle"
//
// La clé doit être exactement identique
// à celle du fichier de ressources.
//
// en-US : anglais des Etats-Unis.
// fr-CA : français canadien.
// en et fr : cultures générales.
//
// Pour tester la langue dans l'URL :
// ?culture=fr-CA&ui-culture=fr-CA
// ?culture=en-US&ui-culture=en-US

CultureInfo[] supportedCultures = new[]
  {
                new CultureInfo("en-US"),
                new CultureInfo("fr-CA")
 };

// ===== INTERNATIONALISATION (i18n) =====
//
// Program.cs : configurer les langues et la localisation.
//
// TRADUIRE UN MODÈLE :
// Resources/Models.MyTask.fr.resx
// Resources/Models.MyTask.en.resx
//
// Dans MyTask.cs :
// [DisplayName("Name")]
// [Required(ErrorMessage = "NameRequired")]
//
// Ajouter les clés Name et NameRequired
// dans les fichiers .resx correspondants.
//
// TRADUIRE UNE VUE :
// Resources/Views.MyTasks.Index.fr-CA.resx
// Resources/Views.MyTasks.Index.en-US.resx
//
// Dans Index.cshtml :
// @Locals["Create New"]
// @Locals["IsDone"]
//
// Dans les fichiers .resx :
// Name = clé utilisée dans le code.
// Value = traduction dans la langue.
//
// Pas besoin de migration pour une traduction.

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.AddControllersWithViews()
                .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
                .AddDataAnnotationsLocalization();

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(culture: "en-US", uiCulture: "en-US");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

builder.Services.AddDbContext<RevisionFinDeSessionContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RevisionFinDeSessionContext") ?? throw new InvalidOperationException("Connection string 'RevisionFinDeSessionContext' not found.")));

// DI (Dependency Injection) :
// Enregistrer les services ici, avant builder.Build().
// Permet de recevoir le service dans un constructeur.

builder.Services.AddScoped<MyTaskService>();

var app = builder.Build();

var locOptions = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
app.UseRequestLocalization(options: locOptions.Value);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
