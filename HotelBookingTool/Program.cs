using HotelBookingTool.Data;
using HotelBookingTool.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Register repositories (as singletons since they use static in-memory storage)
builder.Services.AddSingleton<IBookingRepository, BookingRepository>();
builder.Services.AddSingleton<IRoomRepository, RoomRepository>();
builder.Services.AddSingleton<IGuestRepository, GuestRepository>();
builder.Services.AddSingleton<ISpecialRequestRepository, SpecialRequestRepository>();

// Register business services
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IPredictionService, PredictionService>();
builder.Services.AddScoped<DataInitializationService>();

// Register chatbot services
builder.Services.AddScoped<IChatbotService, ChatbotService>();
builder.Services.AddScoped<INaturalLanguageProcessor, NaturalLanguageProcessor>();
builder.Services.AddScoped<IChatbotResponseGenerator, ChatbotResponseGenerator>();
builder.Services.AddScoped<IPatternAnalysisService, PatternAnalysisService>();
builder.Services.AddScoped<IAdvancedPredictionService, AdvancedPredictionService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Configure default route to go to Booking controller
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Booking}/{action=Index}/{id?}");

// Initialize sample data
using (var scope = app.Services.CreateScope())
{
    var dataInitService = scope.ServiceProvider.GetRequiredService<DataInitializationService>();
    await dataInitService.InitializeAsync();
}

app.Run();
