
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Exceptions;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]//Proper Versioning Done using URL segment versioning
    public class WalksController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IWalkRepository walkRepository;
        private readonly ILogger<WalksController> logger;

        public WalksController(
            IMapper mapper,
            IWalkRepository walkRepository,
            ILogger<WalksController> logger)
        {
            this.mapper = mapper;
            this.walkRepository = walkRepository;
            this.logger = logger;
        }

        [HttpPost]
        [ValidationModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create(
            [FromBody] AddWalkRequestDto addWalkRequestDto)
        {
            logger.LogInformation(
                "Create Walk request received with details: {@AddWalkRequestDto}",
                addWalkRequestDto);
            if (addWalkRequestDto == null)
            {
                throw new BadRequestException(
                    "Walk request details cannot be empty.");
            }

            var domainModel = mapper.Map<Walk>(addWalkRequestDto);

            await walkRepository.CreateAsync(domainModel);

            var walkDto = mapper.Map<WalkDto>(domainModel);

            logger.LogInformation(
                "Walk with ID {WalkId} created successfully",
                domainModel.Id);

            return Ok(walkDto);
        }

        [HttpGet]
        [Route("{id:guid}")]
        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            logger.LogInformation(
                "Get Walk by ID request received for ID: {WalkId}",
                id);
            var walk = await walkRepository.GetByIDAsync(id);

            if (walk == null)
            {
                throw new NotFoundException(
                    $"Walk with ID {id} was not found.");
            }
            logger.LogInformation(
                "Walk with ID {WalkId} retrieved successfully{Wals}",
                id,
                walk);

            return Ok(mapper.Map<WalkDto>(walk));
        }

        [HttpGet]
        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? filterOn,
            [FromQuery] string? filterBy,
            [FromQuery] string? sortBy,
            [FromQuery] bool isAscending,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 1000)
        {
            logger.LogInformation(
                "Get All Walks request received with parameters: filterOn={FilterOn}, filterBy={FilterBy}, sortBy={SortBy}, isAscending={IsAscending}, pageNumber={PageNumber}, pageSize={PageSize}",
                filterOn, filterBy, sortBy, isAscending, pageNumber, pageSize);
            var walks = await walkRepository.GetAllAsync(
                filterOn,
                filterBy,
                sortBy,
                isAscending,
                pageNumber,
                pageSize);

            var walksDto = mapper.Map<List<WalkDto>>(walks);
            logger.LogInformation(
                "Get All Walks request completed successfully with {WalkCount} walks retrieved",
                walksDto.Count);

            return Ok(walksDto);
        }


        [HttpPut]
        [Route("{id:guid}")]
        [ValidationModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateWalkRequestDto updateWalkRequestDto)
        {
            logger.LogInformation(
                "Update Walk request received for ID: {WalkId} with details: {@UpdateWalkRequestDto}",
                id, updateWalkRequestDto);
            if (updateWalkRequestDto == null)
            {
                throw new BadRequestException(
                    "Walk update details cannot be empty.");
            }

            var walk = mapper.Map<Walk>(updateWalkRequestDto);

            var existingWalk = await walkRepository.UpdateAsync(id, walk);

            if (existingWalk == null)
            {
                throw new NotFoundException(
                    $"Walk with ID {id} was not found.");
            }

            var walkDto = mapper.Map<WalkDto>(existingWalk);

            logger.LogInformation(
                "Walk with ID {WalkId} updated successfully",
                id);

            return Ok(walkDto);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var existingWalk = await walkRepository.DeleteAsync(id);

            if (existingWalk == null)
            {
                throw new NotFoundException(
                    $"Walk with ID {id} was not found.");
            }

            logger.LogInformation(
                "Walk with ID {WalkId} deleted successfully",
                existingWalk.Id);

            return Ok(
                $"The Walk with ID {existingWalk.Id} was deleted successfully.");
        }
    }
}
