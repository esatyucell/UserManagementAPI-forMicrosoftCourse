using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 1. SERVISLERI KAYDET (Dependency Injection)
builder.Services.AddControllers();

// Swagger/OpenAPI servislerini ekle (API testi ve dokümantasyon için)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2. HTTP ISTEK HATTINI (PIPELINE) YAPILANDIR

// Geliştirme ortamındaysak Swagger arayüzünü aktif et
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Kendi yazdığımız ÖZEL LOGGING MIDDLEWARE'I PIPELINE'A EKLIYORUZ
// (Önemli: Diğer işlemlerden önce çalışması için üst sıralara ekledik)
app.UseMiddleware<LoggingMiddleware>();

app.UseAuthorization();

// Kontrolcüleri (Routing) eşleştir
app.MapControllers();

app.Run();