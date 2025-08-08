using MediatR;
using Medium.Domain.Entities;

namespace Medium.Application.Features.User.Query;

public record GetUserByIdQuery(Guid id): IRequest<Foydalanuvchi>;