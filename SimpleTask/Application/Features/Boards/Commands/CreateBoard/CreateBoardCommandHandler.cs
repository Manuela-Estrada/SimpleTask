using Application.Abstractions;
using Application.Common.Errors;
using Domain.Modelos;
using ErrorOr;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Boards.CreateBoard
{
    public sealed class CreateBoardCommandHandler : IRequestHandler<CreateBoardCommand, ErrorOr<Guid>>
    {
        private readonly IBoardRepository _boardRepository;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateBoardCommandHandler(
            IBoardRepository boardRepository,
            IOrganizationRepository organizationRepository,
            IUnitOfWork unitOfWork)
        {
            _boardRepository = boardRepository ?? throw new ArgumentNullException(nameof(boardRepository));
            _organizationRepository = organizationRepository ?? throw new ArgumentNullException(nameof(organizationRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<ErrorOr<Guid>> Handle(CreateBoardCommand command, CancellationToken cancellationToken)
        {
            // Check if organization exists and is active
            var organization = await _organizationRepository.GetByIdAsync(command.OrganizationId);
            if (organization == null || !organization.IsActive)
            {
                return Errors.Organizations.NotFound;
            }

            // Check for duplicate board name in the organization
            var existingBoard = await _boardRepository.GetByNameAsync(command.OrganizationId, command.Name);
            if (existingBoard != null)
            {
                return Errors.Boards.DuplicateName;
            }

            // Create the board
            var board = new Board
            {
                BoardId = Guid.NewGuid(),
                Name = command.Name,
                OrganizationId = command.OrganizationId,
                IsActive = true
            };

            await _boardRepository.AddAsync(board);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return board.BoardId;
        }
    }
}