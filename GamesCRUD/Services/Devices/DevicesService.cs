using GamesCRUD.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GamesCRUD.Services.Devices
{
    public class DevicesService : IDevicesService
    {
        private readonly dbContext _db;

        public DevicesService(dbContext db)
        {
            _db = db;
        }

        public IEnumerable<SelectListItem> GetDevices()
        {
            return _db.Devices
                .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Name })
                .OrderBy(d => d.Text)
                .AsNoTracking()
                .ToList();
        }
    }
}
