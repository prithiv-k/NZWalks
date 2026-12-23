
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Exceptions;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;
using System.Text.Json;

namespace NZWalks.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]//Proper Versioning Done using URL segment versioning
    public class RegionsController : ControllerBase
    {
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;
        private readonly ILogger<RegionsController> logger;

        public RegionsController(
            IRegionRepository regionRepository,
            IMapper mapper,
            ILogger<RegionsController> logger)
        {
            this.regionRepository = regionRepository;
            this.mapper = mapper;
            this.logger = logger;
        }

        [HttpGet]
        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetAll()
        {
            logger.LogInformation("GetAll regions endpoint invoked");

            var regions = await regionRepository.getAllAsync();

            var regionsDto = mapper.Map<List<RegionDto>>(regions);

            var jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            logger.LogInformation(
                "GetAll Regions endpoint ended with data:\n{Regions}",
                JsonSerializer.Serialize(regionsDto, jsonOptions));

            return Ok(regionsDto);
        }

        [HttpGet]
        [Route("{id:guid}")]
        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            logger.LogInformation(
                "GetById endpoint invoked with ID: {RegionId}",
                id);
            var region = await regionRepository.GetByIDAsync(id);

            if (region == null)
            {
                throw new NotFoundException(
                    $"Region with ID {id} was not found.");
            }
            logger.LogInformation(
                "GetById endpoint ended with data:\n{Region}",
                JsonSerializer.Serialize(region, new JsonSerializerOptions { WriteIndented = true }));

            return Ok(mapper.Map<RegionDto>(region));
        }

        [HttpGet]
        [Route("code/{code}")]
        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetByCode([FromRoute] string code)
        {
            var region = await regionRepository.GetByCode(code);

            if (region == null)
            {
                throw new NotFoundException(
                    $"Region with code '{code}' was not found.");
            }

            return Ok(mapper.Map<RegionDto>(region));
        }

        [HttpPost]
        [ValidationModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create(
            [FromBody] AddRegionRequestDto addRegionRequestDto)
        {
            logger.LogInformation(
                "Create Region invoked with RequestPayload:\n{RegionRequest}",
                JsonSerializer.Serialize(addRegionRequestDto, new JsonSerializerOptions { WriteIndented = true }));
            if (addRegionRequestDto == null)
            {
                throw new BadRequestException(
                    "Region request details cannot be empty.");
            }

            var region = mapper.Map<Region>(addRegionRequestDto);

            await regionRepository.CreateAsync(region);

            var regionDto = mapper.Map<RegionDto>(region);
            logger.LogInformation(
                "Create Region ended with Response:\n{Region}",
                JsonSerializer.Serialize(regionDto, new JsonSerializerOptions { WriteIndented = true }));

            return CreatedAtAction(
                nameof(GetById),
                new { id = region.ID },
                regionDto);
        }

        [HttpPut]
        [Route("{id:guid}")]
        [ValidationModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateRegionRequestDto updateRegionRequestDto)
        {
            logger.LogInformation(
                "Update Region invoked with ID: {RegionId} and RequestPayload:\n{RegionRequest}",
                id,
                JsonSerializer.Serialize(updateRegionRequestDto, new JsonSerializerOptions { WriteIndented = true }));
            if (updateRegionRequestDto == null)
            {
                throw new BadRequestException(
                    "Region update details cannot be empty.");
            }

            var region = mapper.Map<Region>(updateRegionRequestDto);

            var updatedRegion = await regionRepository.UpdateAsync(id, region);

            if (updatedRegion == null)
            {
                throw new NotFoundException(
                    $"Region with ID {id} was not found.");
            }

            var regionDto = mapper.Map<RegionDto>(updatedRegion);
            logger.LogInformation(
                "Update Region ended with Response:\n{Region}",
                JsonSerializer.Serialize(regionDto, new JsonSerializerOptions { WriteIndented = true }));

            return Ok(regionDto);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var region = await regionRepository.GetByIDAsync(id);

            if (region == null)
            {
                throw new NotFoundException(
                    $"Region with ID {id} was not found. Please provide a valid ID.");
            }

            await regionRepository.DeleteAsync(id);

            logger.LogInformation(
                "Region {RegionId}, {RegionName} deleted successfully",
                region.ID,
                region.Name);

            return Ok(
                $"The {region.ID}, {region.Name} deleted successfully.");
        }
    }
}
