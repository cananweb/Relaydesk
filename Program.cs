using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Relaydesk.Data;
using Relaydesk.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDefaultIdentity<ApplicationUser>(o => {
    o.SignIn.RequireConfirmedAccount = false;
    o.Password.RequiredLength = 8;
}).AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();
using (var scope = app.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.EnsureCreatedAsync();
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in new[] { "Admin", "Staff", "Requester" })
        if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
    var demoEmail = Environment.GetEnvironmentVariable("RELAYDESK_DEMO_EMAIL");
    if (!string.IsNullOrWhiteSpace(demoEmail)) {
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var owner = await users.FindByEmailAsync(demoEmail);
        if (owner is null) {
            Console.WriteLine("Demo data: account not found. Register first.");
        } else {
            var samples = new (string Title, string Description, string Category, RequestPriority Priority, RequestStatus Status)[] {
                ("Bilgisayar açılmıyor", "Güç düğmesine basıldığında bilgisayar tepki vermiyor.", "Teknik destek", RequestPriority.High, RequestStatus.Open),
                ("Yazıcı bağlantı sorunu", "Ofis yazıcısı ağ üzerinden erişilemiyor.", "Donanım", RequestPriority.Normal, RequestStatus.InProgress),
                ("E-posta şifre sıfırlama", "E-posta hesabına giriş için şifre sıfırlama gerekiyor.", "Hesap", RequestPriority.Normal, RequestStatus.Resolved),
                ("İnternet bağlantısı kesiliyor", "İnternet bağlantısı gün içinde sık sık kesiliyor.", "Ağ", RequestPriority.High, RequestStatus.Open),
                ("Yeni kullanıcı hesabı", "Yeni çalışan için kullanıcı hesabı oluşturulması gerekiyor.", "Hesap", RequestPriority.Low, RequestStatus.Open),
                ("Excel lisans sorunu", "Excel uygulaması lisans doğrulama hatası veriyor.", "Yazılım", RequestPriority.Normal, RequestStatus.InProgress),
                ("Barkod okuyucu arızası", "Depodaki barkod okuyucu ürünleri taramıyor.", "Donanım", RequestPriority.High, RequestStatus.Open),
                ("Stok bilgilerinin güncellenmesi", "Sayım sonuçlarının stok sistemine aktarılması gerekiyor.", "Operasyon", RequestPriority.Normal, RequestStatus.Resolved),
                ("Sipariş aktarım hatası", "Pazaryeri siparişleri sisteme otomatik aktarılmıyor.", "E-ticaret", RequestPriority.High, RequestStatus.InProgress),
                ("Monitör değişimi", "Arızalı monitörün değiştirilmesi talep edildi.", "Donanım", RequestPriority.Low, RequestStatus.Closed),
                ("Sunucu erişim sorunu", "Dosya sunucusuna ağ üzerinden bağlanılamıyor.", "Ağ", RequestPriority.High, RequestStatus.Open),
                ("Fatura oluşturma hatası", "Sipariş faturası oluşturulurken hata alınıyor.", "Muhasebe", RequestPriority.Normal, RequestStatus.InProgress),
                ("Dosya erişim izni", "Ortak klasör için yetkili erişim talep edildi.", "Güvenlik", RequestPriority.Normal, RequestStatus.Resolved),
                ("Klavye değişimi", "Bazı tuşları çalışmayan klavyenin değişimi gerekiyor.", "Donanım", RequestPriority.Low, RequestStatus.Closed),
                ("Veri yedekleme talebi", "Haftalık verilerin yedeklenmesi talep ediliyor.", "Teknik destek", RequestPriority.Normal, RequestStatus.Open),
                ("Ürün görseli yükleme hatası", "Ürün fotoğrafları sisteme yüklenirken hata oluşuyor.", "E-ticaret", RequestPriority.Normal, RequestStatus.InProgress),
                ("Raporlama ekranı hatası", "Aylık rapor ekranında sonuçlar görüntülenemiyor.", "Yazılım", RequestPriority.High, RequestStatus.Open),
                ("Kargo etiketi yazdırılamıyor", "Kargo etiketi yazıcıya gönderilemiyor.", "Lojistik", RequestPriority.High, RequestStatus.InProgress),
                ("VPN bağlantı sorunu", "Uzaktan çalışma bağlantısı kurulamıyor.", "Ağ", RequestPriority.Normal, RequestStatus.Resolved),
                ("Yazılım güncelleme talebi", "Ofis yazılımının yeni sürüme yükseltilmesi gerekiyor.", "Yazılım", RequestPriority.Low, RequestStatus.Closed)
            };
            var existing = await db.ServiceRequests.Where(x => x.CreatedById == owner.Id).Select(x => x.Title).ToListAsync();
            for (var i = 0; i < samples.Length; i++) {
                var s = samples[i];
                if (existing.Contains(s.Title)) continue;
                db.ServiceRequests.Add(new ServiceRequest {
                    Title = s.Title, Description = s.Description, Category = s.Category,
                    Priority = s.Priority, Status = s.Status, CreatedById = owner.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-i)
                });
            }
            await db.SaveChangesAsync();
            Console.WriteLine("Demo data ready.");
        }
    }

}
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.Run();