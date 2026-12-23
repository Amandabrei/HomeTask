using System.Net;
using HomeTask.Core.Domain.Entities;
using HomeTask.HomeTask.Core.Services;
using HomeTask.Front.Models;
using HomeTask.Front.Models.FamilyMembers;
using static HomeTask.HomeTask.Core.Services.FamilyMemberService;

namespace HomeTask.Front.Services;

public class FamilyMemberApiService
{
    private readonly FamilyMemberService _familyMemberService;

    public FamilyMemberApiService(FamilyMemberService familyMemberService)
    {
        _familyMemberService = familyMemberService;
    }

    public async Task<List<FamilyMemberResponseModel>> GetAllAsync()
    {
        var members = await _familyMemberService.GetAllAsync();
        return members.Select(MapToResponse).ToList();
    }

    public async Task<PagedResponseModel<FamilyMemberResponseModel>> GetPagedAsync(
        int page,
        int pageSize,
        string sortBy,
        string sortDirection,
        string? filter)
    {
        try
        {
            var result = await _familyMemberService.GetPagedAsync(
                page, pageSize, sortBy, sortDirection, filter);

            return new PagedResponseModel<FamilyMemberResponseModel>
            {
                Page = result.Page,
                PageSize = result.PageSize,
                TotalRecords = result.TotalRecords,
                TotalPages = result.TotalPages,
                Data = result.Data.Select(MapToResponse).ToList()
            };
        }
        catch (ArgumentException)
        {
            throw new ApiProblemException(HttpStatusCode.BadRequest);
        }
    }

    public async Task<FamilyMemberResponseModel?> GetByIdAsync(Guid id)
    {
        var member = await _familyMemberService.GetByIdAsync(id);
        return member == null ? null : MapToResponse(member);
    }

    public async Task<FamilyMemberResponseModel?> CreateAsync(
        FamilyMemberCreateModel model)
    {
        var member = new FamilyMember(model.Name, model.Email, model.Whatsapp);

        try
        {
            await _familyMemberService.AddAsync(member);
            return MapToResponse(member);
        }
        catch (DuplicateNameException exception)
        {
            throw new ApiProblemException(HttpStatusCode.Conflict, exception.Message);
        }
        catch (DuplicateEmailException exception)
        {
            throw new ApiProblemException(HttpStatusCode.Conflict, exception.Message);
        }
        catch (DuplicateWhatsappException exception)
        {
            throw new ApiProblemException(HttpStatusCode.Conflict, exception.Message);
        }
        catch (ArgumentException exception)
        {
            throw new ApiProblemException(HttpStatusCode.BadRequest, exception.Message);
        }
    }

    public async Task UpdateAsync(Guid id, FamilyMemberUpdateModel model)
    {
        var member = await _familyMemberService.GetByIdAsync(id);
        if (member == null)
        {
            throw new ApiProblemException(
                HttpStatusCode.NotFound,
                "Não foi possível concluir a operação.");
        }

        member.Name = model.Name;
        member.Email = model.Email;
        member.Whatsapp = model.Whatsapp;

        try
        {
            await _familyMemberService.UpdateAsync(member);
        }
        catch (DuplicateNameException exception)
        {
            throw new ApiProblemException(HttpStatusCode.Conflict, exception.Message);
        }
        catch (DuplicateEmailException exception)
        {
            throw new ApiProblemException(HttpStatusCode.Conflict, exception.Message);
        }
        catch (DuplicateWhatsappException exception)
        {
            throw new ApiProblemException(HttpStatusCode.Conflict, exception.Message);
        }
        catch (ArgumentException exception)
        {
            throw new ApiProblemException(HttpStatusCode.BadRequest, exception.Message);
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var member = await _familyMemberService.GetByIdAsync(id);
        if (member == null)
        {
            throw new ApiProblemException(HttpStatusCode.NotFound);
        }

        await _familyMemberService.DeleteAsync(id);
    }

    private static FamilyMemberResponseModel MapToResponse(FamilyMember member)
    {
        return new FamilyMemberResponseModel
        {
            Id = member.Id,
            Name = member.Name,
            Email = member.Email,
            Whatsapp = member.Whatsapp,
            CreatedAt = member.CreatedAt,
            IsActive = member.IsActive
        };
    }
}
