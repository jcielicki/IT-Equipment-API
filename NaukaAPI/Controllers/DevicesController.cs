using Microsoft.AspNetCore.Mvc;
using NaukaAPI.Models;

namespace NaukaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevicesController : ControllerBase
    {
        // Tymczasowa baza danych w pamięci
        private static List<Device> _devices = new List<Device>
        {
            new Device { Id = 1, Name = "Dell Latitude 5520", Category = "Laptop", IsWorking = true },
            new Device { Id = 2, Name = "Monitor HP 24", Category = "Monitor", IsWorking = true },
            new Device { Id = 3, Name = "Drukarka Brother", Category = "Drukarka", IsWorking = false }
        };

        // Pobieranie wszystkich urządzeń (Metoda HTTP GET)
        [HttpGet]
        public ActionResult<List<Device>> GetAllDevices()
        {
            return Ok(_devices); // Zwraca kod 200 OK i listę w formacie JSON
        }

        // Dodawanie nowego urządzenia (Metoda HTTP POST)
        [HttpPost]
        public ActionResult<Device> AddDevice([FromBody] Device newDevice)
        {
            // Znajdujemy najwyższe ID w naszej liście i dodajemy 1
            newDevice.Id = _devices.Count > 0 ? _devices.Max(d => d.Id) + 1 : 1;

            // Dodajemy nowy sprzęt do naszej bazy
            _devices.Add(newDevice);

            // Zwracamy kod 200 (OK) oraz obiekt, który właśnie dodaliśmy
            return Ok(newDevice);
        }

        // Usuwanie sprzętu z bazy (Metoda HTTP DELETE)
        [HttpDelete("{id}")]
        public ActionResult DeleteDevice(int id)
        {
            // 1. Szukamy urządzenia o podanym ID w naszej liście
            var deviceToRemove = _devices.FirstOrDefault(d => d.Id == id);

            // 2. Jeśli serwer nic nie znajdzie, zwracamy błąd 404 (Not Found)
            if (deviceToRemove == null)
            {
                return NotFound($"Nie znaleziono urządzenia o ID: {id}");
            }

            // 3. Jeśli urządzenie istnieje, usuwamy je z listy
            _devices.Remove(deviceToRemove);

            // 4. Zwracamy kod 200 (OK) i potwierdzenie
            return Ok($"Pomyślnie usunięto sprzęt: {deviceToRemove.Name}");
        }
    }
}