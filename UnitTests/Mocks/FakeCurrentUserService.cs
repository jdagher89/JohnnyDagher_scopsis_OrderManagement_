using Core.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTests.Mocks
{
    public class FakeCurrentUserService : ICurrentUserRepository
    {
        public string? UserId => "TestUserId";
        public string? UserName => "TestUser";
    }
}
