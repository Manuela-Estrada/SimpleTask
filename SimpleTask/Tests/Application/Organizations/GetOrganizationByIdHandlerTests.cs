using Application.Abstractions;
using Application.Organizations.DTO;
using Application.Organizations.GetById;
using Application.Common.Errors;
using Domain.Modelos;
using ErrorOr;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Organizations
{
    public class GetOrganizationByIdHandlerTests
    {
        private readonly Mock<IOrganizationRepository> _organizationRepositoryMock;
        private readonly GetOrganizationByIdQueryHandler _handler;

        public GetOrganizationByIdHandlerTests()
        {
            _organizationRepositoryMock = new Mock<IOrganizationRepository>();
            _handler = new GetOrganizationByIdQueryHandler(_organizationRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnOrganizationDto_WhenOrganizationExistsAndIsActive()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var organization = new Organization
            {
                OrganizationId = orgId,
                Name = "Test Org",
                IsActive = true
            };

            _organizationRepositoryMock
                .Setup(r => r.GetByIdAsync(orgId))
                .ReturnsAsync(organization);

            var query = new GetOrganizationByIdQuery(orgId);

            // Act
            var result = await _handler.Handle(query, default);

            // Assert
            result.IsError.Should().BeFalse();
            result.Value.Should().BeEquivalentTo(new OrganizationDTO(orgId, "Test Org", true));
        }

        [Fact]
        public async Task Handle_ShouldReturnNotFoundError_WhenOrganizationDoesNotExist()
        {
            // Arrange
            var orgId = Guid.NewGuid();

            _organizationRepositoryMock
                .Setup(r => r.GetByIdAsync(orgId))
                .ReturnsAsync((Organization?)null);

            var query = new GetOrganizationByIdQuery(orgId);

            // Act
            var result = await _handler.Handle(query, default);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Organizations.NotFound);
        }

        [Fact]
        public async Task Handle_ShouldReturnNotFoundError_WhenOrganizationIsInactive()
        {
            // Arrange
            var orgId = Guid.NewGuid();
            var organization = new Organization
            {
                OrganizationId = orgId,
                Name = "Inactive Org",
                IsActive = false
            };

            _organizationRepositoryMock
                .Setup(r => r.GetByIdAsync(orgId))
                .ReturnsAsync(organization);

            var query = new GetOrganizationByIdQuery(orgId);

            // Act
            var result = await _handler.Handle(query, default);

            // Assert
            result.IsError.Should().BeTrue();
            result.FirstError.Should().Be(Errors.Organizations.NotFound);
        }
    }
}