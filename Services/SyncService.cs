using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PlatformSync.Data;
using PlatformSync.Entities;

namespace PlatformSync.Services;

public class SyncService
{
    private readonly PlatformWellService _apiService;
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public SyncService(PlatformWellService apiService, ApplicationDbContext context, IMapper mapper)
    {
        _apiService = apiService;
        _context = context;
        _mapper = mapper;
    }

    public async Task SyncAsync()
    {
        var platforms = await _apiService.GetPlatformWellActualAsync();

        if (platforms == null)
            return;

        foreach (var platformDto in platforms)
        {
            //check if exist
            var platform = await _context.Platforms.FirstOrDefaultAsync(x => x.Id == platformDto.Id);

            if(platform == null)
            {
                platform = new Platform
                {
                    Id = platformDto.Id,
                };

                _context.Platforms.Add(platform);
            }

            //update
            _mapper.Map(platformDto,platform);

            if(platformDto.Well != null)
            {
                foreach (var wellDto in platformDto.Well)
                {
                    var well = await _context.Wells.FirstOrDefaultAsync(x => x.Id == wellDto.Id);

                    if (well == null)
                    {
                        well = new Well
                        {
                            Id = wellDto.Id
                        };

                        _context.Wells.Add(well);
                    }

                    _mapper.Map(wellDto,well);

                }
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task SyncDummyAsync()
    {
        var platformsDummy = await _apiService.GetPlatformWellDummyAsync();

        if (platformsDummy == null)
            return;

        foreach (var platformDummyDto in platformsDummy)
        {
            var platform = await _context.Platforms.FirstOrDefaultAsync(x => x.Id == platformDummyDto.Id);

            if (platform == null)
            {
                platform = new Platform
                {
                    Id = platformDummyDto.Id
                };

                _context.Platforms.Add(platform);

            }

            _mapper.Map(platformDummyDto,platform);

            if(platformDummyDto.Well != null)
            {
                foreach(var wellDummyDto in platformDummyDto.Well)
                {
                    var well = await _context.Wells.FirstOrDefaultAsync(x => x.Id == wellDummyDto.Id);

                    if (well == null)
                    {
                        well = new Well
                        {
                            Id = wellDummyDto.Id
                        };

                        _context.Wells.Add(well);
                    }

                    _mapper.Map(wellDummyDto,well);
                }
            }
        }

        await _context.SaveChangesAsync();
    }
}
