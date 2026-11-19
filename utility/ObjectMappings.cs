using AspApi.Dto;
using AspApi.Model;

namespace AspApi.utility;

public class ObjectMappings
{
    public static User ToUser( RegisterDto dto)
    {
        return new User
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            Phone = dto.Phone.Trim(),
        };
    }
}