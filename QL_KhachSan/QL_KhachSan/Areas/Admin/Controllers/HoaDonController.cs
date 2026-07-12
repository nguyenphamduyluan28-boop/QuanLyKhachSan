using QL_KhachSan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QL_KhachSan.Areas.Admin.Controllers
{
    public class HoaDonController : AdminBaseController
    {
        private QL_KhachSanEntities db = new QL_KhachSanEntities();
        // GET: Admin/DatPhongGiupKhach
        [HttpGet]
        public ActionResult DanhSachHoaDon(string TenKH)
        {
            var ds = db.HoaDons.OrderByDescending(h => h.MaHD).ToList();
            if(!string.IsNullOrEmpty(TenKH))
            {
                ds = ds.Where(h => h.KhachHang.TenKH.ToLower().Contains(TenKH.ToLower().Trim())).ToList();
            }
            return View(ds);
        }
        public ActionResult ThanhToan(int id)
        {
            var hoaDon = db.HoaDons.Find(id);
            if (hoaDon == null)
            {
                return HttpNotFound();
            }
            hoaDon.TinhTrang = true;
            db.SaveChanges();
            return RedirectToAction("DanhSachHoaDon");
        }
        public ActionResult HuyThanhToan(int id)
        {
            var hoaDon = db.HoaDons.Find(id);
            if (hoaDon == null)
            {
                return HttpNotFound();
            }
            hoaDon.TinhTrang = false;
            db.SaveChanges();
            return RedirectToAction("DanhSachHoaDon");
        }
    }
}