using Application.Dtos;

namespace Application.Interfaces;

public interface IMetadataService
{
    IEnumerable<IdNameDto> GetAreas();
    IEnumerable<IdNameDto> GetProjectTypes();
    IEnumerable<IdNameDto> GetStatuses();
    IEnumerable<IdNameDto> GetApproverRoles();
    IEnumerable<UserDto> GetUsers();
}
