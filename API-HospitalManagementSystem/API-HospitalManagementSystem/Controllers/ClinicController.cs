using API_HospitalManagementSystem.DTOS.clinics;
using API_HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_HospitalManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicController : ControllerBase
    {
        private readonly IClinicService clinicService;

        public ClinicController(IClinicService clinicService)
                {
            this.clinicService = clinicService;
        }

        #region Get All
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task<ActionResult<IEnumerable<ClinicDTO>>> GetAll(CancellationToken ct)
=> Ok(await clinicService.GetAllAsync(ct));
        #endregion

        #region Get By Id
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDTO>>GetById(int id , CancellationToken ct)
        {
            var clinic = await clinicService.GetByIdAsync(id, ct);
            return clinic is null ? NotFound() : Ok(clinic);
        }
        #endregion

        #region Create
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<ClinicDTO>> Create (CreateClinicDto dto, CancellationToken ct)
        {
            var clinic = await clinicService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }
        #endregion

        #region Update
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct)
=> await clinicService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
        #endregion

        #region Delete
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
            await clinicService.DeleteAsync(id, ct) ? NoContent() : NotFound();
        #endregion

        #region Patch
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult>ChangeStatus(int id,UpdateClinicStatusDto dto,CancellationToken ct)
        {
            return await clinicService.ChangeStatusAsync(id, dto, ct) ? NoContent() : NotFound();
        }

        #endregion
    }
}
