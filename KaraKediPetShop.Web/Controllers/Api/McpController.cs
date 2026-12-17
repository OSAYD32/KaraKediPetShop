using System.Text.Json;
using KaraKediPetShop.Web.Models.Entities;
using KaraKediPetShop.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace KaraKediPetShop.Web.Controllers.Api
{
    public class McpRequest
    {
        public string Jsonrpc { get; set; } = "2.0";
        public object? Id { get; set; }
        public string Method { get; set; } = string.Empty;
        public JsonElement? Params { get; set; }
    }

    [ApiController]
    [Route("api/mcp")]
    public class McpController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public McpController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        [HttpPost]
        public async Task<IActionResult> Handle([FromBody] McpRequest request)
        {
            try
            {
                return request.Method switch
                {
                    "initialize" => Ok(new
                    {
                        jsonrpc = "2.0",
                        id = request.Id,
                        result = new
                        {
                            protocolVersion = "2024-11-05",
                            serverInfo = new { name = "KaraKediPetShop-MCP", version = "1.0.0" },
                            capabilities = new { tools = new { } }
                        }
                    }),
                    "tools/list" => Ok(new
                    {
                        jsonrpc = "2.0",
                        id = request.Id,
                        result = new
                        {
                            tools = new object[]
                            {
                                new { name = "list_clinics", description = "Tüm veteriner kliniklerini ve çalışma saatlerini listeler.", inputSchema = new { type = "object", properties = new { } } },
                                new { name = "list_services", description = "Klinik hizmetlerini, sürelerini ve ücretlerini listeler.", inputSchema = new { type = "object", properties = new { clinicId = new { type = "integer", description = "Opsiyonel klinik ID" } } } },
                                new { name = "list_veterinarians", description = "Veteriner hekimleri ve uzmanlık alanlarını listeler.", inputSchema = new { type = "object", properties = new { serviceId = new { type = "integer", description = "Opsiyonel hizmet ID" } } } },
                                new { name = "get_available_slots", description = "Belirli bir hekim, hizmet ve tarih için uygun randevu saatlerini getirir.", inputSchema = new { type = "object", required = new[] { "veterinarianId", "serviceId", "date" }, properties = new { veterinarianId = new { type = "string" }, serviceId = new { type = "integer" }, date = new { type = "string", description = "YYYY-MM-DD" } } } },
                                new { name = "list_appointments", description = "Sistemdeki randevuları listeler.", inputSchema = new { type = "object", properties = new { status = new { type = "string", description = "Bekliyor, Onaylandi, Reddedildi, Tamamlandi" } } } }
                            }
                        }
                    }),
                    "tools/call" => await ExecuteToolAsync(request),
                    _ => BadRequest(new { jsonrpc = "2.0", id = request.Id, error = new { code = -32601, message = $"Method not found: {request.Method}" } })
                };
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { jsonrpc = "2.0", id = request.Id, error = new { code = -32603, message = ex.Message } });
            }
        }

        private async Task<IActionResult> ExecuteToolAsync(McpRequest request)
        {
            if (request.Params == null || !request.Params.Value.TryGetProperty("name", out var nameProp))
            {
                return BadRequest(new { jsonrpc = "2.0", id = request.Id, error = new { code = -32602, message = "Tool name is required." } });
            }

            var toolName = nameProp.GetString();
            var args = request.Params.Value.TryGetProperty("arguments", out var argsProp) ? argsProp : (JsonElement?)null;

            object resultData = toolName switch
            {
                "list_clinics" => await _clinicService.GetClinicsAsync(),
                "list_services" => await _clinicService.GetServicesAsync(
                    args.HasValue && args.Value.TryGetProperty("clinicId", out var cId) ? cId.GetInt32() : null),
                "list_veterinarians" => await _clinicService.GetVeterinariansAsync(
                    args.HasValue && args.Value.TryGetProperty("serviceId", out var sId) ? sId.GetInt32() : null),
                "get_available_slots" => await _clinicService.GetAvailableSlotsAsync(
                    args!.Value.GetProperty("veterinarianId").GetString() ?? "",
                    args.Value.GetProperty("serviceId").GetInt32(),
                    DateTime.Parse(args.Value.GetProperty("date").GetString() ?? DateTime.Today.ToString("yyyy-MM-dd"))),
                "list_appointments" => await _clinicService.GetAppointmentsAsync(
                    args.HasValue && args.Value.TryGetProperty("status", out var st) && Enum.TryParse<AppointmentStatus>(st.GetString(), true, out var parsed)
                        ? parsed : null),
                _ => throw new ArgumentException($"Unknown tool: {toolName}")
            };

            return Ok(new { jsonrpc = "2.0", id = request.Id, result = new { content = new[] { new { type = "text", text = JsonSerializer.Serialize(resultData) } } } });
        }
    }
}
