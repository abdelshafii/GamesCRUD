using Microsoft.AspNetCore.Mvc.Rendering;

namespace GamesCRUD.Services.Devices
{
    public interface IDevicesService
    {
        IEnumerable<SelectListItem> GetDevices();
    }
}
