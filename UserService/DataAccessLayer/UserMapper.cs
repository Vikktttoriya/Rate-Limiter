using Riok.Mapperly.Abstractions;
using UserService.Service;

namespace UserService.DataAccessLayer;

[Mapper]
public partial class UserMapper
{
    public partial UserDb UserToUserDb(User user);
    public partial User UserDbToUser(UserDb userDb); 
    
    [MapperIgnoreTarget(nameof(User.Id))]
    public partial User RequestToUser(CreateUserRequest request);
    
    [MapperIgnoreSource(nameof(User.Password))]
    public partial UserResponse UserToUserResponse(User user);
}