using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Neo_Sites.Models;
using Neo_Sites.Data;
using System.Linq;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using QuestPDF.Helpers;
using Telegram.Bot;
using System.IO;
using System.Threading.Tasks;
using QuestPDF.Infrastructure;
using QuestPDF.Fluent;


namespace Neo_Sites.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly Models.ApplicationDbContext _context;


        public HomeController(ILogger<HomeController> logger, Models.ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Admin()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public IActionResult Login(string userId, string password, string branch)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(password))
            {
                return Json(new { success = false, message = "ID va parolni kiriting!" });
            }

            // Userni topish
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId && u.Parol == password);
            if (user != null)
            {
                // Session o‘rnatish
                HttpContext.Session.SetString("UserId", user.UserId);
                HttpContext.Session.SetString("FullName", user.FullName);

                // Branch bo‘lsa uni ham yozamiz
                if (!string.IsNullOrEmpty(branch))
                    HttpContext.Session.SetString("Branch", branch);

                // Muhimi: Role yozamiz (Admin yoki User)
                HttpContext.Session.SetString("Role", user.Role);

                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false, message = "Login yoki parol noto‘g‘ri!" });
            }
        }


        // GET: Index
        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserId")))
            {
                return RedirectToAction("Login");
            }
            return View();
        }


        




    [HttpGet]
    public async Task<IActionResult> GetArchives()
        {
            var archives = await _context.Archives
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new
                {
                    a.Id,
                    CreatedAt = a.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss"),
                    a.Filial,
                    a.UserFullName,
                    a.IsTelegramShared,
                    a.IsPdfDownloaded,
                }).ToListAsync();

            return Json(archives);
        }



    [HttpGet]
    public async Task<IActionResult> GetArchiveItems(int archiveId)
        {
            var items = await _context.ArchiveItems
    .Where(i => i.ArchiveId == archiveId)
    .Select(i => new
    {
        i.Category,
        i.Model,
        i.Miqdor,
        i.Dioptriya,
        i.Izoh
    }).ToListAsync();

            return Json(items);
        }




    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteArchive([FromBody] JsonElement data)
    {
        int archiveId = data.GetProperty("ArchiveId").GetInt32();

        var archive = _context.Archives.FirstOrDefault(a => a.Id == archiveId);
        if (archive == null)
            return Json(new { success = false });

        _context.Archives.Remove(archive);
        _context.SaveChanges();

        return Json(new { success = true });
    }







        //  bu kod deyarli toliq ishlaydi


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DownloadAllArchivesPdf()
        {
            var allItems = _context.ArchiveItems
                .Include(a => a.Archive)
                .ToList();

            var lastCategory = allItems
                .OrderByDescending(x => x.Archive.CreatedAt)
                .FirstOrDefault()?.Category;

            // Tartiblangan umumiy jamlanma
            var umumiy = allItems
                .OrderBy(o => o.Category == lastCategory ? 0 : 1)
                .ThenBy(o => o.Category)
                .ThenBy(o => o.Model)
                .ThenBy(o =>
                {
                    if (decimal.TryParse(o.Dioptriya, out var d) && d >= 0)
                        return d;
                    return decimal.MaxValue;
                })
                .ThenByDescending(o =>
                {
                    if (decimal.TryParse(o.Dioptriya, out var d) && d < 0)
                        return d;
                    return decimal.MinValue;
                })
                .GroupBy(x => new { x.Category, x.Model, x.Dioptriya })
                .Select(g => new
                {
                    Category = g.Key.Category,
                    Model = g.Key.Model,
                    Dioptriya = g.Key.Dioptriya,
                    Jami = g.Sum(i => i.Miqdor),
                    Izoh = string.Join(", ", g.Select(i => i.Izoh).Where(z => !string.IsNullOrWhiteSpace(z)).Distinct())
                })
                .ToList();

            // Tartiblangan filial kesimi
            var filialKesim = allItems
                .OrderBy(o => o.Category == lastCategory ? 0 : 1)
                .ThenBy(o => o.Category)
                .ThenBy(o => o.Model)
                .ThenBy(o =>
                {
                    if (decimal.TryParse(o.Dioptriya, out var d) && d >= 0)
                        return d;
                    return decimal.MaxValue;
                })
                .ThenByDescending(o =>
                {
                    if (decimal.TryParse(o.Dioptriya, out var d) && d < 0)
                        return d;
                    return decimal.MinValue;
                })
                .GroupBy(x => new { x.Archive.Filial, x.Category, x.Model, x.Dioptriya })
                .Select(g => new
                {
                    Filial = g.Key.Filial,
                    Category = g.Key.Category,
                    Model = g.Key.Model,
                    Dioptriya = g.Key.Dioptriya,
                    Miqdor = g.Sum(i => i.Miqdor),
                    Izoh = string.Join(", ", g.Select(i => i.Izoh).Where(z => !string.IsNullOrWhiteSpace(z)).Distinct())
                })
                .OrderBy(x => x.Filial)
                .ToList();

            QuestPDF.Settings.License = LicenseType.Community;

            using var ms = new MemoryStream();

            Document.Create(container =>
            {
                // 1️⃣ Umumiy jamlanma sahifasi
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Text("📦 Barcha Buyurtmalar")
                            .SemiBold().FontSize(14).FontColor(Colors.Blue.Darken2);
                        row.ConstantItem(120)
                            .AlignRight()
                            .Text($"{DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(10);
                    });

                    page.Content().Column(col =>
                    {
                        col.Item().PaddingBottom(10)
                            .Text("📊 Umumiy Jamlanma").SemiBold().FontSize(13);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);   // №
                                columns.RelativeColumn(2.5f); // Kategoriya (ozroq qisqardi)
                                columns.RelativeColumn(3.5f); // Model (uzunroq)
                                columns.RelativeColumn(1.5f); // Dioptriya (qisqaroq)
                                columns.RelativeColumn(1.5f); // Jami miqdor (qisqaroq)
                                columns.RelativeColumn(4);   // Izoh
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("№").FontSize(11).SemiBold();
                                header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Kategoriya").FontSize(11).SemiBold();
                                header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Model").FontSize(11).SemiBold();
                                header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Dioptriya").FontSize(11).SemiBold();
                                header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Jami miqdor").FontSize(11).SemiBold();
                                header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Izoh").FontSize(11).SemiBold();
                            });

                            int index = 1;
                            foreach (var u in umumiy)
                            {
                                var bg = index % 2 == 0 ? Colors.White : Colors.Grey.Lighten3;
                                table.Cell().Background(bg).Border(1).Padding(3)
    .Text(index.ToString()).FontSize(11).AlignLeft();

                                table.Cell().Background(bg).Border(1).Padding(3)
                                    .Text(u.Category ?? "-").FontSize(11).AlignLeft();

                                table.Cell().Background(bg).Border(1).Padding(3)
                                    .Text(u.Model ?? "-").FontSize(11).AlignLeft();

                                table.Cell().Background(bg).Border(1).Padding(3)
                                    .Text(u.Dioptriya ?? "-").FontSize(11).AlignLeft();

                                table.Cell().Background(bg).Border(1).Padding(3)
                                    .Text(u.Jami.ToString()).FontSize(11).AlignLeft();

                                table.Cell().Background(bg).Border(1).Padding(3)
                                    .Text(string.IsNullOrWhiteSpace(u.Izoh) ? "-" : u.Izoh)
                                    .FontSize(11)
                                    .AlignLeft();   // <-- uzun bo‘lsa avtomatik pastga tushadi

                                index++;
                            }
                        });
                    });

                    page.Footer().AlignRight().Text($"© {DateTime.Now.Year} Optika Loyihasi").FontSize(10);
                });

                // 2️⃣ Filial kesimi sahifasi
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Text("📦 Barcha Buyurtmalar")
                            .SemiBold().FontSize(14).FontColor(Colors.Blue.Darken2);
                        row.ConstantItem(120)
                            .AlignRight()
                            .Text($"{DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(10);
                    });

                    page.Content().Column(col =>
                    {
                        col.Item().PaddingBottom(10)
                            .Text("🏬 Filial kesimida").SemiBold().FontSize(13);

                        var colors = new[] { Colors.Grey.Lighten3, Colors.Blue.Lighten5, Colors.Green.Lighten5, Colors.Orange.Lighten4 };
                        int colorIndex = 0;
                        int index2 = 1;

                        foreach (var group in filialKesim.GroupBy(x => x.Filial))
                        {
                            var bg = colors[colorIndex % colors.Length];
                            colorIndex++;

                            col.Item().PaddingBottom(5)
                                .Text($"📍 {group.Key}").SemiBold().FontSize(12).FontColor(Colors.Blue.Darken2);

                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(1);   // №
                                    columns.RelativeColumn(2.5f);   // Filial
                                    columns.RelativeColumn(2.5f); // Kategoriya
                                    columns.RelativeColumn(4); // Model (uzunroq)
                                    columns.RelativeColumn(1.5f); // Dioptriya
                                    columns.RelativeColumn(1.5f); // Miqdor
                                    columns.RelativeColumn(3.5f);   // Izoh
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("№").FontSize(11).SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Filial").FontSize(11).SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Kategoriya").FontSize(11).SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Model").FontSize(11).SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Dioptriya").FontSize(11).SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Miqdor").FontSize(11).SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Izoh").FontSize(11).SemiBold();
                                });

                                foreach (var f in group)
                                {
                                    table.Cell().Background(bg).Border(1).Padding(3)
                                        .Text(index2.ToString()).FontSize(11).AlignLeft();

                                    table.Cell().Background(bg).Border(1).Padding(3)
                                        .Text(f.Filial ?? "-").FontSize(11).AlignLeft();

                                    table.Cell().Background(bg).Border(1).Padding(3)
                                        .Text(f.Category ?? "-").FontSize(11).AlignLeft();

                                    table.Cell().Background(bg).Border(1).Padding(3)
                                        .Text(f.Model ?? "-").FontSize(11).AlignLeft();

                                    table.Cell().Background(bg).Border(1).Padding(3)
                                        .Text(f.Dioptriya ?? "-").FontSize(11).AlignLeft();

                                    table.Cell().Background(bg).Border(1).Padding(3)
                                        .Text(f.Miqdor.ToString()).FontSize(11).AlignLeft();

                                    table.Cell().Background(bg).Border(1).Padding(3)
                                        .Text(string.IsNullOrWhiteSpace(f.Izoh) ? "-" : f.Izoh)
                                        .FontSize(11).AlignLeft();

                                    index2++;
                                }

                            });
                        }
                    });

                    page.Footer().AlignRight().Text($"© {DateTime.Now.Year} Optika Loyihasi").FontSize(10);
                });
            }).GeneratePdf(ms);
            var allArchives = _context.Archives.ToList(); foreach (var archive in allArchives) { archive.IsPdfDownloaded = true; }
            _context.SaveChanges();

            return File(ms.ToArray(), "application/pdf", "Barcha_Buyurtmalar.pdf");
        }





        [HttpPost]
        public IActionResult DownloadPdf([FromBody] JsonElement data)
        {
            try
            {
                int archiveId = data.GetProperty("id").GetInt32();

                var archive = _context.Archives
                    .Where(a => a.Id == archiveId)
                    .Select(a => new
                    {
                        a.Filial,
                        a.UserFullName,
                        a.CreatedAt,
                        Items = a.Items.Select(i => new
                        {
                            i.Category,
                            i.Model,
                            i.Dioptriya,
                            i.Miqdor,
                            i.Izoh
                        }).ToList()
                    })
                    .FirstOrDefault();

                if (archive == null)
                    return NotFound("Arxiv topilmadi");

                // Saralash
                var sortedItems = SortOrders(
                    archive.Items,
                    o => o.Category,
                    o => o.Model,
                    o => o.Dioptriya
                );

                QuestPDF.Settings.License = LicenseType.Community;
                using var pdfStream = new MemoryStream();
                var fileName = $"{archive.Filial}_{archive.CreatedAt:dd_MM_yyyy}.pdf";

                int pageSize = 36;
                int totalPages = (int)Math.Ceiling(sortedItems.Count / (double)pageSize);

                Document.Create(container =>
                {
                    for (int pageIndex = 0; pageIndex < totalPages; pageIndex++)
                    {
                        var pageOrders = sortedItems
                            .Skip(pageIndex * pageSize)
                            .Take(pageSize)
                            .ToList();

                        container.Page(page =>
                        {
                            page.Size(PageSizes.A4);
                            page.Margin(10);

                            // Header
                            page.Header().Row(row =>
                            {
                                row.RelativeItem().Column(col =>
                                {
                                    col.Item().Text($"Buyurtma arxivi\n{archive.UserFullName} ({archive.Filial})")
                                        .SemiBold().FontSize(12).FontColor(Colors.Blue.Darken2);
                                    col.Item().Text($"Sahifa {pageIndex + 1} / {totalPages}").FontSize(10);
                                });
                                row.ConstantItem(120)
                                    .Text($"{archive.CreatedAt:dd/MM/yyyy HH:mm}")
                                    .FontSize(10)
                                    .AlignRight();
                            });

                            // Content
                            page.Content().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(0.5f);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(3);
                                });

                                // Header row
                                table.Header(header =>
                                {
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3)
                                        .Text("№").SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3)
                                        .Text("Category").SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3)
                                        .Text("Model").SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3)
                                        .Text("Dioptriya").SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3)
                                        .Text("Miqdor").SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3)
                                        .Text("Izoh").SemiBold();
                                });

                                int index = pageIndex * pageSize + 1;
                                for (int i = 0; i < pageOrders.Count; i++)
                                {
                                    var o = pageOrders[i];
                                    var bgColor = i % 2 == 0 ? Colors.White : Colors.Grey.Lighten3;

                                    table.Cell().Background(bgColor).Border(1).Padding(3)
                                        .Text(index.ToString());
                                    table.Cell().Background(bgColor).Border(1).Padding(3)
                                        .Text(string.IsNullOrWhiteSpace(o.Category) ? "-" : o.Category);
                                    table.Cell().Background(bgColor).Border(1).Padding(3)
                                        .Text(o.Model ?? "");
                                    table.Cell().Background(bgColor).Border(1).Padding(3)
                                        .Text(o.Dioptriya ?? "");
                                    table.Cell().Background(bgColor).Border(1).Padding(3)
                                        .Text(o.Miqdor.ToString());
                                    table.Cell().Background(bgColor).Border(1).Padding(3)
                                        .Text(o.Izoh ?? "");

                                    index++;
                                }
                            });

                            // Footer
                            page.Footer()
                                .AlignRight()
                                .Text($"© {DateTime.Now.Year} Optika Loyihasi")
                                .FontSize(10);
                        });
                    }
                }).GeneratePdf(pdfStream);

                pdfStream.Position = 0;
                return File(pdfStream.ToArray(), "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return Content("PDF yaratishda xatolik yuz berdi: " + ex.Message);
            }
        }


        // Saralash method
        private List<T> SortOrders<T>(
            IEnumerable<T> orders,
            Func<T, string> getCategory,
            Func<T, string> getModel,
            Func<T, string> getDioptriya)
        {
            return orders
                .OrderBy(o => getCategory(o) ?? "")
                .ThenBy(o => getModel(o) ?? "")
                .ThenBy(o =>
                {
                    if (decimal.TryParse(getDioptriya(o), out var d))
                    {
                        // Avval manfiylar, keyin musbatlar
                        return d < 0 ? 0 : 1;
                    }
                    return 2; // agar parse bo‘lmasa oxirida turadi
                })
                .ThenBy(o =>
                {
                    if (decimal.TryParse(getDioptriya(o), out var d))
                    {
                        if (d < 0)
                        {
                            // manfiylar kamayib borishi kerak (-1 > -2 > -3)
                            return -d; // abs qilamiz, chunki -3 < -2 bo‘ladi
                        }
                        else
                        {
                            // musbatlar o‘sib borishi kerak (+1 < +2 < +3)
                            return d;
                        }
                    }
                    return decimal.MaxValue;
                })
                .ToList();
        }

























        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ShareAllArchivesTelegram()
        {
            var allItems = _context.ArchiveItems
                .Include(a => a.Archive)
                .ToList();

            if (!allItems.Any())
                return Json(new { success = false, message = "Arxiv bo‘sh, PDF yaratib bo‘lmaydi." });

            var lastCategory = allItems
                .OrderByDescending(x => x.Archive.CreatedAt)
                .FirstOrDefault()?.Category;

            // Umumiy jamlanma
            var umumiy = allItems
                .OrderBy(o => o.Category == lastCategory ? 0 : 1)
                .ThenBy(o => o.Category)
                .ThenBy(o => o.Model)
                .ThenBy(o =>
                {
                    if (decimal.TryParse(o.Dioptriya, out var d) && d >= 0)
                        return d;
                    return decimal.MaxValue;
                })
                .ThenByDescending(o =>
                {
                    if (decimal.TryParse(o.Dioptriya, out var d) && d < 0)
                        return d;
                    return decimal.MinValue;
                })
                .GroupBy(x => new { x.Category, x.Model, x.Dioptriya })
                .Select(g => new
                {
                    Category = g.Key.Category,
                    Model = g.Key.Model,
                    Dioptriya = g.Key.Dioptriya,
                    Jami = g.Sum(i => i.Miqdor),
                    Izoh = string.Join(", ", g.Select(i => i.Izoh).Where(z => !string.IsNullOrWhiteSpace(z)).Distinct())
                })
                .ToList();

            // Filial kesimi
            var filialKesim = allItems
                .OrderBy(o => o.Category == lastCategory ? 0 : 1)
                .ThenBy(o => o.Category)
                .ThenBy(o => o.Model)
                .ThenBy(o =>
                {
                    if (decimal.TryParse(o.Dioptriya, out var d) && d >= 0)
                        return d;
                    return decimal.MaxValue;
                })
                .ThenByDescending(o =>
                {
                    if (decimal.TryParse(o.Dioptriya, out var d) && d < 0)
                        return d;
                    return decimal.MinValue;
                })
                .GroupBy(x => new { x.Archive.Filial, x.Category, x.Model, x.Dioptriya })
                .Select(g => new
                {
                    Filial = g.Key.Filial,
                    Category = g.Key.Category,
                    Model = g.Key.Model,
                    Dioptriya = g.Key.Dioptriya,
                    Miqdor = g.Sum(i => i.Miqdor),
                    Izoh = string.Join(", ", g.Select(i => i.Izoh).Where(z => !string.IsNullOrWhiteSpace(z)).Distinct())
                })
                .OrderBy(x => x.Filial)
                .ToList();

            QuestPDF.Settings.License = LicenseType.Community;

            using var ms = new MemoryStream();

            // PDF yaratish
            Document.Create(container =>
            {
                // 1️⃣ Umumiy jamlanma sahifasi
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Text("📦 Barcha Buyurtmalar")
                            .SemiBold().FontSize(14).FontColor(Colors.Blue.Darken2);
                        row.ConstantItem(120)
                            .AlignRight()
                            .Text($"{DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(10);
                    });

                    page.Content().Column(col =>
                    {
                        col.Item().PaddingBottom(10)
                            .Text("📊 Umumiy Jamlanma").SemiBold().FontSize(13);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2.5f);
                                columns.RelativeColumn(3.5f);
                                columns.RelativeColumn(1.5f);
                                columns.RelativeColumn(1.5f);
                                columns.RelativeColumn(4);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("№").FontSize(11).SemiBold();
                                header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Kategoriya").FontSize(11).SemiBold();
                                header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Model").FontSize(11).SemiBold();
                                header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Dioptriya").FontSize(11).SemiBold();
                                header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Jami miqdor").FontSize(11).SemiBold();
                                header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Izoh").FontSize(11).SemiBold();
                            });

                            int index = 1;
                            foreach (var u in umumiy)
                            {
                                var bg = index % 2 == 0 ? Colors.White : Colors.Grey.Lighten3;
                                table.Cell().Background(bg).Border(1).Padding(3).Text(index.ToString()).FontSize(11).AlignLeft();
                                table.Cell().Background(bg).Border(1).Padding(3).Text(u.Category ?? "-").FontSize(11).AlignLeft();
                                table.Cell().Background(bg).Border(1).Padding(3).Text(u.Model ?? "-").FontSize(11).AlignLeft();
                                table.Cell().Background(bg).Border(1).Padding(3).Text(u.Dioptriya ?? "-").FontSize(11).AlignLeft();
                                table.Cell().Background(bg).Border(1).Padding(3).Text(u.Jami.ToString()).FontSize(11).AlignLeft();
                                table.Cell().Background(bg).Border(1).Padding(3).Text(string.IsNullOrWhiteSpace(u.Izoh) ? "-" : u.Izoh).FontSize(11).AlignLeft();
                                index++;
                            }
                        });
                    });

                    page.Footer().AlignRight().Text($"© {DateTime.Now.Year} Optika Loyihasi").FontSize(10);
                });

                // 2️⃣ Filial kesimi sahifasi
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Text("📦 Barcha Buyurtmalar")
                            .SemiBold().FontSize(14).FontColor(Colors.Blue.Darken2);
                        row.ConstantItem(120)
                            .AlignRight()
                            .Text($"{DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(10);
                    });

                    page.Content().Column(col =>
                    {
                        col.Item().PaddingBottom(10)
                            .Text("🏬 Filial kesimida").SemiBold().FontSize(13);

                        var colors = new[] { Colors.Grey.Lighten3, Colors.Blue.Lighten5, Colors.Green.Lighten5, Colors.Orange.Lighten4 };
                        int colorIndex = 0;
                        int index2 = 1;

                        foreach (var group in filialKesim.GroupBy(x => x.Filial))
                        {
                            var bg = colors[colorIndex % colors.Length];
                            colorIndex++;

                            col.Item().PaddingBottom(5)
                                .Text($"📍 {group.Key}").SemiBold().FontSize(12).FontColor(Colors.Blue.Darken2);

                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(2.5f);
                                    columns.RelativeColumn(2.5f);
                                    columns.RelativeColumn(4);
                                    columns.RelativeColumn(1.5f);
                                    columns.RelativeColumn(1.5f);
                                    columns.RelativeColumn(3.5f);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("№").FontSize(11).SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Filial").FontSize(11).SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Kategoriya").FontSize(11).SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Model").FontSize(11).SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Dioptriya").FontSize(11).SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Miqdor").FontSize(11).SemiBold();
                                    header.Cell().Background("#E0F7FA").Border(1).Padding(3).Text("Izoh").FontSize(11).SemiBold();
                                });

                                foreach (var f in group)
                                {
                                    table.Cell().Background(bg).Border(1).Padding(3).Text(index2.ToString()).FontSize(11).AlignLeft();
                                    table.Cell().Background(bg).Border(1).Padding(3).Text(f.Filial ?? "-").FontSize(11).AlignLeft();
                                    table.Cell().Background(bg).Border(1).Padding(3).Text(f.Category ?? "-").FontSize(11).AlignLeft();
                                    table.Cell().Background(bg).Border(1).Padding(3).Text(f.Model ?? "-").FontSize(11).AlignLeft();
                                    table.Cell().Background(bg).Border(1).Padding(3).Text(f.Dioptriya ?? "-").FontSize(11).AlignLeft();
                                    table.Cell().Background(bg).Border(1).Padding(3).Text(f.Miqdor.ToString()).FontSize(11).AlignLeft();
                                    table.Cell().Background(bg).Border(1).Padding(3).Text(string.IsNullOrWhiteSpace(f.Izoh) ? "-" : f.Izoh).FontSize(11).AlignLeft();
                                    index2++;
                                }
                            });
                        }
                    });

                    page.Footer().AlignRight().Text($"© {DateTime.Now.Year} Optika Loyihasi").FontSize(10);
                });
            }).GeneratePdf(ms);

            // Telegram ga yuborish
            if (ms.Length == 0)
                return Json(new { success = false, message = "PDF fayl bo‘sh, yuborib bo‘lmaydi." });

            ms.Position = 0;
            string botToken = "7605699975:AAEch4aeEjo3kWSfaVNuRn-WuYKGYEPLFfU";
            var bot = new Telegram.Bot.TelegramBotClient(botToken);

            // 🔹 Bazadagi barcha chat ID’larni olish
            var allChatIds = _context.TelegramChats // bu jadvalda foydalanuvchi ID bo‘lishi kerak
                .Select(u => u.ChatId)
                .Distinct()
                .ToList();

            if (!allChatIds.Any())
                return Json(new { success = false, message = "Bazadan hech qanday Telegram ID topilmadi." });

            // 🔹 Har bir foydalanuvchiga yuborish
            foreach (var chatId in allChatIds)
            {
                ms.Position = 0; // faylni boshidan o‘qish uchun
                try
                {
                    await bot.SendDocumentAsync(
                        chatId: chatId,
                        document: new Telegram.Bot.Types.InputFileStream(ms, $"Buyurtmalar_{DateTime.Now:yyyy-MM-dd_HH-mm}.pdf"),
                        caption: "📦 Barcha buyurtmalar PDF fayli"
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Xatolik: {chatId} ga yuborilmadi. Sabab: {ex.Message}");
                }
            }

            var allArchives = _context.Archives.ToList();
            foreach (var archive in allArchives)
                archive.IsTelegramShared = true;
            _context.SaveChanges();

            return Json(new { success = true, message = $"PDF {allChatIds.Count} ta foydalanuvchiga yuborildi." });
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearAllArchives()
        {
            try
            {
                var allItems = _context.ArchiveItems.ToList();
                var allArchives = _context.Archives.ToList();

                if (allItems.Any())
                    _context.ArchiveItems.RemoveRange(allItems);

                if (allArchives.Any())
                    _context.Archives.RemoveRange(allArchives);

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Barcha arxiv buyurtmalari o‘chirildi" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Xatolik yuz berdi: " + ex.Message });
            }
        }










        public IActionResult FeedBack()
        {
            var fullname = HttpContext.Session.GetString("FullName"); // Sessiondan olish
            ViewBag.FullName = fullname ?? "Noma’lum foydalanuvchi";
            return View();
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendFeedback([FromBody] FeedBackDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Message))
                return Json(new { success = false });

            // Sessiondan olish
            var fullname = HttpContext.Session.GetString("FullName");

            if (string.IsNullOrEmpty(fullname))
                return Json(new { success = false, error = "Foydalanuvchi sessiyadan topilmadi" });

            var fb = new Models.FeedBack
            {
                FullName = fullname,
                Phone = dto.Phone,
                Message = dto.Message,
                CreatedAt = DateTime.Now
            };

            _context.Feedbacks.Add(fb);
            _context.SaveChanges();

            return Json(new { success = true });
        }




        public IActionResult AdminFeedBack()
        {
            var feedbacks = _context.Feedbacks
                .OrderByDescending(f => f.CreatedAt)
                .ToList();

            return View(feedbacks);
        }



        [HttpGet]
        public IActionResult ExportToPdf()
        {
            var feedbacks = _context.Feedbacks.OrderByDescending(f => f.CreatedAt).ToList();
            if (!feedbacks.Any())
            {
                TempData["Error"] = "PDF yaratish uchun takliflar topilmadi.";
                return RedirectToAction("AdminFeedBack");
            }

            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
            using var ms = new MemoryStream();

            QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(QuestPDF.Helpers.PageSizes.A4);
                    page.Margin(30);
                    page.PageColor("#FFFFFF");

                    // ✅ To‘g‘ri yozilishi (Element orqali)
                    page.Header().Element(header =>
                    {
                        header.Text("📬 Foydalanuvchi Takliflari")
                              .Bold()
                              .FontSize(18)
                              .AlignCenter();
                    });

                    // Jadval
                    page.Content().PaddingVertical(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(5);
                            columns.RelativeColumn(3);
                        });

                        table.Header(header =>
                        {
                            string headerBg = "#DDEEFF";
                            header.Cell().Background(headerBg).Border(1).Padding(5).Text("Ism Familiya").Bold();
                            header.Cell().Background(headerBg).Border(1).Padding(5).Text("Telefon").Bold();
                            header.Cell().Background(headerBg).Border(1).Padding(5).Text("Taklif matni").Bold();
                            header.Cell().Background(headerBg).Border(1).Padding(5).Text("Sana").Bold();
                        });

                        int index = 1;
                        foreach (var f in feedbacks)
                        {
                            var bg = index % 2 == 0 ? "#FFFFFF" : "#F8F9FA";
                            table.Cell().Background(bg).Border(0.5f).Padding(5).Text(f.FullName ?? "-");
                            table.Cell().Background(bg).Border(0.5f).Padding(5).Text(f.Phone ?? "-");
                            table.Cell().Background(bg).Border(0.5f).Padding(5).Text(f.Message ?? "-");
                            table.Cell().Background(bg).Border(0.5f).Padding(5).Text(f.CreatedAt.ToString("dd.MM.yyyy HH:mm"));
                            index++;
                        }
                    });

                    // Footer
                    page.Footer()
                        .AlignRight()
                        .Text($"Sahifa yaratilgan: {DateTime.Now:dd.MM.yyyy HH:mm}")
                        .FontSize(10)
                        .FontColor("#777");
                });
            }).GeneratePdf(ms);

            return File(ms.ToArray(), "application/pdf", $"Takliflar_{DateTime.Now:yyyy_MM_dd}.pdf");
        }



        [HttpPost]
        public IActionResult ClearAllFeedBack()
        {
            var all = _context.Feedbacks.ToList();
            if (!all.Any())
            {
                TempData["Error"] = "O‘chirish uchun hech qanday taklif yo‘q.";
                return RedirectToAction("AdminFeedBack");
            }

            _context.Feedbacks.RemoveRange(all);
            _context.SaveChanges();

            TempData["Success"] = "Barcha takliflar muvaffaqiyatli o‘chirildi!";
            return RedirectToAction("AdminFeedBack");
        }




        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Privacy()
        {
            return View();
        }


        // Foydalanuvchilar ro'yxatini ko'rsatish (GET)

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }





        [HttpGet]
        public IActionResult AddUser()
        {
            var users = _context.Users.OrderBy(u => u.FullName).ToList();
            return View(users);
        }


        // Yangi foydalanuvchi qo‘shish (POST)
        [HttpPost]
        public IActionResult AddUser(Users user)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "⚠️ Ma’lumotlarni to‘g‘ri kiriting!";
            }
            else
            {
                // UserId takrorlanmasligini tekshirish
                bool exists = _context.Users.Any(u => u.UserId == user.UserId);
                if (exists)
                {
                    TempData["Error"] = "❌ Bu User ID allaqachon mavjud!";
                }
                else
                {
                    _context.Users.Add(user);
                    _context.SaveChanges();
                    TempData["Success"] = "✅ Yangi foydalanuvchi muvaffaqiyatli qo‘shildi!";
                }
            }

            var users = _context.Users.OrderBy(u => u.FullName).ToList();
            return View("AddUser", users);
        }


        // Foydalanuvchini tahrirlash (POST)
        [HttpPost]
        public IActionResult EditUser(Users user)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "⚠️ Ma’lumotlarni to‘g‘ri kiriting!";
            }
            else
            {
                var existingUser = _context.Users.Find(user.Id);
                if (existingUser != null)
                {
                    // Agar tahrirlanayotgan UserId boshqasiga tegishli bo‘lmasa
                    bool duplicate = _context.Users.Any(u => u.UserId == user.UserId && u.Id != user.Id);
                    if (duplicate)
                    {
                        TempData["Error"] = "❌ Bu User ID boshqa foydalanuvchiga tegishli!";
                    }
                    else
                    {
                        existingUser.FullName = user.FullName;
                        existingUser.Phone = user.Phone;
                        existingUser.UserId = user.UserId;
                        existingUser.Parol = user.Parol;
                        existingUser.Role = user.Role;

                        _context.SaveChanges();
                        TempData["Success"] = "✅ Foydalanuvchi ma’lumotlari yangilandi!";
                    }
                }
                else
                {
                    TempData["Error"] = "❌ Foydalanuvchi topilmadi!";
                }
            }

            var users = _context.Users.OrderBy(u => u.FullName).ToList();
            return View("AddUser", users);
        }


        // Foydalanuvchini o'chirish (GET)
        [HttpGet]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
                TempData["Success"] = "Foydalanuvchi o‘chirildi!";
            }
            else
            {
                TempData["Error"] = "Foydalanuvchi topilmadi!";
            }
            return RedirectToAction("AddUser");
        }








        [HttpGet]
        public IActionResult TelegramChatId()
        {
            var chats = _context.TelegramChats
                .OrderBy(c => c.FullName)
                .ToList();
            return View(chats);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddChat(TelegramChat chat)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "⚠️ Ma’lumotlarni to‘ldirishda xatolik!";
            }
            else
            {
                // Avval shu ChatId bor-yo‘qligini tekshiramiz
                bool exists = _context.TelegramChats.Any(c => c.ChatId == chat.ChatId);
                if (exists)
                {
                    TempData["Error"] = "❌ Bu Chat ID allaqachon mavjud!";
                }
                else
                {
                    _context.TelegramChats.Add(chat);
                    _context.SaveChanges();
                    TempData["Success"] = "✅ Chat ID muvaffaqiyatli qo‘shildi!";
                }
            }

            var chats = _context.TelegramChats.OrderBy(c => c.FullName).ToList();
            return View("TelegramChatId", chats);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteChat(int id)
        {
            var chat = _context.TelegramChats.FirstOrDefault(c => c.Id == id);
            if (chat != null)
            {
                _context.TelegramChats.Remove(chat);
                _context.SaveChanges();
                TempData["Success"] = "🗑️ Chat ID muvaffaqiyatli o‘chirildi!";
            }
            else
            {
                TempData["Error"] = "❌ Chat topilmadi!";
            }

            var chats = _context.TelegramChats.OrderBy(c => c.FullName).ToList();
            return View("TelegramChatId", chats);
        }









       
        






       

    }
}
