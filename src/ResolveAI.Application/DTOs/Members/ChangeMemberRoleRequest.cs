using System.ComponentModel.DataAnnotations;
using ResolveAI.Domain.Enums;

namespace ResolveAI.Application.DTOs.Members;

public class ChangeMemberRoleRequest
{
    [Required]
    [EnumDataType(typeof(UserRole))]
    public UserRole? Role { get; set; }
}