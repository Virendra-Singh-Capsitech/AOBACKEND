
using AOBACKEND.Entities;
using AOBACKEND.ViewModel.Clients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AOBACKEND.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IMongoCollection<Client> _clients;
        private readonly IMongoCollection<BsonDocument> _counters;

        public ClientController(IConfiguration configuration)
        {
            var client = new MongoClient(configuration["MongoDB:ConnectionString"]);
            var database = client.GetDatabase(configuration["MongoDB:DatabaseName"]);

            _clients = database.GetCollection<Client>("Businesses");
            _counters = database.GetCollection<BsonDocument>("ClientCounters");
        }

        // ================= ADD CLIENT =================
        [Authorize(Roles = "Admin,Client")]
        [HttpPost("add")]
        public async Task<IActionResult> AddClient([FromBody] ClientBusiness dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new
                    {
                        message = "Request data is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(dto.BusinessName))
                {
                    return BadRequest(new
                    {
                        message = "Business name is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(dto.BusinessType))
                {
                    return BadRequest(new
                    {
                        message = "Business type is required."
                    });
                }

                // Email validation
                if (!string.IsNullOrWhiteSpace(dto.Email) &&
                    !System.Net.Mail.MailAddress.TryCreate(dto.Email.Trim(), out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid email address."
                    });
                }

                string email = dto.Email?.Trim().ToLowerInvariant() ?? "";

                // Enum validation
                if (!Enum.IsDefined(typeof(PhoneType), dto.PhoneType))
                {
                    return BadRequest(new
                    {
                        message = "Invalid phone type. Allowed values: Work, Home, Mobile, Direct."
                    });
                }

                if (!Enum.IsDefined(typeof(EmailType), dto.EmailType))
                {
                    return BadRequest(new
                    {
                        message = "Invalid email type. Allowed values: Work, Home."
                    });
                }

                // Contact mode validation
                string contactMode = string.IsNullOrWhiteSpace(dto.ContactMode)
                    ? "New"
                    : dto.ContactMode.Trim();

                if (!new[] { "New", "Existing" }.Contains(
                    contactMode,
                    StringComparer.OrdinalIgnoreCase))
                {
                    return BadRequest(new
                    {
                        message = "Contact mode must be New or Existing."
                    });
                }

                if (contactMode.Equals("Existing", StringComparison.OrdinalIgnoreCase) &&
                    string.IsNullOrWhiteSpace(dto.ExistingContactId))
                {
                    return BadRequest(new
                    {
                        message = "Existing contact ID is required."
                    });
                }

                // Duplicate email check
                if (!string.IsNullOrWhiteSpace(email))
                {
                    var existingClient = await _clients
                        .Find(c => c.Email == email)
                        .FirstOrDefaultAsync();

                    if (existingClient != null)
                    {
                        return Conflict(new
                        {
                            message = "Email is already registered."
                        });
                    }
                }

                // Generate client reference
                var filter = Builders<BsonDocument>.Filter.Eq(
                    "_id",
                    "ClientReference"
                );

                var update = Builders<BsonDocument>.Update.Inc(
                    "Sequence",
                    1
                );

                var options = new FindOneAndUpdateOptions<BsonDocument>
                {
                    IsUpsert = true,
                    ReturnDocument = ReturnDocument.After
                };

                var counter = await _counters.FindOneAndUpdateAsync(
                    filter,
                    update,
                    options
                );

                long sequence = counter["Sequence"].ToInt64();
                string clientReference = $"SA-{sequence:D2}";

                // Create client
                var newClient = new Client
                {
                    ClientReference = clientReference,
                    BusinessName = dto.BusinessName.Trim(),
                    BusinessType = dto.BusinessType.Trim(),

                    ContactPerson = dto.ContactPerson?.Trim() ?? "",
                    ContactNumber = dto.ContactNumber?.Trim() ?? "",
                    Email = email,
                    Notes = dto.Notes?.Trim() ?? "",

                    FirstName = dto.FirstName?.Trim() ?? "",
                    LastName = dto.LastName?.Trim() ?? "",
                    Alias = dto.Alias?.Trim() ?? "",
                    Designation = dto.Designation?.Trim() ?? "",

                    PhoneType = dto.PhoneType,
                    EmailType = dto.EmailType,

                    ContactMode = contactMode,
                    ExistingContactId = dto.ExistingContactId,

                    Status = "Active",

                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                if (string.IsNullOrWhiteSpace(newClient.ContactPerson))
                {
                    newClient.ContactPerson = string.Join(
                        " ",
                        new[]
                        {
                            newClient.FirstName,
                            newClient.LastName
                        }.Where(x => !string.IsNullOrWhiteSpace(x))
                    );
                }

                await _clients.InsertOneAsync(newClient);

                return Ok(new
                {
                    message = "Client registered successfully.",
                    clientId = newClient.Id,
                    clientReference = newClient.ClientReference
                });
            }
            catch (MongoWriteException ex) when (
                ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                return Conflict(new
                {
                    message = "A client with the same unique details already exists."
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while creating the client."
                });
            }
        }

        // ================= DELETE CLIENT =================
        [Authorize(Roles = "Admin,Client")]
        [HttpPost("delete")]
        public async Task<IActionResult> DeleteClient([FromQuery] string id)
        {
            try
            {
                if (!ObjectId.TryParse(id, out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid Client ID."
                    });
                }

                var result = await _clients.DeleteOneAsync(c => c.Id == id);

                if (result.DeletedCount == 0)
                {
                    return NotFound(new
                    {
                        message = "Client not found."
                    });
                }

                return Ok(new
                {
                    message = "Client deleted successfully.",
                    deletedClientId = id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while deleting the client.",
                    error = ex.Message
                });
            }
        }

        // ================= GET CLIENT BY ID =================
        [Authorize(Roles = "Admin,Client")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClientById(string id)
        {
            try
            {
                if (!ObjectId.TryParse(id, out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid Client ID."
                    });
                }

                var client = await _clients
                    .Find(c => c.Id == id)
                    .FirstOrDefaultAsync();

                if (client == null)
                {
                    return NotFound(new
                    {
                        message = "Client not found."
                    });
                }

                return Ok(client);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while retrieving the client.",
                    error = ex.Message
                });
            }
        }

        // ================= GET ALL CLIENTS =================
        [HttpGet("all")]
        public async Task<IActionResult> GetAllClients(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                {
                    return BadRequest(new
                    {
                        message = "Invalid pagination parameters."
                    });
                }

                var totalRecords = await _clients.CountDocumentsAsync(_ => true);

                var totalPages = (long)Math.Ceiling(
                    (double)totalRecords / pageSize
                );

                var clients = await _clients
                    .Find(_ => true)
                    .SortBy(x => x.Id)
                    .Skip((pageNumber - 1) * pageSize)
                    .Limit(pageSize)
                    .ToListAsync();

                return Ok(new
                {
                    data = clients,
                    pageNumber,
                    pageSize,
                    totalRecords,
                    totalPages
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving clients.",
                    error = ex.Message
                });
            }
        }

        // ================= UPDATE CLIENT =================
        [Authorize(Roles = "Admin,Client")]
        [HttpPost("update")]
        public async Task<IActionResult> UpdateClient([FromBody] ClientBusiness client)
        {
            try
            {
                if (client == null || string.IsNullOrWhiteSpace(client.Id))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is required."
                    });
                }

                if (!ObjectId.TryParse(client.Id, out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid Client ID."
                    });
                }

                var existingClient = await _clients
                    .Find(c => c.Id == client.Id)
                    .FirstOrDefaultAsync();

                if (existingClient == null)
                {
                    return NotFound(new
                    {
                        message = "Client not found."
                    });
                }

                // Email validation
                if (!string.IsNullOrWhiteSpace(client.Email) &&
                    !System.Net.Mail.MailAddress.TryCreate(client.Email.Trim(), out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid email address."
                    });
                }

                string email = client.Email?.Trim().ToLowerInvariant() ?? "";

                // Duplicate email check
                if (!string.IsNullOrWhiteSpace(email))
                {
                    var duplicateEmail = await _clients
                        .Find(c => c.Email == email && c.Id != client.Id)
                        .FirstOrDefaultAsync();

                    if (duplicateEmail != null)
                    {
                        return Conflict(new
                        {
                            message = "Email is already registered."
                        });
                    }
                }

                // Update client fields
                var filter = Builders<Client>.Filter.Eq(c => c.Id, client.Id);

                var update = Builders<Client>.Update
                    .Set(c => c.LastName, client.LastName?.Trim() ?? "")
                    .Set(c => c.ContactNumber, client.ContactNumber?.Trim() ?? "")
                    .Set(c => c.Email, email)
                    .Set(c => c.ContactPerson, client.ContactPerson?.Trim() ?? "")
                    .Set(c => c.UpdatedAt, DateTime.UtcNow);

                var result = await _clients.UpdateOneAsync(filter, update);

                if (result.MatchedCount == 0)
                {
                    return NotFound(new
                    {
                        message = "Client not found."
                    });
                }

                // Fetch the latest updated client
                var updatedClient = await _clients
                    .Find(filter)
                    .FirstOrDefaultAsync();

                return Ok(new
                {
                    message = result.ModifiedCount == 0
                        ? "No changes detected."
                        : "Client information updated successfully.",
                    client = updatedClient
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while updating the client.",
                    error = ex.Message
                });
            }
        }
    }
}
