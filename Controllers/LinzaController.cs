    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using Neo_Sites.Models;
    using QuestPDF.Fluent;
    using QuestPDF.Helpers;
    using QuestPDF.Infrastructure;
    using System;
    using System.Threading;

    namespace Neo_Sites.Controllers
    {
        public class LinzaController : Controller
        {
            private readonly ApplicationDbContext _context;

            public LinzaController(ApplicationDbContext context)
            {
                _context = context;
            }
            public IActionResult Rangsiz() => View();
            public IActionResult Rangli() => View();
            public IActionResult Kaplya() => View();
            public IActionResult Aksessuar() => View();
            public IActionResult Oprava() => View();
            public IActionResult Gatoviy() => View();
            public IActionResult Antikomp() => View();

            //GET: Profile
            public IActionResult Profil()
            {

                var fullName = HttpContext.Session.GetString("FullName");
                var branch = HttpContext.Session.GetString("Branch");
                var role = HttpContext.Session.GetString("Role");

                ViewBag.FullName = fullName ?? "Noma'lum";
                ViewBag.Branch = branch ?? "Noma'lum";

                var ordersList = _context.Orders.ToList(); // serverdan barcha orderlarni olamiz

                var aksessuar = _context.Aksessuar
                    .AsEnumerable() // LINQ to Objects bilan ishlaymiz
                    .Select(a => new ProfileOrderDto
                    {
                        Id = a.Id,
                        OrderId = ordersList
                            .Where(o => o.ProductId == a.Id &&
                                        string.Equals(o.Category?.Trim(), a.Category?.Trim(), StringComparison.OrdinalIgnoreCase))
                            .Select(o => o.Id)
                            .FirstOrDefault(),
                        Model = a.Nomi,
                        Dioptriya = "",
                        Miqdor = a.Miqdor,
                        Narx = a.Narx ?? 0,
                        Izoh = a.Izoh,
                        Category = a.Category,
                        CreatedAt = DateTime.Now
                    }).ToList();



                var antikompyuter = _context.Antikompyuter
                    .AsEnumerable() // LINQ to Objects bilan ishlaymiz
                    .Select(a => new ProfileOrderDto
                    {
                        Id = a.Id,
                        OrderId = ordersList
                            .Where(o => o.ProductId == a.Id &&
                                        string.Equals(o.Category?.Trim(), a.Category?.Trim(), StringComparison.OrdinalIgnoreCase))
                            .Select(o => o.Id)
                            .FirstOrDefault(),
                    Model = a.Nomi,
                    Dioptriya = "",
                    Miqdor = a.Miqdor,
                    Narx = a.Narx ?? 0,
                    Izoh = a.Izoh,
                    Category = a.Category,
                    CreatedAt = DateTime.Now
                }).ToList();

                var gatoviy = _context.Gatoviy.AsEnumerable() // LINQ to Objects bilan ishlaymiz
                    .Select(g => new ProfileOrderDto
                    {
                        Id = g.Id,
                        OrderId = ordersList
                            .Where(o => o.ProductId == g.Id &&
                                        string.Equals(o.Category?.Trim(), g.Category?.Trim(), StringComparison.OrdinalIgnoreCase))
                            .Select(o => o.Id)
                            .FirstOrDefault(),
                        Model = g.Nomi + " " + (g.Model ?? ""),
                    Dioptriya = g.Dioptriya,
                    Miqdor = g.Miqdor,
                    Narx = g.Narx ?? 0,
                    Izoh = g.Izoh,
                    Category = g.Category,
                    CreatedAt = g.CreatedAt
                }).ToList();

                var kapliya = _context.Kapliyalar
                    .AsEnumerable() // LINQ to Objects bilan ishlaymiz
                    .Select(k => new ProfileOrderDto
                    {
                        Id = k.Id,
                        OrderId = ordersList
                            .Where(o => o.ProductId == k.Id &&
                                        string.Equals(o.Category?.Trim(), k.Category?.Trim(), StringComparison.OrdinalIgnoreCase))
                            .Select(o => o.Id)
                            .FirstOrDefault(),
                        Model = k.Nomi + " " + (k.Turi ?? ""),
                    Dioptriya = "",
                    Miqdor = k.Miqdor,
                    Narx = k.Narx ?? 0,
                    Izoh = k.Izoh,
                    Category = k.Category,
                    CreatedAt = DateTime.Now
                }).ToList();

                var oprava = _context.Opravalar.AsEnumerable() // LINQ to Objects bilan ishlaymiz
                    .Select(op => new ProfileOrderDto
                    {
                        Id = op.Id,
                        OrderId = ordersList
                            .Where(o => o.ProductId == op.Id &&
                                        string.Equals(o.Category?.Trim(), op.Category?.Trim(), StringComparison.OrdinalIgnoreCase))
                            .Select(o => o.Id)
                            .FirstOrDefault(),
                        Model = op.Nomi,
                    Dioptriya = "",
                    Miqdor = op.Miqdor,
                    Narx = op.Narx ?? 0,
                    Izoh = op.Izoh,
                    Category = op.Category,
                    CreatedAt = DateTime.Now
                }).ToList();

                var rangli = _context.Rangli.AsEnumerable() // LINQ to Objects bilan ishlaymiz
                    .Select(r => new ProfileOrderDto
                    {
                        Id = r.Id,
                        OrderId = ordersList
                            .Where(o => o.ProductId ==r.Id &&
                                        string.Equals(o.Category?.Trim(), r.Category?.Trim(), StringComparison.OrdinalIgnoreCase))
                            .Select(o => o.Id)
                            .FirstOrDefault(),
                        Model = r.Nomi + " " + (r.Turi ?? ""),
                    Dioptriya = r.Dioptriya.ToString(),
                    Miqdor = r.Miqdor,
                    Narx = r.Narx ?? 0,
                    Izoh = r.Izoh,
                    Category = r.Category,
                    CreatedAt = DateTime.Now
                }).ToList();

                var rangsiz = _context.Rangsiz.AsEnumerable() // LINQ to Objects bilan ishlaymiz
                    .Select(r => new ProfileOrderDto
                    {
                        Id = r.Id,
                        OrderId = ordersList
                            .Where(o => o.ProductId == r.Id &&
                                        string.Equals(o.Category?.Trim(), r.Category?.Trim(), StringComparison.OrdinalIgnoreCase))
                            .Select(o => o.Id)
                            .FirstOrDefault(),
                    Model = r.Nomi,
                    Dioptriya = r.Dioptriya,
                    Miqdor = r.Miqdor,
                    Narx = r.Narx ?? 0,
                    Izoh = r.Izoh,
                    Category = r.Category,
                    CreatedAt = DateTime.Now
                }).ToList();

                var allOrders = aksessuar.Concat(antikompyuter)
                   .Concat(gatoviy)
                   .Concat(kapliya)
                   .Concat(oprava)
                   .Concat(rangli)
                   .Concat(rangsiz)
                   .ToList();

                // Oxirgi tanlangan kategoriya boshida chiqadi
                var lastCategory = allOrders.OrderByDescending(x => x.CreatedAt)
                                  .FirstOrDefault()?.Category;

                var orders = allOrders
                    .OrderBy(o => o.Category == lastCategory ? 0 : 1)  // oxirgi qo‘shilgan kategoriya boshida
                    .ThenBy(o => o.Category)                            // keyingi kategoriyalar
                    .ThenBy(o => o.Model)                               // nomi bo‘yicha guruhlash
                    .ThenBy(o =>
                    {
                        // Musbat dioptriyalar oshib boradi
                        if (decimal.TryParse(o.Dioptriya, out var d) && d >= 0)
                            return d;
                        return decimal.MaxValue;
                    })
                    .ThenByDescending(o =>
                    {
                        // Manfiy dioptriyalar kamayadi
                        if (decimal.TryParse(o.Dioptriya, out var d) && d < 0)
                            return d;
                        return decimal.MinValue;
                    })
                    .ToList();


                var viewModel = new ProfilPageViewModel
                {
                    ProfileOrders = orders,          // eski orders ishlashini saqlash
                    Orders = _context.Orders.ToList() // yangi Orders list
                };

                if (role == "Admin")
                    return View("~/Views/Home/Admin.cshtml", viewModel);
                else
                    return View("~/Views/Linza/Profil.cshtml", viewModel);
            }









        






        







            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> MarkAsSent([FromBody] List<int> ids)
            {
                if (ids == null || !ids.Any())
                    return Json(new { success = false, message = "Hech qanday buyurtma tanlanmadi." });

                try
                {
                    // Barcha tanlangan buyurtmalarni Orders jadvalidan olish
                    var orders = await _context.Orders
                        .Where(o => ids.Contains(o.Id))
                        .ToListAsync();

                    if (!orders.Any())
                        return Json(new { success = false, message = "Buyurtmalar topilmadi." });

                    // Arxiv yozuvi yaratish
                    var archive = new Archive
                    {
                        Filial = HttpContext.Session.GetString("Branch") ?? "Noma'lum",
                        UserFullName = HttpContext.Session.GetString("FullName") ?? "Noma'lum",
                        CreatedAt = DateTime.Now,
                        Items = new List<ArchiveItem>()
                    };

                    // Category → DbSet mapping
                    var categoryMap = new Dictionary<string, Func<int, Task>>()
                    {
                        ["Аксессуар"] = async id => { var x = await _context.Aksessuar.FindAsync(id); if (x != null) _context.Aksessuar.Remove(x); },
                        ["Антикомп"] = async id => { var x = await _context.Antikompyuter.FindAsync(id); if (x != null) _context.Antikompyuter.Remove(x); },
                        ["Готовые"] = async id => { var x = await _context.Gatoviy.FindAsync(id); if (x != null) _context.Gatoviy.Remove(x); },
                        ["Капля"] = async id => { var x = await _context.Kapliyalar.FindAsync(id); if (x != null) _context.Kapliyalar.Remove(x); },
                        ["Оправа"] = async id => { var x = await _context.Opravalar.FindAsync(id); if (x != null) _context.Opravalar.Remove(x); },
                        ["Цветная линза"] = async id => { var x = await _context.Rangli.FindAsync(id); if (x != null) _context.Rangli.Remove(x); },
                        ["Контакт линза"] = async id => { var x = await _context.Rangsiz.FindAsync(id); if (x != null) _context.Rangsiz.Remove(x); }
                    };

                    // Har bir buyurtmani arxivga ko‘chirish va tegishli jadvaldan o‘chirish
                    foreach (var o in orders)
                    {
                        archive.Items.Add(new ArchiveItem
                        {
                            Category = o.Category ?? "",
                            Model = o.Model ?? "",
                            Dioptriya = o.Dioptriya ?? "",
                            Miqdor = o.Miqdor,
                            Izoh = o.Izoh ?? ""
                        });

                        if (!string.IsNullOrEmpty(o.Category) && categoryMap.ContainsKey(o.Category))
                        {
                            await categoryMap[o.Category](o.ProductId);
                        }
                    }

                    _context.Archives.Add(archive);

                    // Orders jadvalidan ham butunlay o‘chirish
                    _context.Orders.RemoveRange(orders);

                    await _context.SaveChangesAsync();

                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    var innerMsg = ex.InnerException != null ? ex.InnerException.Message : "";
                    return Json(new { success = false, message = $"Xatolik yuz berdi: {ex.Message} | Inner: {innerMsg}" });
                }
            }













            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult DeleteRows([FromBody] List<ProfileOrderDto> items)
            {
                if (items == null || !items.Any())
                    return BadRequest(new { success = false, message = "Hech narsa tanlanmadi" });

                foreach (var item in items)
                {
                    // Mahsulotni kategoriyasi bo‘yicha topib o‘chirish
                    switch (item.Category)
                    {
                        case "Аксессуар":
                            var aks = _context.Aksessuar.FirstOrDefault(x => x.Id == item.Id);
                            if (aks != null) _context.Aksessuar.Remove(aks);
                            break;

                        case "Антикомп":
                            var anti = _context.Antikompyuter.FirstOrDefault(x => x.Id == item.Id);
                            if (anti != null) _context.Antikompyuter.Remove(anti);
                            break;

                        case "Готовые":
                            var gat = _context.Gatoviy.FirstOrDefault(x => x.Id == item.Id);
                            if (gat != null) _context.Gatoviy.Remove(gat);
                            break;

                        case "Капля":
                            var kap = _context.Kapliyalar.FirstOrDefault(x => x.Id == item.Id);
                            if (kap != null) _context.Kapliyalar.Remove(kap);
                            break;

                        case "Оправа":
                            var oprava = _context.Opravalar.FirstOrDefault(x => x.Id == item.Id);
                            if (oprava != null) _context.Opravalar.Remove(oprava);
                            break;

                        case "Цветная линза":
                            var rangli = _context.Rangli.FirstOrDefault(x => x.Id == item.Id);
                            if (rangli != null) _context.Rangli.Remove(rangli);
                            break;

                        case "Контакт линза":
                            var rangsiz = _context.Rangsiz.FirstOrDefault(x => x.Id == item.Id);
                            if (rangsiz != null) _context.Rangsiz.Remove(rangsiz);
                            break;
                    }

                    // Orders jadvalidan ham shu productId bo‘yicha o‘chirish
                    var orders = _context.Orders
                        .Where(o => o.ProductId == item.Id && o.Category == item.Category)
                        .ToList();


                    if (orders.Any())
                        _context.Orders.RemoveRange(orders);
                }

                _context.SaveChanges();
                return Ok(new { success = true });
            }


            // ✅ Saqlash (masalan, miqdor yoki narx o‘zgartirilsa)
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Save([FromBody] ProfileOrderDto item)
            {
                if (item == null || item.Id <= 0)
                    return BadRequest(new { success = false, message = "Id yoki ma'lumot kelmadi" });

                // Kategoriya bo‘yicha tegishli jadvalni topish va yangilash
                switch (item.Category)
                {
                    case "Аксессуар":
                        var aks = _context.Aksessuar.FirstOrDefault(x => x.Id == item.Id);
                        if (aks != null)
                        {
                            aks.Miqdor = item.Miqdor;
                            aks.Izoh = item.Izoh;
                            _context.Aksessuar.Update(aks);
                        }
                        break;

                    case "Антикомп":
                        var anti = _context.Antikompyuter.FirstOrDefault(x => x.Id == item.Id);
                        if (anti != null)
                        {
                            anti.Miqdor = item.Miqdor;
                            anti.Izoh = item.Izoh;
                            _context.Antikompyuter.Update(anti);
                        }
                        break;

                    case "Готовые":
                        var gat = _context.Gatoviy.FirstOrDefault(x => x.Id == item.Id);
                        if (gat != null)
                        {
                            gat.Miqdor = item.Miqdor;
                            gat.Izoh = item.Izoh;
                            _context.Gatoviy.Update(gat);
                        }
                        break;

                    case "Капля":
                        var kap = _context.Kapliyalar.FirstOrDefault(x => x.Id == item.Id);
                        if (kap != null)
                        {
                            kap.Miqdor = item.Miqdor;
                            kap.Izoh = item.Izoh;
                            _context.Kapliyalar.Update(kap);
                        }
                        break;

                    case "Оправа":
                        var oprava = _context.Opravalar.FirstOrDefault(x => x.Id == item.Id);
                        if (oprava != null)
                        {
                            oprava.Miqdor = item.Miqdor;
                            oprava.Izoh = item.Izoh;
                            _context.Opravalar.Update(oprava);
                        }
                        break;

                    case "Цветная линза":
                        var rangli = _context.Rangli.FirstOrDefault(x => x.Id == item.Id);
                        if (rangli != null)
                        {
                            rangli.Miqdor = item.Miqdor;
                            rangli.Izoh = item.Izoh;
                            _context.Rangli.Update(rangli);
                        }
                        break;

                    case "Контакт линза":
                        var rangsiz = _context.Rangsiz.FirstOrDefault(x => x.Id == item.Id);
                        if (rangsiz != null)
                        {
                            rangsiz.Miqdor = item.Miqdor;
                            rangsiz.Izoh = item.Izoh;
                            _context.Rangsiz.Update(rangsiz);
                        }
                        break;
                }

                // Orders jadvalini ham yangilash
                var order = _context.Orders
                    .FirstOrDefault(o => o.ProductId == item.Id && o.Category == item.Category);

                if (order != null)
                {
                    order.Miqdor = item.Miqdor;
                    order.Izoh = item.Izoh;
                    _context.Orders.Update(order);
                }

                _context.SaveChanges();
                return Ok(new { success = true });
            }















            private string GetUserId()
            {
                return HttpContext.Session.GetString("UserId") ?? "Guest";
            }

            [HttpPost]
            public IActionResult SaveRangli([FromBody] List<Rangli> items)
            {
                if (items == null || !items.Any())
                    return Json(new { success = false, message = "Hech narsa tanlanmadi!" });

                foreach (var item in items)
                {
                    _context.Rangli.Add(item);
                    _context.SaveChanges(); // ❗️ shu paytda item.Id generatsiya qilinadi

                    var order = new Order
                    {
                        UserId = GetUserId(),
                        ProductId = item.Id,  // endi Id 0 emas
                        Category = item.Category,
                        Model = $"{item.Nomi} {item.Turi}",
                        Narx = item.Narx,
                        Dioptriya = item.Dioptriya?.ToString(),
                        Miqdor = item.Miqdor,
                        Izoh = item.Izoh,
                        Filial = HttpContext.Session.GetString("Branch") ?? "-",
                        CreatedAt = DateTime.Now
                    };

                    _context.Orders.Add(order);
                    _context.SaveChanges(); // Orders ham bazaga yoziladi
                }

                return Json(new
                {
                    success = true,
                    message = "Rangli linzalar saqlandi",
                    redirectUrl = Url.Action("Index", "Home")
                });
            }

            [HttpPost]
            public async Task<IActionResult> SaveRangsiz([FromBody] List<Rangsiz> items)
            {
                if (items == null || !items.Any())
                    return Json(new { success = false, message = "Hech narsa tanlanmadi!" });

                foreach (var item in items)
                {
                    // Shu kombinatsiya mavjudligini tekshirish: Nomi + Dioptriya + Category
                    var existing = _context.Rangsiz.FirstOrDefault(r =>
                        r.Nomi == item.Nomi &&
                        r.Dioptriya == item.Dioptriya &&
                        r.Category == item.Category
                    );

                    if (existing != null)
                    {
                        // Mavjud bo‘lsa, miqdorni qo‘shish va izohni yangilash
                        existing.Miqdor += item.Miqdor;
                        existing.Izoh = item.Izoh;
                        existing.Narx = item.Narx; // agar narx o‘zgargan bo‘lsa
                        _context.Update(existing);
                        await _context.SaveChangesAsync();

                        // Orders jadvalini ham yangilash
                        var order = _context.Orders.FirstOrDefault(o =>
                            o.ProductId == existing.Id && o.Category == existing.Category
                        );
                        if (order != null)
                        {
                            order.Miqdor = existing.Miqdor;
                            order.Izoh = existing.Izoh;
                            _context.Update(order);
                            await _context.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        // Yangi yozuv bo‘lsa, qo‘shish
                        _context.Rangsiz.Add(item);
                        await _context.SaveChangesAsync(); // Id generatsiya qilinadi

                        var order = new Order
                        {
                            UserId = GetUserId(),
                            ProductId = item.Id,
                            Category = item.Category,
                            Model = item.Nomi,
                            Narx = item.Narx,
                            Dioptriya = item.Dioptriya,
                            Miqdor = item.Miqdor,
                            Izoh = item.Izoh,
                            Filial = HttpContext.Session.GetString("Branch") ?? "-",
                            CreatedAt = DateTime.Now
                        };
                        _context.Orders.Add(order);
                        await _context.SaveChangesAsync();
                    }
                }

                return Json(new { success = true, message = "Rangsiz linzalar saqlandi", redirectUrl = Url.Action("Index", "Home") });
            }

            [HttpPost]
            public async Task<IActionResult> SaveKapliya([FromBody] List<Kapliya> items)
            {
                if (items == null || !items.Any())
                    return Json(new { success = false, message = "Hech nima tanlanmadi!" });

                foreach (var item in items)
                {
                    var existing = _context.Kapliyalar.FirstOrDefault(r =>
                        r.Nomi == item.Nomi &&
                        r.Category == item.Category
                    );

                    if (existing != null)
                    {
                        existing.Miqdor += item.Miqdor;
                        existing.Izoh = item.Izoh;
                        existing.Narx = item.Narx;
                        _context.Update(existing);
                        await _context.SaveChangesAsync();

                        var order = _context.Orders.FirstOrDefault(o =>
                            o.ProductId == existing.Id && o.Category == existing.Category
                        );
                        if (order != null)
                        {
                            order.Miqdor = existing.Miqdor;
                            order.Izoh = existing.Izoh;
                            _context.Update(order);
                            await _context.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        _context.Kapliyalar.Add(item);
                        await _context.SaveChangesAsync();

                        var order = new Order
                        {
                            UserId = GetUserId(),
                            ProductId = item.Id,
                            Category = item.Category,
                            Model = $"{item.Nomi} {item.Turi}",
                            Narx = item.Narx,
                            Miqdor = item.Miqdor,
                            Izoh = item.Izoh,
                            Filial = HttpContext.Session.GetString("Branch") ?? "-",
                            CreatedAt = DateTime.Now
                        };
                        _context.Orders.Add(order);
                        await _context.SaveChangesAsync();
                    }
                }

                return Json(new { success = true, message = "Kapliya saqlandi", redirectUrl = Url.Action("Index", "Home") });
            }

            [HttpPost]
            public async Task<IActionResult> SaveAksessuar([FromBody] List<Aksessuar> items)
            {
                if (items == null || !items.Any())
                    return Json(new { success = false, message = "Hech narsa tanlanmagan!" });

                foreach (var item in items)
                {
                    var existing = _context.Aksessuar.FirstOrDefault(r =>
                        r.Nomi == item.Nomi &&
                        r.Category == item.Category
                    );

                    if (existing != null)
                    {
                        existing.Miqdor += item.Miqdor;
                        existing.Izoh = item.Izoh;
                        existing.Narx = item.Narx;
                        _context.Update(existing);
                        await _context.SaveChangesAsync();

                        var order = _context.Orders.FirstOrDefault(o =>
                            o.ProductId == existing.Id && o.Category == existing.Category
                        );
                        if (order != null)
                        {
                            order.Miqdor = existing.Miqdor;
                            order.Izoh = existing.Izoh;
                            _context.Update(order);
                            await _context.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        _context.Aksessuar.Add(item);
                        await _context.SaveChangesAsync();

                        var order = new Order
                        {
                            UserId = GetUserId(),
                            ProductId = item.Id,
                            Category = item.Category,
                            Model = item.Nomi,
                            Narx = item.Narx,
                            Miqdor = item.Miqdor,
                            Izoh = item.Izoh,
                            Filial = HttpContext.Session.GetString("Branch") ?? "-",
                            CreatedAt = DateTime.Now
                        };
                        _context.Orders.Add(order);
                        await _context.SaveChangesAsync();
                    }
                }

                return Json(new { success = true, message = "Aksessuar saqlandi!", redirectUrl = Url.Action("Index", "Home") });
            }

            [HttpPost]
            public async Task<IActionResult> SaveAntik([FromBody] List<Antikompyuter> items)
            {
                if (items == null || !items.Any())
                    return Json(new { success = false, message = "Hech narsa tanlanmagan!" });

                foreach (var item in items)
                {
                    item.Turi ??= "Antikompyuter";

                    var existing = _context.Antikompyuter.FirstOrDefault(r =>
                        r.Nomi == item.Nomi &&
                        r.Category == item.Category
                    );

                    if (existing != null)
                    {
                        existing.Miqdor += item.Miqdor;
                        existing.Izoh = item.Izoh;
                        existing.Narx = item.Narx;
                        _context.Update(existing);
                        await _context.SaveChangesAsync();

                        var order = _context.Orders.FirstOrDefault(o =>
                            o.ProductId == existing.Id && o.Category == existing.Category
                        );
                        if (order != null)
                        {
                            order.Miqdor = existing.Miqdor;
                            order.Izoh = existing.Izoh;
                            _context.Update(order);
                            await _context.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        _context.Antikompyuter.Add(item);
                        await _context.SaveChangesAsync();

                        var order = new Order
                        {
                            UserId = GetUserId(),
                            ProductId = item.Id,
                            Category = item.Category,
                            Model = item.Nomi,
                            Narx = item.Narx,
                            Miqdor = item.Miqdor,
                            Izoh = item.Izoh,
                            Filial = HttpContext.Session.GetString("Branch") ?? "-",
                            CreatedAt = DateTime.Now
                        };
                        _context.Orders.Add(order);
                        await _context.SaveChangesAsync();
                    }
                }

                return Json(new { success = true, message = "Antikompyuter saqlandi!", redirectUrl = Url.Action("Index", "Home") });
            }

            [HttpPost]
            public async Task<IActionResult> SaveOprava([FromBody] List<Oprava> items)
            {
                if (items == null || !items.Any())
                    return BadRequest("Ma'lumot yuborilmadi");

                foreach (var item in items)
                {
                    var existing = _context.Opravalar.FirstOrDefault(r =>
                        r.Nomi == item.Nomi &&
                        r.Category == item.Category
                    );

                    if (existing != null)
                    {
                        existing.Miqdor += item.Miqdor;
                        existing.Izoh = item.Izoh;
                        existing.Narx = item.Narx;
                        _context.Update(existing);
                        await _context.SaveChangesAsync();

                        var order = _context.Orders.FirstOrDefault(o =>
                            o.ProductId == existing.Id && o.Category == existing.Category
                        );
                        if (order != null)
                        {
                            order.Miqdor = existing.Miqdor;
                            order.Izoh = existing.Izoh;
                            _context.Update(order);
                            await _context.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        _context.Opravalar.Add(item);
                        await _context.SaveChangesAsync();

                        var order = new Order
                        {
                            UserId = GetUserId(),
                            ProductId = item.Id,
                            Category = item.Category,
                            Model = item.Nomi,
                            Narx = item.Narx,
                            Miqdor = item.Miqdor,
                            Izoh = item.Izoh,
                            Filial = HttpContext.Session.GetString("Branch") ?? "-",
                            CreatedAt = DateTime.Now

                        };
                        _context.Orders.Add(order);
                        await _context.SaveChangesAsync();
                    }
                }

                return Ok(new { success = true });
            }

            [HttpPost]
            public async Task<IActionResult> SaveGot([FromBody] List<Gatoviy> items)
            {
                if (items == null || !items.Any())
                    return Json(new { success = false });

                foreach (var item in items)
                {
                    if (string.IsNullOrWhiteSpace(item.Dioptriya))
                        item.Dioptriya = "-";

                    var existing = _context.Gatoviy.FirstOrDefault(r =>
                        r.Nomi == item.Nomi &&
                        r.Dioptriya == item.Dioptriya &&
                        r.Category == item.Category
                    );

                    if (existing != null)
                    {
                        existing.Miqdor += item.Miqdor;
                        existing.Izoh = item.Izoh;
                        existing.Narx = item.Narx ?? 0;
                        _context.Update(existing);
                        await _context.SaveChangesAsync();

                        var order = _context.Orders.FirstOrDefault(o =>
                            o.ProductId == existing.Id && o.Category == existing.Category
                        );
                        if (order != null)
                        {
                            order.Miqdor = existing.Miqdor;
                            order.Izoh = existing.Izoh;
                            _context.Update(order);
                            await _context.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        _context.Gatoviy.Add(item);
                        await _context.SaveChangesAsync();

                        var order = new Order
                        {
                            UserId = GetUserId(),
                            ProductId = item.Id,
                            Category = item.Category,
                            Model = item.Nomi,
                            Narx = item.Narx ?? 0,
                            Dioptriya = item.Dioptriya,
                            Miqdor = item.Miqdor,
                            Izoh = item.Izoh,
                            Filial = HttpContext.Session.GetString("Branch") ?? "-",
                            CreatedAt = DateTime.Now
                        };
                        _context.Orders.Add(order);
                        await _context.SaveChangesAsync();
                    }
                }

                return Json(new { success = true, message = "Gatoviy linzalar saqlandi" });
            }





            [HttpPost]
            public IActionResult DownloadPdf([FromBody] List<Neo_Sites.Models.ProfileOrderDto> orders)
            {
                try
                {
                    QuestPDF.Settings.License = LicenseType.Community;
                    using var pdfStream = new MemoryStream();
                    var fullName = HttpContext.Session.GetString("FullName") ?? "Noma'lum";
                    var branch = HttpContext.Session.GetString("Branch") ?? "Noma'lum";
                    var today = DateTime.Now;
                    var fileName = $"{branch}_{today:dd_MM_yyyy}.pdf";

                    int pageSize = 36;
                    int totalPages = (int)Math.Ceiling(orders.Count / (double)pageSize);

                    Document.Create(container =>
                    {
                        for (int pageIndex = 0; pageIndex < totalPages; pageIndex++)
                        {
                            var pageOrders = orders.Skip(pageIndex * pageSize).Take(pageSize).ToList();

                            container.Page(page =>
                            {
                                page.Size(PageSizes.A4);
                                page.Margin(10);

                                page.Header().Row(row =>
                                {
                                    row.RelativeItem().Column(col =>
                                    {
                                        col.Item().Text($"Buyurtmalar ro'yxati\n{fullName} ({branch})")
                                            .SemiBold().FontSize(12).FontColor(Colors.Blue.Darken2);
                                        col.Item().Text($"Sahifa {pageIndex + 1} / {totalPages}").FontSize(10);
                                    });
                                    row.ConstantItem(120)
                                        .Text($"{today:dd/MM/yyyy HH:mm}").FontSize(10).AlignRight();
                                });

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

                                    table.Header(header =>
                                    {
                                        header.Cell().Background("#E0F7FA").Border(1).Padding(3)
                                            .Text(t => t.Span("№").FontSize(12).SemiBold());
                                        header.Cell().Background("#E0F7FA").Border(1).Padding(3)
                                            .Text(t => t.Span("Category").FontSize(12).SemiBold());
                                        header.Cell().Background("#E0F7FA").Border(1).Padding(3)
                                            .Text(t => t.Span("Model").FontSize(12).SemiBold());
                                        header.Cell().Background("#E0F7FA").Border(1).Padding(3)
                                            .Text(t => t.Span("Dioptriya").FontSize(12).SemiBold());
                                        header.Cell().Background("#E0F7FA").Border(1).Padding(3)
                                            .Text(t => t.Span("Miqdor").FontSize(12).SemiBold());
                                        header.Cell().Background("#E0F7FA").Border(1).Padding(3)
                                            .Text(t => t.Span("Izoh").FontSize(12).SemiBold());
                                    });

                                    int index = pageIndex * pageSize + 1;
                                    for (int i = 0; i < pageOrders.Count; i++)
                                    {
                                        var o = pageOrders[i];
                                        var bgColor = i % 2 == 0 ? Colors.White : Colors.Grey.Lighten3; // zebra style

                                        table.Cell().Background(bgColor).Border(1).Padding(3)
                                            .Text(t => t.Span(index.ToString()).FontSize(12));
                                        table.Cell().Background(bgColor).Border(1).Padding(3)
                                            .Text(t => t.Span(string.IsNullOrWhiteSpace(o.Category?.Trim()) ? "-" : o.Category.Trim()).FontSize(12));
                                        table.Cell().Background(bgColor).Border(1).Padding(3)
                                            .Text(t => t.Span(o.Model ?? "").FontSize(12));
                                        table.Cell().Background(bgColor).Border(1).Padding(3)
                                            .Text(t => t.Span(o.Dioptriya ?? "").FontSize(12));
                                        table.Cell().Background(bgColor).Border(1).Padding(3)
                                            .Text(t => t.Span(o.Miqdor.ToString()).FontSize(12));
                                        table.Cell().Background(bgColor).Border(1).Padding(3)
                                            .Text(t => t.Span(o.Izoh ?? "").FontSize(12));

                                        index++;
                                    }
                                });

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






        public IActionResult Archive()
        {
            var fullName = HttpContext.Session.GetString("FullName");
            if (string.IsNullOrEmpty(fullName))
            {
                return RedirectToAction("Login");
            }

            var archives = _context.Archives
                .Where(a => a.UserFullName == fullName)
                .OrderByDescending(a => a.CreatedAt)
                .ToList();

            return View(archives);
        }

    }
}