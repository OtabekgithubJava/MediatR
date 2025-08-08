using MediatR;
using Medium.Domain.Entities;

namespace Medium.Application.Features.User.Query;

public record SearchUserQuery(string term): IRequest<List<Foydalanuvchi>>;