using Application.Abstractions;
using Application.Organizations.DTO;
using Application.Organizations.GetByUserId;
using Domain.Modelos;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Organizations
{
    public class GetOrganizationsByUserHandlerTests
    {
        private readonly Mock<IOrganizationRepository> _organizationRepositoryMock;
        private readonly GetOrganizationsByUserIdQueryHandler _handler;

        public GetOrganizationsByUserHandlerTests()
        {
            _organizationRepositoryMock = new Mock<IOrganizationRepository>();
            _handler = new GetOrganizationsByUserIdQueryHandler(_organizationRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnActiveOrganizations_WhenUserHasActiveOrganizations()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var organizations = new List<Organization>
            {
                new Organization { OrganizationId = Guid.NewGuid(), Name = "Org 1", IsActive = true },
                new Organization { OrganizationId = Guid.NewGuid(), Name = "Org 2", IsActive = true },
                new Organization { OrganizationId = Guid.NewGuid(), Name = "Org 3", IsActive = false }
            };

            _organizationRepositoryMock
                .Setup(r => r.GetByUserId(userId))
                .ReturnsAsync(organizations);

            var query = new GetOrganizationsByUserIdQuery(userId);

            // Act
            var result = await _handler.Handle(query, default);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().HaveCount(2);
            result.Value.Should().ContainEquivalentOf(new OrganizationDTO(organizations[0].OrganizationId, organizations[0].Name, true));
            result.Value.Should().ContainEquivalentOf(new OrganizationDTO(organizations[1].OrganizationId, organizations[1].Name, true));
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenUserHasNoActiveOrganizations()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var organizations = new List<Organization>
            {
                new Organization { OrganizationId = Guid.NewGuid(), Name = "Org 1", IsActive = false }
            };

            _organizationRepositoryMock
                .Setup(r => r.GetByUserId(userId))
                .ReturnsAsync(organizations);

            var query = new GetOrganizationsByUserIdQuery(userId);

            // Act
            var result = await _handler.Handle(query, default);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().BeEmpty();
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenUserHasNoOrganizations()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var organizations = new List<Organization>();

            _organizationRepositoryMock
                .Setup(r => r.GetByUserId(userId))
                .ReturnsAsync(organizations);

            var query = new GetOrganizationsByUserIdQuery(userId);

            // Act
            var result = await _handler.Handle(query, default);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().BeEmpty();
        }
    }
}