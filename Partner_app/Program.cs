using Blazored.LocalStorage;
using Blazored.Toast;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Partner_app;
using Partner_app.Services;
using Partner_app.Services.Common;
using Partner_app.Services.StayIn;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddBlazoredToast();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<IBankDetaiServices, BankDetailsServices>();
builder.Services.AddScoped<ILoginServices, LoginServices>();
builder.Services.AddScoped<IPropertyGroupServices, PropertyGroupServices>();
builder.Services.AddScoped<IPropertyTypeMasterServices, PropertyTypeMasterServices>();
builder.Services.AddScoped<IPropertyMasterServices, PropertyMasterServices>();
builder.Services.AddScoped<IAmenityMappingServices, AmenityMappingServices>();
builder.Services.AddScoped<IShareTypeServices, ShareTypeServices>();
builder.Services.AddScoped<IFirebaseStorageService, FirebaseStorageService>();
builder.Services.AddScoped<IComplainServices, ComplainServices>();
builder.Services.AddScoped<IBookingMasterServices, BookingMasterServices>();
builder.Services.AddScoped<IImageServices, ImageServices>();
builder.Services.AddScoped<IReferalServices, ReferalServices>();
builder.Services.AddBlazoredLocalStorage();




await builder.Build().RunAsync();
