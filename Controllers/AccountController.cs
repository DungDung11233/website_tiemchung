using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAnChuyenNganh.Models;
using DoAnChuyenNganh.Models.ViewModels;
using DoAnChuyenNganh.Data;

namespace DoAnChuyenNganh.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if role exists, if not create it
                if (!await _roleManager.RoleExistsAsync(model.Role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(model.Role));
                }

                // Check if TenDangNhap already exists in TAIKHOAN
                if (_context.TaiKhoans.Any(t => t.TenDangNhap == model.TenDangNhap))
                {
                    ModelState.AddModelError(string.Empty, "Tên đăng nhập đã tồn tại.");
                    return View(model);
                }

                // Create ApplicationUser (Identity)
                var user = new ApplicationUser
                {
                    UserName = model.TenDangNhap,
                    Email = model.Email,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Add user to role
                    await _userManager.AddToRoleAsync(user, model.Role);

                    // Create NguoiDung record with full information for Bệnh Nhân, Bác Sĩ, Nhân Viên Y Tế
                    var nguoiDung = new NguoiDung
                    {
                        HoTen = model.HoTen,
                        NgaySinh = model.NgaySinh,
                        GioiTinh = model.GioiTinh,
                        DiaChi = model.DiaChi,
                        SDT = model.SDT,
                        Email = model.Email
                    };

                    _context.NguoiDungs.Add(nguoiDung);
                    await _context.SaveChangesAsync();

                    // Link ApplicationUser to NguoiDung
                    user.MaND = nguoiDung.MaND;
                    await _userManager.UpdateAsync(user);

                    // Get hashed password from Identity
                    var passwordHash = _userManager.PasswordHasher.HashPassword(user, model.Password);

                    // Create TAIKHOAN record
                    var taiKhoan = new TaiKhoan
                    {
                        TenDangNhap = model.TenDangNhap,
                        MatKhau = passwordHash, // Store hashed password
                        Quyen = model.Role,
                        TrangThai = "Hoạt động",
                        MaND = nguoiDung.MaND
                    };

                    _context.TaiKhoans.Add(taiKhoan);
                    await _context.SaveChangesAsync();

                    // If role is "Bác Sĩ", create BacSi record and link to user
                    if (model.Role == "Bác Sĩ")
                    {
                        // Get first ChuyenKhoa as default (or create one if none exists)
                        var chuyenKhoa = await _context.ChuyenKhoas.FirstOrDefaultAsync();
                        if (chuyenKhoa == null)
                        {
                            // Create a default BenhVien first if none exists
                            var benhVien = await _context.BenhViens.FirstOrDefaultAsync();
                            if (benhVien == null)
                            {
                                benhVien = new BenhVien
                                {
                                    TenBV = "Bệnh viện mặc định",
                                    DiaChi = "Chưa cập nhật",
                                    SDT = "Chưa cập nhật"
                                };
                                _context.BenhViens.Add(benhVien);
                                await _context.SaveChangesAsync();
                            }

                            // Create a default ChuyenKhoa
                            chuyenKhoa = new ChuyenKhoa
                            {
                                TenCK = "Chuyên khoa mặc định",
                                MoTa = "Chuyên khoa mặc định",
                                MaBV = benhVien.MaBV
                            };
                            _context.ChuyenKhoas.Add(chuyenKhoa);
                            await _context.SaveChangesAsync();
                        }

                        // Create BacSi record with info from NguoiDung
                        var bacSi = new BacSi
                        {
                            TenBS = nguoiDung.HoTen ?? user.UserName,
                            Email = model.Email,
                            SDT = nguoiDung.SDT,
                            MaCK = chuyenKhoa.MaCK
                        };

                        _context.BacSis.Add(bacSi);
                        await _context.SaveChangesAsync();

                        // Link ApplicationUser to BacSi
                        user.MaBS = bacSi.MaBS;
                        await _userManager.UpdateAsync(user);
                    }

                    // If role is "Nhân viên y tế", create NhanVienYTe record and link to user
                    if (model.Role == "Nhân viên y tế")
                    {
                        // Get first BenhVien as default (or create one if none exists)
                        var benhVien = await _context.BenhViens.FirstOrDefaultAsync();
                        if (benhVien == null)
                        {
                            benhVien = new BenhVien
                            {
                                TenBV = "Bệnh viện mặc định",
                                DiaChi = "Chưa cập nhật",
                                SDT = "Chưa cập nhật"
                            };
                            _context.BenhViens.Add(benhVien);
                            await _context.SaveChangesAsync();
                        }

                        // Create NhanVienYTe record with info from NguoiDung
                        var nhanVienYTe = new NhanVienYTe
                        {
                            TenNV = nguoiDung.HoTen ?? user.UserName,
                            ChucVu = "Nhân viên y tế",
                            MaBV = benhVien.MaBV
                        };

                        _context.NhanVienYTes.Add(nhanVienYTe);
                        await _context.SaveChangesAsync();

                        // Link ApplicationUser to NhanVienYTe
                        user.MaNV = nhanVienYTe.MaNV;
                        await _userManager.UpdateAsync(user);
                    }

                    // Sign in the user
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                // Try to find user by username or email
                ApplicationUser? user = null;
                if (model.UserNameOrEmail.Contains("@"))
                {
                    user = await _userManager.FindByEmailAsync(model.UserNameOrEmail);
                }
                else
                {
                    user = await _userManager.FindByNameAsync(model.UserNameOrEmail);
                }

                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(
                        user,
                        model.Password,
                        model.RememberMe,
                        lockoutOnFailure: true);

                    if (result.Succeeded)
                    {
                        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        {
                            return Redirect(returnUrl);
                        }
                        return RedirectToAction("Index", "Home");
                    }

                    if (result.IsLockedOut)
                    {
                        ModelState.AddModelError(string.Empty, "Tài khoản đã bị khóa. Vui lòng thử lại sau.");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng.");
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            NguoiDung? nguoiDung = null;
            if (user.MaND.HasValue)
            {
                nguoiDung = await _context.NguoiDungs.FindAsync(user.MaND.Value);
            }

            var model = new ProfileViewModel
            {
                HoTen = nguoiDung?.HoTen,
                NgaySinh = nguoiDung?.NgaySinh,
                GioiTinh = nguoiDung?.GioiTinh,
                DiaChi = nguoiDung?.DiaChi,
                SDT = nguoiDung?.SDT,
                Email = nguoiDung?.Email ?? user.Email
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login");
                }

                NguoiDung? nguoiDung = null;
                if (user.MaND.HasValue)
                {
                    nguoiDung = await _context.NguoiDungs.FindAsync(user.MaND.Value);
                }

                if (nguoiDung == null)
                {
                    // Create new NguoiDung if doesn't exist
                    nguoiDung = new NguoiDung
                    {
                        HoTen = model.HoTen,
                        NgaySinh = model.NgaySinh,
                        GioiTinh = model.GioiTinh,
                        DiaChi = model.DiaChi,
                        SDT = model.SDT,
                        Email = model.Email ?? user.Email
                    };
                    _context.NguoiDungs.Add(nguoiDung);
                    await _context.SaveChangesAsync();

                    // Link ApplicationUser to NguoiDung
                    user.MaND = nguoiDung.MaND;
                    await _userManager.UpdateAsync(user);
                }
                else
                {
                    // Update existing NguoiDung information
                    nguoiDung.HoTen = model.HoTen;
                    nguoiDung.NgaySinh = model.NgaySinh;
                    nguoiDung.GioiTinh = model.GioiTinh;
                    nguoiDung.DiaChi = model.DiaChi;
                    nguoiDung.SDT = model.SDT;
                    nguoiDung.Email = model.Email ?? user.Email;

                    _context.NguoiDungs.Update(nguoiDung);
                    await _context.SaveChangesAsync();
                }

                // Update user email if changed
                if (user.Email != model.Email && !string.IsNullOrEmpty(model.Email))
                {
                    user.Email = model.Email;
                    await _userManager.UpdateAsync(user);
                }

                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                return RedirectToAction("Profile");
            }

            return View(model);
        }

    }
}

